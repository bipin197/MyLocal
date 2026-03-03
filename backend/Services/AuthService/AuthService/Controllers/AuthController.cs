using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;
using AuthService.Services;

namespace AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOtpService _otpService;
    private readonly ITokenService _tokenService;
    private readonly AuthService.Data.AuthDbContext _dbContext;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IOtpService otpService, ITokenService tokenService, AuthService.Data.AuthDbContext dbContext, ILogger<AuthController> logger)
    {
        _otpService = otpService;
        _tokenService = tokenService;
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpPost("send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] AuthLoginRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                return BadRequest(new { message = "Phone number is required" });

            var otp = await _otpService.GenerateAndSendOtpAsync(request.PhoneNumber);

            return Ok(new AuthSendOtpResponse
            {
                Success = true,
                Message = "OTP sent successfully",
                OtpId = request.PhoneNumber
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending OTP: {ex.Message}");
            return StatusCode(500, new { message = "Error sending OTP" });
        }
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] AuthVerifyOtpRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.Otp))
                return BadRequest(new { message = "Phone number and OTP are required" });

            var isValid = await _otpService.VerifyOtpAsync(request.PhoneNumber, request.Otp);

            if (!isValid)
                return Unauthorized(new AuthVerifyOtpResponse
                {
                    Success = false,
                    Message = "Invalid OTP"
                });

            // Check if user exists
            var user = _dbContext.Users.FirstOrDefault(u => u.PhoneNumber == request.PhoneNumber);

            if (user == null)
            {
                // Return response indicating user needs to register
                return Ok(new AuthVerifyOtpResponse
                {
                    Success = true,
                    Message = "OTP verified. Please register to continue",
                    Token = null,
                    User = null
                });
            }

            // User exists, generate token
            user.IsVerified = true;
            user.RefreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.PhoneNumber, user.Role);

            return Ok(new AuthVerifyOtpResponse
            {
                Success = true,
                Message = "OTP verified successfully",
                Token = accessToken,
                User = new UserDto
                {
                    Id = user.Id,
                    PhoneNumber = user.PhoneNumber,
                    Name = user.Name,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error verifying OTP: {ex.Message}");
            return StatusCode(500, new { message = "Error verifying OTP" });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRegisterRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new { message = "Phone number and name are required" });

            // Check if user already exists
            var existingUser = _dbContext.Users.FirstOrDefault(u => u.PhoneNumber == request.PhoneNumber);
            if (existingUser != null)
                return BadRequest(new { message = "User already registered" });

            var user = new AuthService.Models.User
            {
                Id = Guid.NewGuid(),
                PhoneNumber = request.PhoneNumber,
                Name = request.Name,
                Role = request.Role,
                IsVerified = true,
                RefreshToken = _tokenService.GenerateRefreshToken(),
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.PhoneNumber, user.Role);

            return CreatedAtAction(nameof(Register), new
            {
                Success = true,
                Message = "User registered successfully",
                Token = accessToken,
                User = new UserDto
                {
                    Id = user.Id,
                    PhoneNumber = user.PhoneNumber,
                    Name = user.Name,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error registering user: {ex.Message}");
            return StatusCode(500, new { message = "Error registering user" });
        }
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] TokenRefreshRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { message = "Refresh token is required" });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                return Unauthorized(new TokenRefreshResponse
                {
                    Success = false,
                    Message = "Invalid or expired refresh token"
                });

            var newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.PhoneNumber, user.Role);

            return Ok(new TokenRefreshResponse
            {
                Success = true,
                Token = newAccessToken,
                Message = "Token refreshed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error refreshing token: {ex.Message}");
            return StatusCode(500, new { message = "Error refreshing token" });
        }
    }

    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid user ID" });

            var user = _dbContext.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new UserDto
            {
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                Name = user.Name,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting profile: {ex.Message}");
            return StatusCode(500, new { message = "Error getting profile" });
        }
    }
}
