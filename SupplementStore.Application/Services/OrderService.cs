using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Coupons;
using SupplementStore.Application.DTOs.Orders;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class OrderService : IOrderService
{
    private const string Pending = OrderStatuses.Pending;
    private const string Cancelled = OrderStatuses.Cancelled;

    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IAddressRepository _addressRepository;
    private readonly ICouponService _couponService;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IAddressRepository addressRepository,
        ICouponService couponService)
    {
        _couponService = couponService;
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _addressRepository = addressRepository;
    }

    // EF returns DateTime with Kind=Unspecified; CreatedAt is stored as UTC,
    // so mark it so JSON carries the "Z" and browsers show local time.
    private static DateTime AsUtc(DateTime value) =>
        DateTime.SpecifyKind(value, DateTimeKind.Utc);

    // =======================
    // CHECKOUT
    // =======================
    // Buy now (productId set) orders one product and leaves the cart alone;
    // otherwise the whole cart is ordered and then emptied.
    // Stock is reserved here for every order (COD and online) and is
    // returned when the order is cancelled.
    public async Task<Guid> CheckoutAsync(
        Guid userId,
        Guid addressId,
        Guid? productId,
        int quantity,
        string? couponCode = null,
        string? paymentMethod = null)
    {
        var method = string.Equals(paymentMethod, PaymentMethods.Online, StringComparison.OrdinalIgnoreCase)
            ? PaymentMethods.Online
            : PaymentMethods.Cod;

        var address = await _addressRepository.GetByIdAsync(addressId);

        if (address == null || address.UserId != userId)
            throw new BadRequestException("Choose a valid delivery address");

        List<CartItem> lines;
        List<CartItem> cartItems = new();

        if (productId.HasValue)
        {
            if (quantity < 1)
                throw new BadRequestException("Quantity must be at least 1");

            var product = await _productRepository.GetByIdAsync(productId.Value);

            if (product == null || product.IsDeleted)
                throw new NotFoundException("Product not found");

            lines = new List<CartItem>
            {
                new()
                {
                    ProductId = product.Id,
                    Quantity = quantity,
                    Product = product
                }
            };
        }
        else
        {
            cartItems = await _cartRepository.GetByUserIdAsync(userId);

            if (!cartItems.Any())
                throw new BadRequestException("Your cart is empty");

            lines = cartItems;
        }

        foreach (var line in lines)
        {
            var product = line.Product
                ?? await _productRepository.GetByIdAsync(line.ProductId);

            if (product == null || product.IsDeleted)
                throw new BadRequestException("A product in your order is no longer available");

            if (product.Stock < line.Quantity)
                throw new BadRequestException(
                    product.Stock <= 0
                        ? $"{product.Name} is out of stock"
                        : $"Only {product.Stock} left of {product.Name}");

            line.Product = product;
        }

        var subtotal = lines.Sum(x => x.Product!.Price * x.Quantity);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            AddressId = addressId,
            Subtotal = subtotal,
            TotalPrice = subtotal,
            Status = Pending,
            PaymentMethod = method
        };

        order.History.Add(new OrderStatusHistory
        {
            // Id left empty: EF generates it and inserts the row. A preset Id on an
            // entity added to an existing order would be treated as an update.
            OrderId = order.Id,
            ToStatus = Pending,
            Note = method == PaymentMethods.Online ? "Order placed, awaiting online payment" : "Order placed, cash on delivery",
            ChangedBy = "Customer"
        });

        // The coupon is checked again here: it may have expired or been
        // used up since the customer applied it.
        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var quote = await _couponService.QuoteAsync(
                userId,
                couponCode,
                lines.Select(x => new CouponLine
                {
                    ProductId = x.ProductId,
                    CategoryId = x.Product!.CategoryId,
                    Price = x.Product.Price,
                    Quantity = x.Quantity
                }).ToList());

            order.CouponId = quote.Coupon.Id;
            order.CouponCode = quote.Coupon.Code;
            order.DiscountAmount = quote.Discount;
            order.TotalPrice = subtotal - quote.Discount;
        }

        await _orderRepository.AddOrderAsync(order);

        var orderItems = lines.Select(x => new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            ProductId = x.ProductId,
            ProductName = x.Product!.Name,
            Price = x.Product.Price,
            Quantity = x.Quantity
        }).ToList();

        await _orderRepository.AddOrderItemsAsync(orderItems);

        foreach (var line in lines)
            line.Product!.Stock -= line.Quantity;

        if (!productId.HasValue)
            await _cartRepository.DeleteRangeAsync(cartItems);

        await _orderRepository.SaveChangesAsync();

        return order.Id;
    }

    // =======================
    // USER ORDERS
    // =======================
    public async Task<List<object>> GetOrdersAsync(Guid userId)
    {
        var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

        return orders.Select(x => new
        {
            x.Id,
            x.TotalPrice,
            x.Status,
            CreatedAt = AsUtc(x.CreatedAt)
        }).Cast<object>().ToList();
    }

    // =======================
    // STATUS RULES
    // =======================
    // Orders only move forward, one step at a time:
    //   Pending (COD) / Paid (online) -> Processing -> Shipped -> Delivered
    // An online order stays Pending until its payment is confirmed and
    // can't be confirmed before that. Cancelling is possible until it ships.
    private static bool IsPaid(Order o) => o.PaidAt.HasValue;

    private static bool IsAwaitingPayment(Order o) =>
        o.Status == Pending && o.PaymentMethod == PaymentMethods.Online && !IsPaid(o);

    private static string? NextStatus(Order o) => o.Status switch
    {
        OrderStatuses.Pending => IsAwaitingPayment(o) ? null : OrderStatuses.Processing,
        OrderStatuses.Paid => OrderStatuses.Processing,
        OrderStatuses.Processing => OrderStatuses.Shipped,
        OrderStatuses.Shipped => OrderStatuses.Delivered,
        _ => null
    };

    private static bool AdminCanCancel(Order o) =>
        o.Status is OrderStatuses.Pending or OrderStatuses.Paid or OrderStatuses.Processing;

    private static bool RefundNeeded(Order o) =>
        o.Status == Cancelled && o.PaymentMethod == PaymentMethods.Online && IsPaid(o);

    private static DateTime? Utc(DateTime? v) =>
        v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null;

    private static void Record(Order order, string to, string changedBy, string? note)
    {
        order.History.Add(new OrderStatusHistory
        {
            // Id left empty: EF generates it and inserts the row. A preset Id on an
            // entity added to an existing order would be treated as an update.
            OrderId = order.Id,
            FromStatus = order.Status,
            ToStatus = to,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            ChangedBy = changedBy,
            CreatedAt = DateTime.UtcNow
        });
    }

    // =======================
    // ORDER DETAILS
    // =======================
    // With userId, only that user's order is returned (null otherwise),
    // so customers can't read other people's orders. Admins pass null.
    public async Task<OrderResponse?> GetOrderByIdAsync(Guid orderId, Guid? userId = null)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null || (userId.HasValue && order.UserId != userId.Value))
            return null;

        return new OrderResponse
        {
            Id = order.Id,
            Subtotal = order.Subtotal,
            DiscountAmount = order.DiscountAmount,
            CouponCode = order.CouponCode,
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            CreatedAt = AsUtc(order.CreatedAt),
            PaymentMethod = order.PaymentMethod,
            IsPaid = IsPaid(order),
            AwaitingPayment = IsAwaitingPayment(order),
            CanCancel = order.Status == Pending,
            RefundNeeded = RefundNeeded(order),
            PaidAt = Utc(order.PaidAt),
            ConfirmedAt = Utc(order.ConfirmedAt),
            ShippedAt = Utc(order.ShippedAt),
            DeliveredAt = Utc(order.DeliveredAt),
            CancelledAt = Utc(order.CancelledAt),
            CourierName = order.CourierName,
            TrackingNumber = order.TrackingNumber,

            Items = order.OrderItems.Select(i => new OrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Price = i.Price,
                Quantity = i.Quantity,
                ImageUrl = i.Product?.ImageUrl ?? string.Empty
            }).ToList()
        };
    }

    // =======================
    // ADMIN ORDERS
    // =======================
    private static AdminOrderDto ToAdmin(Order o) => new()
    {
        Id = o.Id,
        Status = o.Status,
        Subtotal = o.Subtotal,
        Discount = o.DiscountAmount,
        CouponCode = o.CouponCode,
        Total = o.TotalPrice,
        CreatedAt = AsUtc(o.CreatedAt),

        PaymentMethod = o.PaymentMethod,
        IsPaid = IsPaid(o),
        PaidAt = Utc(o.PaidAt),
        ConfirmedAt = Utc(o.ConfirmedAt),
        ShippedAt = Utc(o.ShippedAt),
        DeliveredAt = Utc(o.DeliveredAt),
        CancelledAt = Utc(o.CancelledAt),
        CourierName = o.CourierName,
        TrackingNumber = o.TrackingNumber,

        NextStatus = NextStatus(o),
        AwaitingPayment = IsAwaitingPayment(o),
        CanCancel = AdminCanCancel(o),
        RefundNeeded = RefundNeeded(o),

        UserSnapshot = new UserSnapshotDto
        {
            UserId = o.UserId,
            Name = o.User != null
                ? (o.User.FirstName + " " + o.User.LastName)
                : "Unknown Customer",
            Email = o.User?.Email ?? ""
        },

        Address = o.Address == null ? null : new OrderAddressDto
        {
            FullName = o.Address.FullName,
            PhoneNumber = o.Address.PhoneNumber,
            AddressLine = o.Address.AddressLine,
            City = o.Address.City,
            State = o.Address.State,
            PostalCode = o.Address.PostalCode
        },

        Items = o.OrderItems.Select(i => new OrderItemDto
        {
            Name = i.ProductName,
            Quantity = i.Quantity,
            Price = i.Price,
            Image = i.Product?.ImageUrl ?? ""
        }).ToList(),

        History = o.History
            .OrderBy(h => h.CreatedAt)
            .Select(h => new OrderHistoryDto
            {
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                Note = h.Note,
                ChangedBy = h.ChangedBy,
                CreatedAt = AsUtc(h.CreatedAt)
            }).ToList()
    };

    public async Task<List<AdminOrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllOrdersAsync();
        return orders.Select(ToAdmin).ToList();
    }

    public async Task<AdminOrderDto?> GetAdminOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);
        return order == null ? null : ToAdmin(order);
    }

    // =======================
    // UPDATE STATUS (ADMIN)
    // =======================
    public async Task<AdminOrderDto> UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusRequest request,
        string changedBy)
    {
        var status = (request.Status ?? "").Trim();

        if (string.Equals(status, Cancelled, StringComparison.OrdinalIgnoreCase))
            return await AdminCancelOrderAsync(orderId, request.Note, changedBy);

        var order = await _orderRepository.GetOrderByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found");

        var next = NextStatus(order);

        if (next == null)
        {
            throw new BadRequestException(order.Status switch
            {
                OrderStatuses.Delivered => "This order is already delivered",
                OrderStatuses.Cancelled => "This order is cancelled",
                _ when IsAwaitingPayment(order) =>
                    "This order is waiting for online payment. It can be confirmed once the customer pays.",
                _ => "This order can't be moved forward"
            });
        }

        if (!string.Equals(status, next, StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException(
                $"Orders move one step at a time. This order is {order.Status}, so the next step is {next}.");
        }

        var now = DateTime.UtcNow;
        string? note = request.Note;

        switch (next)
        {
            case OrderStatuses.Processing:
                order.ConfirmedAt = now;
                break;

            case OrderStatuses.Shipped:
                var courier = request.CourierName?.Trim();
                var tracking = request.TrackingNumber?.Trim();

                if (string.IsNullOrEmpty(courier) || string.IsNullOrEmpty(tracking))
                    throw new BadRequestException("Enter the courier name and tracking number to mark this order as shipped");

                order.CourierName = courier;
                order.TrackingNumber = tracking;
                order.ShippedAt = now;
                note = string.IsNullOrWhiteSpace(note) ? $"{courier} · {tracking}" : $"{courier} · {tracking} · {note.Trim()}";
                break;

            case OrderStatuses.Delivered:
                order.DeliveredAt = now;
                // Cash on delivery is collected at the door.
                order.PaidAt ??= now;
                break;
        }

        Record(order, next, changedBy, note);
        order.Status = next;

        await _orderRepository.SaveChangesAsync();

        return ToAdmin(order);
    }

    // =======================
    // CANCEL ORDER
    // =======================
    public async Task CancelOrderAsync(Guid orderId, Guid userId)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null || order.UserId != userId)
            throw new NotFoundException("Order not found");

        if (order.Status != Pending)
            throw new BadRequestException(order.Status switch
            {
                Cancelled => "This order is already cancelled",
                OrderStatuses.Paid or OrderStatuses.Processing =>
                    "This order is already being prepared. Contact us to cancel it.",
                _ => "This order has already shipped and can't be cancelled"
            });

        await CancelAsync(order, "Customer", "Cancelled by customer");
    }

    public async Task<AdminOrderDto> AdminCancelOrderAsync(Guid orderId, string? reason, string changedBy)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found");

        if (!AdminCanCancel(order))
            throw new BadRequestException(order.Status == Cancelled
                ? "This order is already cancelled"
                : "Orders can't be cancelled once they have shipped");

        var note = string.IsNullOrWhiteSpace(reason) ? "Cancelled by store" : reason.Trim();

        if (order.PaymentMethod == PaymentMethods.Online && IsPaid(order))
            note += " · refund needed";

        await CancelAsync(order, changedBy, note);

        return ToAdmin(order);
    }

    private async Task CancelAsync(Order order, string changedBy, string note)
    {
        await RestockAsync(order);

        Record(order, Cancelled, changedBy, note);
        order.Status = Cancelled;
        order.CancelledAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
    }

    private async Task RestockAsync(Order order)
    {
        foreach (var item in order.OrderItems)
        {
            var product = item.Product
                ?? await _productRepository.GetByIdAsync(item.ProductId);

            if (product != null)
                product.Stock += item.Quantity;
        }
    }
}
