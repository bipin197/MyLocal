namespace Shared.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!; // Pending, Confirmed, Preparing, Ready, Picked, Completed, Cancelled
    public DateTime CreatedAt { get; set; }
    public DateTime? PickupTime { get; set; }
    public string? Notes { get; set; }
}

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Subtotal { get; set; }
}

public class CreateOrderRequest
{
    public Guid ShopId { get; set; }
    public List<OrderItemRequest> Items { get; set; } = [];
    public DateTime? PreferredPickupTime { get; set; }
    public string? Notes { get; set; }
}

public class OrderItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = null!;
}

public class OrderListResponse
{
    public Guid Id { get; set; }
    public string ShopName { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? PickupTime { get; set; }
}

public class OrderStatsDto
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TodayRevenue { get; set; }
}
