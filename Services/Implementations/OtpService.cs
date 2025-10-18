using GovAuto.Services.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;
using StackExchange.Redis;
using BCrypt.Net;

namespace GovAuto.Services.Implementations
{
    public class OtpService : IOtpService
    {
        private readonly IConfiguration _config;
        private readonly IConnectionMultiplexer _redis;

        public OtpService(IConfiguration config, IConnectionMultiplexer redis)
        {
            _config = config;
            _redis = redis;
        }

        public async Task SendOtpAsync(string email, string purpose = "login")
        {
            var db = _redis.GetDatabase();
            var key = $"otp:{email.ToLower()}:{purpose}";

            // Check if already sent recently (cooldown)
            if (await db.KeyExistsAsync(key))
                throw new InvalidOperationException("OTP already sent. Please wait before requesting again.");

            var rawCode = new Random().Next(100000, 999999).ToString();
            var hashedCode = BCrypt.Net.BCrypt.HashPassword(rawCode);

            // Store hashed OTP in Redis for 5 minutes
            await db.StringSetAsync(key, hashedCode, TimeSpan.FromMinutes(5));

            await SendEmailAsync(email, rawCode);
        }

        private async Task SendEmailAsync(string email, string code)
        {
            var apiKey = _config["SendGrid:ApiKey"];
            var fromEmail = _config["SendGrid:FromEmail"];
            var client = new SendGridClient(apiKey);

            var from = new EmailAddress(fromEmail, "GovAuto System");
            var to = new EmailAddress(email);
            var subject = "Your OTP Code";
            var html = $@"
<div style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px; border-radius: 10px; max-width: 500px; margin: auto;'>
    <h2 style='color: #2c3e50; text-align: center;'>GovAuto Verification Code</h2>
    <p style='font-size: 16px; color: #333;'>Dear user,</p>
    <p style='font-size: 16px; color: #333;'>
        Your one-time password (OTP) is:
    </p>
    <div style='text-align: center; margin: 20px 0;'>
        <span style='display: inline-block; font-size: 24px; font-weight: bold; color: #007bff; background-color: #eef6ff; padding: 10px 20px; border-radius: 8px; letter-spacing: 2px; user-select: all;'>
            {code}
        </span>
    </div>
    <p style='font-size: 14px; color: #555;'>This code will expire in <strong>5 minutes</strong>.</p>
    <p style='font-size: 14px; color: #555;'>If you didn’t request this, please ignore this email.</p>
    <hr style='margin: 20px 0; border: none; border-top: 1px solid #ddd;'/>
    <p style='text-align: center; font-size: 14px; color: #777;'>Regards,<br/>GovAuto Support</p>
</div>";


            var msg = MailHelper.CreateSingleEmail(from, to, subject, $"Code: {code}", html);
            msg.ReplyTo = from;

            var response = await client.SendEmailAsync(msg);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"SendGrid failed: {response.StatusCode}");
        }

        public async Task<bool> VerifyOtpAsync(string email, string code, string purpose = "login")
        {
            var db = _redis.GetDatabase();
            var key = $"otp:{email.ToLower()}:{purpose}";

            var storedHashedOtp = await db.StringGetAsync(key);
            if (storedHashedOtp.IsNullOrEmpty)
                return false;

            var isValid = BCrypt.Net.BCrypt.Verify(code, storedHashedOtp);

            // Delete OTP after successful verification
            if (isValid)
                await db.KeyDeleteAsync(key);

            return isValid;
        }

        public async Task<bool> IsRateLimitedAsync(string email, string purpose = "login")
        {
            var db = _redis.GetDatabase();
            var key = $"otp:rate:{email.ToLower()}:{purpose}";
            if (await db.KeyExistsAsync(key)) return true;

            // Set cooldown (e.g. 30 seconds between sends)
            await db.StringSetAsync(key, "1", TimeSpan.FromSeconds(30));
            return false;
        }
    }
}
