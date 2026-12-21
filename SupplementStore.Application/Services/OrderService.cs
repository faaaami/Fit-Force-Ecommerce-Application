using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Coupons;
using SupplementStore.Application.DTOs.Orders;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class OrderService : IOrderService
{
    private const string Pending = "Pending";
    private const string Cancelled = "Cancelled";

    private static readonly string[] AdminStatuses =
    {
        "Pending",
        "Processing",
        "Shipped",
        "Delivered",
        "Cancelled"
    };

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
        string? couponCode = null)
    {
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
            Status = Pending
        };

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
    // UPDATE STATUS (ADMIN)
    // =======================
    public async Task UpdateOrderStatusAsync(Guid orderId, string status)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId)
            ?? throw new NotFoundException("Order not found");

        if (!AdminStatuses.Contains(status))
            throw new BadRequestException("Invalid status");

        if (order.Status == status)
            return;

        if (order.Status == Cancelled)
            throw new BadRequestException("A cancelled order can't be reopened");

        if (status == Cancelled)
            await RestockAsync(order);

        order.Status = status;

        await _orderRepository.SaveChangesAsync();
    }

    // =======================
    // ADMIN ORDERS
    // =======================
    public async Task<List<AdminOrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllOrdersAsync();

        return orders.Select(o => new AdminOrderDto
        {
            Id = o.Id,
            Status = o.Status,
            Subtotal = o.Subtotal,
            Discount = o.DiscountAmount,
            CouponCode = o.CouponCode,
            Total = o.TotalPrice,
            CreatedAt = AsUtc(o.CreatedAt),

            UserSnapshot = new UserSnapshotDto
            {
                UserId = o.UserId,
                Name = o.User != null
                    ? (o.User.FirstName + " " + o.User.LastName)
                    : "Unknown Customer",
                Email = o.User?.Email ?? ""
            },

            Items = o.OrderItems.Select(i => new OrderItemDto
            {
                Name = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price,
                Image = i.Product?.ImageUrl ?? ""
            }).ToList()
        }).ToList();
    }

    // =======================
    // CANCEL ORDER
    // =======================
    // Customers (userId set) may cancel only their own pending orders.
    public async Task CancelOrderAsync(Guid orderId, Guid? userId = null)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null || (userId.HasValue && order.UserId != userId.Value))
            throw new NotFoundException("Order not found");

        if (order.Status != Pending)
            throw new BadRequestException("Only pending orders can be cancelled");

        await RestockAsync(order);

        order.Status = Cancelled;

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
