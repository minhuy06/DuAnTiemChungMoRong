using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Profile;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Profile;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.PhuHuynh)]
public class ProfileController : ControllerBase
{
    private readonly IParentProfileService _profileService;

    public ProfileController(IParentProfileService profileService)
    {
        _profileService = profileService;
    }

    private string GetCurrentMaTk() =>
        User.FindFirstValue(CurrentUserClaims.MaTK) ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetMyProfile()
    {
        var result = await _profileService.GetProfileAsync(GetCurrentMaTk());
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateParentProfileDto dto)
    {
        var result = await _profileService.UpdateProfileAsync(GetCurrentMaTk(), dto);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var result = await _profileService.ChangePasswordAsync(GetCurrentMaTk(), dto);
        return StatusCode(result.StatusCode, result.Response);
    }
}