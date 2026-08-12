using SupplementStore.Application.DTOs.Orders;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    // =======================
    // CHECKOUT
    // =======================
    public async Task<Guid> CheckoutAsync(
        Guid userId,
        Guid addressId,
        Guid? productId,
        int quantity)
    {
        List<CartItem> cartItems = new();

        if (productId.HasValue)
        {
            var product = await _productRepository.GetByIdAsync(productId.Value);

            if (product == null)
                throw new Exception("Product not found");

            if (product.Stock < quantity)
                throw new Exception("Not enough stock");

            cartItems.Add(new CartItem
            {
                ProductId = product.Id,
                Quantity = quantity,
                Product = product
            });
        }
        else
        {
            cartItems = await _cartRepository.GetByUserIdAsync(userId);

            if (!cartItems.Any())
                throw new Exception("Cart is empty");
        }

        decimal totalPrice = cartItems.Sum(x =>
            (x.Product?.Price ?? 0) * x.Quantity);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            AddressId = addressId,
            TotalPrice = totalPrice,
            Status = "Pending"
        };

        await _orderRepository.AddOrderAsync(order);

        var orderItems = cartItems.Select(x => new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            ProductId = x.ProductId,
            ProductName = x.Product?.Name ?? "",
            Price = x.Product?.Price ?? 0,
            Quantity = x.Quantity
        }).ToList();

        await _orderRepository.AddOrderItemsAsync(orderItems);

        await _cartRepository.DeleteRangeAsync(
            await _cartRepository.GetByUserIdAsync(userId)
        );

        await _orderRepository.SaveChangesAsync();

        return order.Id;
    }

    // =======================
    // USER ORDERS (optional)
    // =======================
    public async Task<List<object>> GetOrdersAsync(Guid userId)
    {
        var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

        return orders.Select(x => new
        {
            x.Id,
            x.TotalPrice,
            x.Status,
            x.CreatedAt
        }).Cast<object>().ToList();
    }

    // =======================
    // ORDER DETAILS
    // =======================
    public async Task<OrderResponse?> GetOrderByIdAsync(Guid orderId)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null)
            return null;

        return new OrderResponse
        {
            Id = order.Id,
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            CreatedAt = order.CreatedAt,

            Items = order.OrderItems.Select(i => new OrderItemResponse
            {
                ProductName = i.ProductName,
                Price = i.Price,
                Quantity = i.Quantity
            }).ToList()
        };
    }

    // =======================
    // UPDATE STATUS (IMPORTANT FIX)
    // =======================
    public async Task UpdateOrderStatusAsync(Guid orderId, string status)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null)
            throw new Exception("Order not found");

        var validStatuses = new[]
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        if (!validStatuses.Contains(status))
            throw new Exception("Invalid status");

        order.Status = status;

        await _orderRepository.SaveChangesAsync();
    }

    // =======================
    // ADMIN ORDERS (🔥 FIXED USER + ITEMS)
    // =======================
    public async Task<List<AdminOrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllOrdersAsync();

        return orders.Select(o => new AdminOrderDto
        {
            Id = o.Id,
            Status = o.Status,
            Total = o.TotalPrice,
            CreatedAt = o.CreatedAt,

            // 🔥 FIX: SAFE USER HANDLING
            UserSnapshot = new UserSnapshotDto
            {
                UserId = o.UserId,
                Name = o.User != null
                    ? (o.User.FirstName + " " + o.User.LastName)
                    : "Unknown Customer",
                Email = o.User?.Email ?? ""
            },

            // 🔥 FIX: SAFE ITEMS + IMAGE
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
    public async Task CancelOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);

        if (order == null)
            throw new Exception("Order not found");

        if (order.Status != "Pending")
            throw new Exception("Only pending orders can be cancelled");

        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);

            if (product != null)
            {
                product.Stock += item.Quantity;
            }
        }

        order.Status = "Cancelled";

        await _orderRepository.SaveChangesAsync();
    }




}