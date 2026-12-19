using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.DieuDuong + "," + Roles.Admin)]
public class PostVaccinationController : ClinicalControllerBase
{
    private readonly IPostVaccinationService _postService;
    private readonly IScreeningService _screeningService;

    public PostVaccinationController(
        IPostVaccinationService postService,
        IScreeningService screeningService)
    {
        _postService = postService;
        _screeningService = screeningService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? maPhongTheoDoi, string? keyword, string? trangThai)
    {
        var queue = await _postService.GetMonitoringQueueAsync(maPhongTheoDoi, keyword, trangThai);
        ViewBag.MaPhongTheoDoi = maPhongTheoDoi;
        ViewBag.Keyword = keyword;
        ViewBag.TrangThai = trangThai;
        ViewBag.MonitoringRooms = await _screeningService.GetRoomsByTypeAsync(RoomTypes.Monitoring);

        return View(queue);
    }

    [HttpGet]
    public async Task<IActionResult> Monitor(string id)
    {
        var result = await _postService.GetMonitoringDetailAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Facilities = await _screeningService.GetFacilitiesAsync();
        return View(result.Response.Data!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvaluation(SaveMonitoringEvaluationDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Dữ liệu đánh giá theo dõi chưa hợp lệ.";
            return RedirectToAction(nameof(Monitor), new { id = dto.MaHoSoTheoDoi });
        }

        var result = await _postService.SaveEvaluationAsync(CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.IsSuccess
            ? $"Đã lưu đánh giá theo dõi. Trạng thái hiện tại: {result.Response.Data!.ThongTin.TrangThai}."
            : result.Response.Message;

        return RedirectToAction(nameof(Monitor), new { id = dto.MaHoSoTheoDoi });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEmergencyReport(CreateEmergencyTransferReportDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ triệu chứng, mức độ phản ứng và biện pháp xử trí.";
            return RedirectToAction(nameof(Monitor), new { id = dto.MaHoSoTheoDoi });
        }

        var result = await _postService.CreateEmergencyTransferReportAsync(CurrentMaNhanSu, dto);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Monitor), new { id = dto.MaHoSoTheoDoi });
        }

        TempData["SuccessMessage"] = "Đã lập biên bản xử trí phản ứng sau tiêm.";
        return RedirectToAction(nameof(PrintEmergencyReport), new { id = result.Response.Data });
    }

    [HttpGet]
    public async Task<IActionResult> PrintEmergencyReport(string id)
    {
        var result = await _postService.GetEmergencyReportPrintAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        ViewData["BackUrl"] = Url.Action(nameof(Monitor), new { id = result.Response.Data!.MaHoSoTheoDoi });
        return View(result.Response.Data!);
    }

    [HttpGet]
    public async Task<IActionResult> PrintCertificate(string id, string? maHoSoTheoDoi, bool preview = false)
    {
        var result = await _postService.GetOrIssueCertificatePrintAsync(
            CurrentMaNhanSu,
            new IssueCertificateRequestDto
            {
                MaThucHienTiem = id,
                IncrementPrintCount = !preview
            });

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return !string.IsNullOrWhiteSpace(maHoSoTheoDoi)
                ? RedirectToAction(nameof(Monitor), new { id = maHoSoTheoDoi })
                : RedirectToAction(nameof(Index));
        }

        ViewData["BackUrl"] = !string.IsNullOrWhiteSpace(maHoSoTheoDoi)
            ? Url.Action(nameof(Monitor), new { id = maHoSoTheoDoi })
            : Url.Action(nameof(Index));
        return View(result.Response.Data!);
    }
}
