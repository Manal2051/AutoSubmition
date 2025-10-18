namespace GovAuto.Services.Interfaces
{
    public interface IOtpService
    {
        /// <summary>
        /// Generate and send a one-time password to the given email.
        /// </summary>
        Task SendOtpAsync(string email, string purpose = "login");

        /// <summary>
        /// Verify the OTP code for a specific email and purpose.
        /// </summary>
        Task<bool> VerifyOtpAsync(string email, string code, string purpose = "login");

        /// <summary>
        /// Check if the user exceeded OTP send limits.
        /// </summary>
        Task<bool> IsRateLimitedAsync(string email, string purpose = "login");
    }
}
