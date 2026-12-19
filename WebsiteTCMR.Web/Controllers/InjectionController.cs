using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.BacSiTiem + "," + Roles.Admin)]
public class InjectionController : ClinicalControllerBase
{
    private readonly IInjectionService _injectionService;
    private readonly IScreeningService _screeningService;

    public InjectionController(
        IInjectionService injectionService,
        IScreeningService screeningService)
    {
        _injectionService = injectionService;
        _screeningService = screeningService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? maPhongTiem, string? keyword, string? trangThai)
    {
        var effectiveStatus = string.IsNullOrWhiteSpace(trangThai)
            ? VaccinationRecordStatuses.WaitingInjection
            : trangThai;

        var queue = await _injectionService.GetWaitingQueueAsync(maPhongTiem, keyword, effectiveStatus);
        ViewBag.MaPhongTiem = maPhongTiem;
        ViewBag.Keyword = keyword;
        ViewBag.TrangThai = effectiveStatus;
        ViewBag.InjectionRooms = await _screeningService.GetRoomsByTypeAsync(RoomTypes.Injection);

        return View(queue);
    }

    [HttpGet]
    public async Task<IActionResult> Execute(string id)
    {
        var result = await _injectionService.GetExecutionDetailAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Response.Data!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmInjection(string maHoSoTiemChung, ConfirmInjectionRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Vui lòng chọn đầy đủ lô vắc-xin và vị trí tiêm.";
            return RedirectToAction(nameof(Execute), new { id = maHoSoTiemChung });
        }

        var result = await _injectionService.ConfirmInjectionAsync(CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.IsSuccess
            ? $"Đã xác nhận tiêm và trừ tồn kho lô thành công. Trạng thái hồ sơ: {result.Response.Data!.TrangThaiHoSo}."
            : result.Response.Message;

        return RedirectToAction(nameof(Execute), new { id = maHoSoTiemChung });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustInjection(string maHoSoTiemChung, AdjustInjectionRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ lô vắc-xin, vị trí tiêm và lý do điều chỉnh.";
            return RedirectToAction(nameof(Execute), new { id = maHoSoTiemChung });
        }

        var result = await _injectionService.AdjustInjectionAsync(CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.IsSuccess
            ? "Đã điều chỉnh thông tin mũi tiêm và lưu phiên bản mới."
            : result.Response.Message;

        return RedirectToAction(nameof(Execute), new { id = maHoSoTiemChung });
    }

    [HttpGet]
    public async Task<IActionResult> Inventory(string? maCoSo, string? keyword, string? trangThai)
    {
        var items = await _injectionService.GetFacilityInventoryAsync(maCoSo, keyword, trangThai);
        ViewBag.MaCoSo = maCoSo;
        ViewBag.Keyword = keyword;
        ViewBag.TrangThai = trangThai;
        ViewBag.Facilities = await _screeningService.GetFacilitiesAsync();

        return View(items);
    }
}
