using GovAuto.DTOs;
using GovAuto.Services.Interfaces;
using GovAuto.Services.Implementations;
using GovAuto.UOW;
using GovAuto.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GovAuto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IOtpService _otpService;
        private readonly JwtService _jwtService;
        private readonly IUnitOfWork _uow;

        public AuthController(IOtpService otpService, JwtService jwtService, IUnitOfWork uow)
        {
            _otpService = otpService;
            _jwtService = jwtService;
            _uow = uow;
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        {
            try
            {
                // Happy path: try to send the OTP
                await _otpService.SendOtpAsync(request.Email);
                return Ok(ApiResponse<string>.SuccessResponse(null, "OTP sent successfully. Please check your email."));
            }
            catch (InvalidOperationException ex)
            {
                // Catches the specific "OTP already sent" error
                // Returns HTTP 429 Too Many Requests with your custom response structure
                return StatusCode(429, ApiResponse<string>.FailResponse(ex.Message));
            }
            catch (Exception)
            {
                // General catch-all for any other unexpected errors (e.g., email service fails)
                // Returns HTTP 500 Internal Server Error
                return StatusCode(500, ApiResponse<string>.FailResponse("An unexpected error occurred while sending the OTP."));
            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            var isValid = await _otpService.VerifyOtpAsync(request.Email, request.Code);

            if (!isValid)
                return BadRequest(ApiResponse<string>.FailResponse("Invalid or expired OTP"));

            // 👇 Register or Login using UOW
            var (user, isNew) = await _uow.Users.UpsertOnLoginAsync(request.Email);
            await _uow.CommitAsync();
            var token = _jwtService.GenerateToken(user.Email, user.Role);
            //return Ok(new { Token = token, Role = user.Role });

           // var token = _jwtService.GenerateToken(request.Email);

            var response = new
            {
                token,
                firstLogin = isNew,
                user = new
                {
                    email = user.Email,
                    role = user.Role,
                    isProfileComplete = user.IsProfileComplete
                }
            };

            return Ok(ApiResponse<object>.SuccessResponse(response, isNew
                ? "User registered successfully"
                : "User logged in successfully"));
        }
    }
}