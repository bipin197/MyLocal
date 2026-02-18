using OrderService.Data;
using OrderService.Models;
using Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace OrderService.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(Guid customerId, CreateOrderRequest request);
    Task<OrderDto?> GetOrderByIdAsync(Guid orderId);
    Task<List<OrderListResponse>> GetCustomerOrdersAsync(Guid customerId);
    Task<List<OrderListResponse>> GetShopOrdersAsync(Guid shopId);
    Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request);
    Task<bool> CancelOrderAsync(Guid orderId);
    Task<OrderStatsDto> GetShopStatsAsync(Guid shopId);
}

public class OrderServiceImpl : IOrderService
{
    private readonly OrderDbContext _dbContext;
    private readonly ILogger<OrderServiceImpl> _logger;

    public OrderServiceImpl(OrderDbContext dbContext, ILogger<OrderServiceImpl> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<OrderDto> CreateOrderAsync(Guid customerId, CreateOrderRequest request)
    {
        try
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                ShopId = request.ShopId,
                Status = "Pending",
                PickupTime = request.PreferredPickupTime,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;
            foreach (var item in request.Items)
            {
                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    ProductName = $"Product-{item.ProductId}", // In real app, fetch from ProductService
                    Quantity = item.Quantity,
                    Price = 0, // In real app, fetch from ProductService
                    Subtotal = 0
                };
                order.Items.Add(orderItem);
                totalAmount += orderItem.Subtotal;
            }

            order.TotalAmount = totalAmount;

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            return MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating order: {ex.Message}");
            throw;
        }
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId)
    {
        try
        {
            var order = await _dbContext.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            return order == null ? null : MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting order: {ex.Message}");
            throw;
        }
    }

    public async Task<List<OrderListResponse>> GetCustomerOrdersAsync(Guid customerId)
    {
        try
        {
            var orders = await _dbContext.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(o => new OrderListResponse
            {
                Id = o.Id,
                ShopName = $"Shop-{o.ShopId}", // In real app, fetch from ShopService
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                PickupTime = o.PickupTime
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting customer orders: {ex.Message}");
            throw;
        }
    }

    public async Task<List<OrderListResponse>> GetShopOrdersAsync(Guid shopId)
    {
        try
        {
            var orders = await _dbContext.Orders
                .Where(o => o.ShopId == shopId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(o => new OrderListResponse
            {
                Id = o.Id,
                ShopName = $"Shop-{o.ShopId}",
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                PickupTime = o.PickupTime
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop orders: {ex.Message}");
            throw;
        }
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request)
    {
        try
        {
            var order = await _dbContext.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new Exception("Order not found");

            order.Status = request.Status;
            order.UpdatedAt = DateTime.UtcNow;

            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();

            return MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating order status: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> CancelOrderAsync(Guid orderId)
    {
        try
        {
            var order = await _dbContext.Orders.FindAsync(orderId);
            if (order == null)
                return false;

            // Can only cancel pending or confirmed orders
            if (order.Status != "Pending" && order.Status != "Confirmed")
                throw new Exception("Cannot cancel order in current status");

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error cancelling order: {ex.Message}");
            throw;
        }
    }

    public async Task<OrderStatsDto> GetShopStatsAsync(Guid shopId)
    {
        try
        {
            var orders = await _dbContext.Orders
                .Where(o => o.ShopId == shopId)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var todayOrders = orders.Where(o => o.CreatedAt.Date == today).ToList();

            return new OrderStatsDto
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                CompletedOrders = orders.Count(o => o.Status == "Completed"),
                TotalRevenue = orders.Sum(o => o.TotalAmount),
                TodayRevenue = todayOrders.Sum(o => o.TotalAmount)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop stats: {ex.Message}");
            throw;
        }
    }

    private OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            ShopId = order.ShopId,
            ShopName = $"Shop-{order.ShopId}",
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price,
                Subtotal = i.Subtotal
            }).ToList(),
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            PickupTime = order.PickupTime,
            Notes = order.Notes
        };
    }
}
