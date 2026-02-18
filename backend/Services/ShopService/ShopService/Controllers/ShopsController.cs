using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using ShopService.Services;

namespace ShopService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopsController : ControllerBase
{
    private readonly IShopService _shopService;
    private readonly ILogger<ShopsController> _logger;

    public ShopsController(IShopService shopService, ILogger<ShopsController> logger)
    {
        _shopService = shopService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateShop([FromBody] CreateShopRequest request)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user ID" });

            var shop = await _shopService.CreateShopAsync(request, userId);
            return CreatedAtAction(nameof(GetShop), new { id = shop.Id }, shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating shop: {ex.Message}");
            return StatusCode(500, new { message = "Error creating shop" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetShop(Guid id)
    {
        try
        {
            var shop = await _shopService.GetShopByIdAsync(id);
            if (shop == null)
                return NotFound(new { message = "Shop not found" });

            return Ok(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop: {ex.Message}");
            return StatusCode(500, new { message = "Error getting shop" });
        }
    }

    [HttpGet("owner/{ownerId}")]
    public async Task<IActionResult> GetShopByOwner(Guid ownerId)
    {
        try
        {
            var shop = await _shopService.GetShopByOwnerAsync(ownerId);
            if (shop == null)
                return NotFound(new { message = "Shop not found" });

            return Ok(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop: {ex.Message}");
            return StatusCode(500, new { message = "Error getting shop" });
        }
    }

    [HttpPost("nearby")]
    public async Task<IActionResult> GetNearbyShops([FromBody] NearbyShopsRequest request)
    {
        try
        {
            var shops = await _shopService.GetNearbyShopsAsync(request);
            return Ok(shops);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting nearby shops: {ex.Message}");
            return StatusCode(500, new { message = "Error getting nearby shops" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllShops()
    {
        try
        {
            var shops = await _shopService.GetAllShopsAsync();
            return Ok(shops);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shops: {ex.Message}");
            return StatusCode(500, new { message = "Error getting shops" });
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateShop(Guid id, [FromBody] UpdateShopRequest request)
    {
        try
        {
            var shop = await _shopService.UpdateShopAsync(id, request);
            return Ok(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating shop: {ex.Message}");
            return StatusCode(500, new { message = "Error updating shop" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteShop(Guid id)
    {
        try
        {
            var result = await _shopService.DeleteShopAsync(id);
            if (!result)
                return NotFound(new { message = "Shop not found" });

            return Ok(new { message = "Shop deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting shop: {ex.Message}");
            return StatusCode(500, new { message = "Error deleting shop" });
        }
    }
}
