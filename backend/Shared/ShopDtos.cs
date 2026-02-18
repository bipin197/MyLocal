namespace Shared.DTOs;

public class ShopDto
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Address { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public bool IsOpen { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductDto>? Products { get; set; }
}

public class CreateShopRequest
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Address { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string PhoneNumber { get; set; } = null!;
}

public class UpdateShopRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PhoneNumber { get; set; }
    public bool? IsOpen { get; set; }
}

public class NearbyShopsRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double RadiusInKm { get; set; } = 5; // Default 5km
}

public class NearbyShopsResponse
{
    public Guid ShopId { get; set; }
    public string ShopName { get; set; } = null!;
    public string Address { get; set; } = null!;
    public double Distance { get; set; }
    public bool IsOpen { get; set; }
    public string PhoneNumber { get; set; } = null!;
}
