using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var customerId))
                return Unauthorized(new { message = "Invalid user ID" });

            var order = await _orderService.CreateOrderAsync(customerId, request);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating order: {ex.Message}");
            return StatusCode(500, new { message = "Error creating order" });
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        try
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting order: {ex.Message}");
            return StatusCode(500, new { message = "Error getting order" });
        }
    }

    [HttpGet("customer/my-orders")]
    [Authorize]
    public async Task<IActionResult> GetMyOrders()
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var customerId))
                return Unauthorized(new { message = "Invalid user ID" });

            var orders = await _orderService.GetCustomerOrdersAsync(customerId);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting customer orders: {ex.Message}");
            return StatusCode(500, new { message = "Error getting orders" });
        }
    }

    [HttpGet("shop/{shopId}")]
    [Authorize]
    public async Task<IActionResult> GetShopOrders(Guid shopId)
    {
        try
        {
            var orders = await _orderService.GetShopOrdersAsync(shopId);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop orders: {ex.Message}");
            return StatusCode(500, new { message = "Error getting orders" });
        }
    }

    [HttpPut("{id}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
    {
        try
        {
            var order = await _orderService.UpdateOrderStatusAsync(id, request);
            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating order status: {ex.Message}");
            return StatusCode(500, new { message = "Error updating order" });
        }
    }

    [HttpPost("{id}/cancel")]
    [Authorize]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        try
        {
            var result = await _orderService.CancelOrderAsync(id);
            if (!result)
                return NotFound(new { message = "Order not found" });

            return Ok(new { message = "Order cancelled successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error cancelling order: {ex.Message}");
            return StatusCode(500, new { message = "Error cancelling order" });
        }
    }

    [HttpGet("shop/{shopId}/stats")]
    [Authorize]
    public async Task<IActionResult> GetShopStats(Guid shopId)
    {
        try
        {
            var stats = await _orderService.GetShopStatsAsync(shopId);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop stats: {ex.Message}");
            return StatusCode(500, new { message = "Error getting stats" });
        }
    }
}
