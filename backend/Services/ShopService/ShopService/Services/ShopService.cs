using ShopService.Data;
using ShopService.Models;
using Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ShopService.Services;

public interface IShopService
{
    Task<ShopDto> CreateShopAsync(CreateShopRequest request, Guid ownerId);
    Task<ShopDto?> GetShopByIdAsync(Guid shopId);
    Task<ShopDto?> GetShopByOwnerAsync(Guid ownerId);
    Task<List<NearbyShopsResponse>> GetNearbyShopsAsync(NearbyShopsRequest request);
    Task<ShopDto> UpdateShopAsync(Guid shopId, UpdateShopRequest request);
    Task<bool> DeleteShopAsync(Guid shopId);
    Task<List<ShopDto>> GetAllShopsAsync();
}

public class ShopServiceImpl : IShopService
{
    private readonly ShopDbContext _dbContext;
    private readonly ILogger<ShopServiceImpl> _logger;

    public ShopServiceImpl(ShopDbContext dbContext, ILogger<ShopServiceImpl> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<ShopDto> CreateShopAsync(CreateShopRequest request, Guid ownerId)
    {
        try
        {
            var shop = new Shop
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                Name = request.Name,
                Description = request.Description,
                Address = request.Address,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                PhoneNumber = request.PhoneNumber,
                IsOpen = true,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Shops.Add(shop);
            await _dbContext.SaveChangesAsync();

            return MapToDto(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating shop: {ex.Message}");
            throw;
        }
    }

    public async Task<ShopDto?> GetShopByIdAsync(Guid shopId)
    {
        try
        {
            var shop = await _dbContext.Shops.FindAsync(shopId);
            return shop == null ? null : MapToDto(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop: {ex.Message}");
            throw;
        }
    }

    public async Task<ShopDto?> GetShopByOwnerAsync(Guid ownerId)
    {
        try
        {
            var shop = await _dbContext.Shops.FirstOrDefaultAsync(s => s.OwnerId == ownerId);
            return shop == null ? null : MapToDto(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting shop by owner: {ex.Message}");
            throw;
        }
    }

    public async Task<List<NearbyShopsResponse>> GetNearbyShopsAsync(NearbyShopsRequest request)
    {
        try
        {
            var shops = await _dbContext.Shops.ToListAsync();

            var nearbyShops = shops
                .Where(s => CalculateDistance(request.Latitude, request.Longitude, s.Latitude, s.Longitude) <= request.RadiusInKm)
                .Select(s => new NearbyShopsResponse
                {
                    ShopId = s.Id,
                    ShopName = s.Name,
                    Address = s.Address,
                    Distance = CalculateDistance(request.Latitude, request.Longitude, s.Latitude, s.Longitude),
                    IsOpen = s.IsOpen,
                    PhoneNumber = s.PhoneNumber
                })
                .OrderBy(s => s.Distance)
                .ToList();

            return nearbyShops;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting nearby shops: {ex.Message}");
            throw;
        }
    }

    public async Task<ShopDto> UpdateShopAsync(Guid shopId, UpdateShopRequest request)
    {
        try
        {
            var shop = await _dbContext.Shops.FindAsync(shopId);
            if (shop == null)
                throw new Exception("Shop not found");

            if (!string.IsNullOrWhiteSpace(request.Name))
                shop.Name = request.Name;
            if (!string.IsNullOrWhiteSpace(request.Description))
                shop.Description = request.Description;
            if (!string.IsNullOrWhiteSpace(request.Address))
                shop.Address = request.Address;
            if (request.Latitude.HasValue)
                shop.Latitude = request.Latitude.Value;
            if (request.Longitude.HasValue)
                shop.Longitude = request.Longitude.Value;
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                shop.PhoneNumber = request.PhoneNumber;
            if (request.IsOpen.HasValue)
                shop.IsOpen = request.IsOpen.Value;

            shop.UpdatedAt = DateTime.UtcNow;

            _dbContext.Shops.Update(shop);
            await _dbContext.SaveChangesAsync();

            return MapToDto(shop);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating shop: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> DeleteShopAsync(Guid shopId)
    {
        try
        {
            var shop = await _dbContext.Shops.FindAsync(shopId);
            if (shop == null)
                return false;

            _dbContext.Shops.Remove(shop);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting shop: {ex.Message}");
            throw;
        }
    }

    public async Task<List<ShopDto>> GetAllShopsAsync()
    {
        try
        {
            var shops = await _dbContext.Shops.ToListAsync();
            return shops.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting all shops: {ex.Message}");
            throw;
        }
    }

    private ShopDto MapToDto(Shop shop)
    {
        return new ShopDto
        {
            Id = shop.Id,
            OwnerId = shop.OwnerId,
            Name = shop.Name,
            Description = shop.Description,
            Address = shop.Address,
            Latitude = shop.Latitude,
            Longitude = shop.Longitude,
            PhoneNumber = shop.PhoneNumber,
            IsOpen = shop.IsOpen,
            CreatedAt = shop.CreatedAt
        };
    }

    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Haversine formula to calculate distance between two points
        const double R = 6371; // Earth's radius in km
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Asin(Math.Sqrt(a));
        return R * c;
    }
}
