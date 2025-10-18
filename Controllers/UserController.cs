using AutoMapper;
using GovAuto.DTOs;
using GovAuto.Models;
using GovAuto.Responses;
using GovAuto.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GovAuto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(Roles.User))]

    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
    

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return Unauthorized(ApiResponse<string>.FailResponse("User email not found in token."));

            var result = await _userService.GetUserAsync(email);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateUser([FromBody] UpdateUserRequest request)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return Unauthorized(ApiResponse<string>.FailResponse("User email not found in token."));

            var result = await _userService.CreateOrUpdateUserAsync(email, request);
            return Ok(result);
        }
    }
}
