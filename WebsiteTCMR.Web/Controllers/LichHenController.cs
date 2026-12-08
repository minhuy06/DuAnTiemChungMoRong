using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Reception;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class LichHenController : Controller
{
    private readonly IReceptionAppointmentService _service;

    public LichHenController(IReceptionAppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? ngayHen, string? trangThai, string? keyword)
    {
        // Để trống ngày = lấy tất cả (tránh mặc định hôm nay không có dữ liệu mẫu)
        DateOnly? date = null;
        if (!string.IsNullOrWhiteSpace(ngayHen) && DateOnly.TryParse(ngayHen, out var parsed))
            date = parsed;

        var list = await _service.GetAppointmentsAsync(date, trangThai, keyword);

        ViewData["Title"] = "Lịch hẹn";
        ViewBag.NgayHen = date?.ToString("yyyy-MM-dd") ?? string.Empty;
        ViewBag.TrangThai = trangThai;
        ViewBag.Keyword = keyword;
        return View(list);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Tạo lịch hẹn tại quầy";
        ViewBag.NgayHen = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
        return View(new CreateCounterAppointmentDto { NgayHen = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCounterAppointmentDto dto)
    {
        var result = await _service.CreateAtCounterAsync(dto);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            ViewData["Title"] = "Tạo lịch hẹn tại quầy";
            ViewBag.NgayHen = DateOnly.FromDateTime(dto.NgayHen).ToString("yyyy-MM-dd");
            ViewBag.SelectedChild = dto.MaHoSoTre;
            ViewBag.SelectedVaccine = dto.MaVacXin;
            ViewBag.SelectedSlot = dto.MaKhungGio;
            ViewBag.SelectedFacility = dto.MaCoSo;
            return View(dto);
        }

        TempData["SuccessMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index), new { ngayHen = dto.NgayHen.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(string id, string? ngayHen)
    {
        var result = await _service.ConfirmAsync(id);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index), new { ngayHen });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(string id, string lyDoHuy, string? ngayHen)
    {
        var result = await _service.CancelAsync(id, new CancelCounterAppointmentDto { LyDoHuy = lyDoHuy });
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index), new { ngayHen });
    }

    [HttpGet]
    public async Task<IActionResult> SearchParents(string keyword)
    {
        var result = await _service.SearchParentsAsync(keyword ?? string.Empty);
        return Json(new { success = result.IsSuccess, message = result.Response.Message, data = result.Response.Data });
    }

    [HttpGet]
    public async Task<IActionResult> Vaccines()
    {
        var result = await _service.GetVaccinesAsync();
        return Json(new { success = result.IsSuccess, data = result.Response.Data });
    }

    [HttpGet]
    public async Task<IActionResult> Slots(DateTime ngayHen)
    {
        var result = await _service.GetSlotsAsync(ngayHen, relaxLockDays: true);
        return Json(new { success = result.IsSuccess, message = result.Response.Message, data = result.Response.Data });
    }

    [HttpGet]
    public async Task<IActionResult> Facilities(DateTime ngayHen, string maKhungGio)
    {
        var result = await _service.GetFacilitiesAsync(ngayHen, maKhungGio);
        return Json(new { success = result.IsSuccess, message = result.Response.Message, data = result.Response.Data });
    }
}
