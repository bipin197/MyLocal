namespace AuthService.Services;

public interface IOtpService
{
    Task<string> GenerateAndSendOtpAsync(string phoneNumber);
    Task<bool> VerifyOtpAsync(string phoneNumber, string otp);
}

public class OtpService : IOtpService
{
    private readonly AuthService.Data.AuthDbContext _dbContext;
    private readonly ILogger<OtpService> _logger;

    public OtpService(AuthService.Data.AuthDbContext dbContext, ILogger<OtpService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GenerateAndSendOtpAsync(string phoneNumber)
    {
        try
        {
            // Generate 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();
            var otpExpiry = DateTime.UtcNow.AddMinutes(10);

            // Mark previous OTPs as used
            var previousOtps = _dbContext.OtpRecords
                .Where(o => o.PhoneNumber == phoneNumber && !o.IsUsed)
                .ToList();

            foreach (var prevOtp in previousOtps)
            {
                prevOtp.IsUsed = true;
            }

            // Create new OTP record
            var otpRecord = new Models.OtpRecord
            {
                Id = Guid.NewGuid(),
                PhoneNumber = phoneNumber,
                OtpCode = otp,
                ExpiryTime = otpExpiry,
                IsUsed = false
            };

            _dbContext.OtpRecords.Add(otpRecord);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"OTP generated for {phoneNumber}: {otp}");

            // TODO: Integrate with MSG91 or similar service to send actual SMS
            // For now, returning the OTP for testing purposes
            return otp;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating OTP: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string otp)
    {
        try
        {
            var otpRecord = _dbContext.OtpRecords
                .Where(o => o.PhoneNumber == phoneNumber 
                    && o.OtpCode == otp 
                    && !o.IsUsed 
                    && o.ExpiryTime > DateTime.UtcNow)
                .FirstOrDefault();

            if (otpRecord == null)
            {
                return false;
            }

            otpRecord.IsUsed = true;
            _dbContext.OtpRecords.Update(otpRecord);
            await _dbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error verifying OTP: {ex.Message}");
            return false;
        }
    }
}
