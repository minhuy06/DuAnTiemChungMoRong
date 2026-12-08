using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Children;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.PhuHuynh)]
public class ChildrenController : ControllerBase
{
    private readonly IChildProfileService _childProfileService;

    public ChildrenController(IChildProfileService childProfileService)
    {
        _childProfileService = childProfileService;
    }

    private string GetCurrentMaTk() =>
        User.FindFirstValue(CurrentUserClaims.MaTK) ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    /// <summary>Danh sách hồ sơ trẻ thuộc phụ huynh đang đăng nhập.</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyChildren()
    {
        var result = await _childProfileService.GetMyChildrenAsync(GetCurrentMaTk());
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>Chi tiết một hồ sơ trẻ (chỉ của phụ huynh hiện tại).</summary>
    [HttpGet("{maHoSoTre}")]
    public async Task<IActionResult> GetById(string maHoSoTre)
    {
        var result = await _childProfileService.GetByIdAsync(GetCurrentMaTk(), maHoSoTre);
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>Thêm hồ sơ trẻ mới.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChildProfileDto dto)
    {
        var result = await _childProfileService.CreateAsync(GetCurrentMaTk(), dto);
        if (result.IsSuccess)
            return StatusCode(StatusCodes.Status201Created, result.Response);
        return StatusCode(result.StatusCode, result.Response);
    }

    /// <summary>Cập nhật hồ sơ trẻ.</summary>
    [HttpPut("{maHoSoTre}")]
    public async Task<IActionResult> Update(string maHoSoTre, [FromBody] UpdateChildProfileDto dto)
    {
        var result = await _childProfileService.UpdateAsync(GetCurrentMaTk(), maHoSoTre, dto);
        return StatusCode(result.StatusCode, result.Response);
    }
}
