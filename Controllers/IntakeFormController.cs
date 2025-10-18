using GovAuto.DTOs;
using GovAuto.Models;
using GovAuto.Responses;
using GovAuto.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class IntakeFormController : ControllerBase
{
    private readonly IIntakeFormService _formService;
    

    public IntakeFormController(IIntakeFormService formService)
    {
        _formService = formService;
    }
    [HttpGet("{id}")]
    [Authorize(Roles = nameof(Roles.Admin))] // فقط الأدمن يقدر يجيب أي فورم بالـ ID
    public async Task<IActionResult> GetById(string id)
    {
        var form = await _formService.GetByIdAsync(id);
        if (form == null)
            return NotFound(ApiResponse<string>.FailResponse("Form not found."));

        return Ok(ApiResponse<object>.SuccessResponse(form, "Form retrieved successfully."));
    }

    // GET: api/intakeform
    [HttpGet]
  
    public async Task<IActionResult> GetForm()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var form = await _formService.GetOrCreateFormForUserAsync(email);
        return Ok(ApiResponse<object>.SuccessResponse(form, "Form data retrieved successfully."));
    }

    // PUT: api/intakeform
    [HttpPut]
    [Authorize(Roles = nameof(Roles.User))]
    public async Task<IActionResult> SaveDraft([FromBody] UpdateIntakeFormRequest request)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        await _formService.SaveDraftAsync(email, request.Data);
        return Ok(ApiResponse<string>.SuccessResponse(null, "Draft saved successfully."));
    }
    [Authorize(Roles = nameof(Roles.User))]
    // POST: api/intakeform/submit
    [HttpPost("submit")]
    public async Task<IActionResult> SubmitForm()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        try
        {
            await _formService.SubmitFormAsync(email);
            return Ok(ApiResponse<string>.SuccessResponse(null, "Form submitted successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
        }
    }
}