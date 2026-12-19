using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.DTOs.Common;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/immunization-book")]
public class ImmunizationBookController : ControllerBase
{
    private readonly IImmunizationBookService _bookService;

    public ImmunizationBookController(IImmunizationBookService bookService)
    {
        _bookService = bookService;
    }

    private string GetCurrentMaTk() =>
        User.FindFirstValue(CurrentUserClaims.MaTK) ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet("children")]
    [Authorize(Roles = Roles.PhuHuynh)]
    public async Task<IActionResult> GetMyChildren()
    {
        var result = await _bookService.GetMyChildrenAsync(GetCurrentMaTk());
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("vaccines")]
    [AllowAnonymous]
    public async Task<IActionResult> GetVaccines()
    {
        var list = await _bookService.GetVaccinesForFilterAsync();
        return Ok(ApiResponse<List<VaccineOptionDto>>.Ok(list));
    }

    [HttpGet("history")]
    [Authorize(Roles = Roles.PhuHuynh)]
    public async Task<IActionResult> GetHistory(
        [FromQuery] string? maHoSoTre,
        [FromQuery] DateOnly? tuNgay,
        [FromQuery] DateOnly? denNgay,
        [FromQuery] string? maVacXin)
    {
        var result = await _bookService.GetHistoryAsync(GetCurrentMaTk(), new ImmunizationHistoryFilterDto
        {
            MaHoSoTre = maHoSoTre,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            MaVacXin = maVacXin
        });
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("history/{maThucHienTiem}")]
    [Authorize(Roles = Roles.PhuHuynh)]
    public async Task<IActionResult> GetHistoryDetail(string maThucHienTiem)
    {
        var result = await _bookService.GetHistoryDetailAsync(GetCurrentMaTk(), maThucHienTiem);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("verify-qr")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyQr([FromQuery] string code)
    {
        var result = await _bookService.VerifyCertificateByQrAsync(code);
        return StatusCode(result.StatusCode, result.Response);
    }
}
