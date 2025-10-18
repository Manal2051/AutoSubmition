using GovAuto.Models;
using GovAuto.Responses;
using GovAuto.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GovAuto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class AdminController : ControllerBase
    {
        private readonly IAdminFormService _adminFormService;

        public AdminController(IAdminFormService adminFormService)
        {
            _adminFormService = adminFormService;
        }

        // ✅ GET: api/admin/forms?status=SubmittedForReview
        [HttpGet]
        public async Task<IActionResult> GetFormsByStatus([FromQuery] FormStatus status = FormStatus.SubmittedForReview)
        {
            var forms = await _adminFormService.GetFormsByStatusAsync(status);
            return Ok(ApiResponse<object>.SuccessResponse(forms, $"Forms with status {status} retrieved successfully."));
        }

        // ✅ POST: api/admin/approve/{formId}
        [HttpPost("approve/{formId}")]
        public async Task<IActionResult> ApproveForm(string formId)
        {
            var adminEmail = User.FindFirstValue(ClaimTypes.Email);
            await _adminFormService.ApproveFormAsync(formId, adminEmail);
            return Ok(ApiResponse<string>.SuccessResponse(null, $"Form approved by {adminEmail}."));
        }

        // ✅ POST: api/admin/reject/{formId}
        [HttpPost("reject/{formId}")]
        public async Task<IActionResult> RejectForm(string formId, [FromBody] string notes)
        {
            var adminEmail = User.FindFirstValue(ClaimTypes.Email);
            await _adminFormService.RejectFormAsync(formId, adminEmail, notes);
            return Ok(ApiResponse<string>.SuccessResponse(null, $"Form rejected by {adminEmail}."));
        }

        // ✅ PUT: api/admin/edit/{formId}
        [HttpPut("edit/{formId}")]
        public async Task<IActionResult> EditForm(string formId, [FromBody] IntakeFormData updatedData)
        {
            var adminEmail = User.FindFirstValue(ClaimTypes.Email);
            await _adminFormService.EditFormAsync(formId, updatedData, adminEmail);
            return Ok(ApiResponse<string>.SuccessResponse(null, $"Form {formId} updated successfully by {adminEmail}."));
        }

    }
}
