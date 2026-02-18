namespace Shared.DTOs;

public class AuthLoginRequest
{
    public string PhoneNumber { get; set; } = null!;
}

public class AuthSendOtpResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string OtpId { get; set; } = null!;
}

public class AuthVerifyOtpRequest
{
    public string PhoneNumber { get; set; } = null!;
    public string Otp { get; set; } = null!;
}

public class AuthVerifyOtpResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string? Token { get; set; }
    public UserDto? User { get; set; }
}

public class AuthRegisterRequest
{
    public string PhoneNumber { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Role { get; set; } = "Customer"; // Customer, ShopOwner, Admin
}

public class UserDto
{
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Role { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class TokenRefreshRequest
{
    public string RefreshToken { get; set; } = null!;
}

public class TokenRefreshResponse
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string Message { get; set; } = null!;
}
