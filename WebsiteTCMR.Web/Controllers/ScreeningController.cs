using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.BacSiSangLoc)]
public class ScreeningController : ClinicalControllerBase
{
    private readonly IScreeningService _screeningService;
    private readonly IScreeningSuggestionService _suggestionService;

    public ScreeningController(
        IScreeningService screeningService,
        IScreeningSuggestionService suggestionService)
    {
        _screeningService = screeningService;
        _suggestionService = suggestionService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? ngay, string? maPhong, string? keyword, string? trangThai)
    {
        var effectiveStatus = string.IsNullOrWhiteSpace(trangThai)
            ? VaccinationRecordStatuses.WaitingScreening
            : trangThai;

        var queue = await _screeningService.GetWaitingQueueAsync(
            CurrentMaNhanSu,
            ngay,
            maPhong,
            keyword,
            effectiveStatus);

        ViewBag.Ngay = ngay?.ToString("yyyy-MM-dd");
        ViewBag.MaPhong = maPhong;
        ViewBag.Keyword = keyword;
        ViewBag.TrangThai = effectiveStatus;
        ViewBag.ScreeningRooms = await _screeningService.GetRoomsByTypeAsync(RoomTypes.Screening);

        return View(queue);
    }

    [HttpGet]
    public async Task<IActionResult> ChildHistory(string? keyword, string? maHoSoTre)
    {
        ViewBag.Keyword = keyword;

        if (!string.IsNullOrWhiteSpace(maHoSoTre))
        {
            var detail = await _screeningService.GetChildHistoryAsync(maHoSoTre);
            if (detail.IsSuccess)
            {
                ViewBag.SelectedChild = detail.Response.Data;
            }
            else
            {
                TempData["ErrorMessage"] = detail.Response.Message;
            }
        }

        var list = await _screeningService.SearchChildrenAsync(keyword);
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Examine(string id)
    {
        var result = await _screeningService.GetScreeningDetailAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        var detail = result.Response.Data!;
        await PopulateExamineDropdownsAsync(detail.HoSo.MaCoSo);

        var model = BuildSaveModelFromDetail(detail);
        ViewBag.Detail = detail;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Examine(SaveScreeningRequestDto model)
    {
        // Loại bỏ các dòng chỉ định trống khi kết luận không phải đủ điều kiện
        if (model.KetLuan != ScreeningConclusions.Eligible)
        {
            model.ChiDinhVacXins = [];
        }
        else
        {
            model.ChiDinhVacXins = model.ChiDinhVacXins
                .Where(x => !string.IsNullOrWhiteSpace(x.MaVacXin))
                .ToList();
        }

        if (!ModelState.IsValid)
        {
            var reload = await _screeningService.GetScreeningDetailAsync(model.MaHoSoTiemChung);
            if (!reload.IsSuccess)
                return RedirectToAction(nameof(Index));

            await PopulateExamineDropdownsAsync(reload.Response.Data!.HoSo.MaCoSo);
            ViewBag.Detail = reload.Response.Data;
            return View(model);
        }

        var saveResult = await _screeningService.SaveScreeningAsync(CurrentMaNhanSu, model);
        if (!saveResult.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, saveResult.Response.Message);
            var reload = await _screeningService.GetScreeningDetailAsync(model.MaHoSoTiemChung);
            if (!reload.IsSuccess)
                return RedirectToAction(nameof(Index));

            await PopulateExamineDropdownsAsync(reload.Response.Data!.HoSo.MaCoSo);
            ViewBag.Detail = reload.Response.Data;
            return View(model);
        }

        TempData["SuccessMessage"] = "Đã lưu kết quả khám sàng lọc thành công.";
        return RedirectToAction(nameof(Examine), new { id = model.MaHoSoTiemChung });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TransferRoom(TransferToInjectionRoomDto dto)
    {
        var result = await _screeningService.TransferToInjectionRoomAsync(CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.IsSuccess
            ? $"Đã chuyển hồ sơ sang phòng tiêm. Trạng thái hiện tại: {result.Response.Data!.HoSo.TrangThai}."
            : result.Response.Message;

        return RedirectToAction(nameof(Examine), new { id = dto.MaHoSoTiemChung });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDeferralAppointment(CreateDeferralAppointmentDto dto)
    {
        var result = await _screeningService.CreateDeferralAppointmentAsync(CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.IsSuccess
            ? $"Đã lập phiếu hẹn tiêm lại vào ngày {dto.NgayHenTiemLai:dd/MM/yyyy}."
            : result.Response.Message;

        return RedirectToAction(nameof(Examine), new { id = dto.MaHoSoTiemChung });
    }

    [HttpPost]
    public async Task<IActionResult> SuggestRisk([FromBody] RiskCheckRequest request)
    {
        var historyResult = await _screeningService.GetChildHistoryAsync(request.MaHoSoTre);
        if (!historyResult.IsSuccess)
            return NotFound();

        var suggestion = await _suggestionService.SuggestAsync(
            historyResult.Response.Data!,
            request.NhietDo,
            request.Mach,
            request.HuyetAp,
            request.NhipTho,
            request.CanNang,
            request.TinhTrangHienTai,
            request.KhaiBaoSucKhoe);

        return Json(suggestion);
    }

    [HttpGet]
    public async Task<IActionResult> PrintSlip(string id)
    {
        var result = await _screeningService.GetPrintSlipAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Examine), new { id });
        }

        ViewData["BackUrl"] = Url.Action(nameof(Examine), new { id });
        return View(result.Response.Data!);
    }

    private async Task PopulateExamineDropdownsAsync(string maCoSo)
    {
        var injectionRoomsSameFacility = await _screeningService.GetRoomsByTypeAsync(RoomTypes.Injection, maCoSo);
        if (injectionRoomsSameFacility.Count == 0)
            injectionRoomsSameFacility = await _screeningService.GetRoomsByTypeAsync(RoomTypes.Injection);

        ViewBag.InjectionRooms = injectionRoomsSameFacility;
        ViewBag.Vaccines = await _screeningService.GetActiveVaccinesAsync();
        ViewBag.Facilities = await _screeningService.GetFacilitiesAsync();
        ViewBag.TimeSlots = await _screeningService.GetActiveTimeSlotsAsync();
    }

    private static SaveScreeningRequestDto BuildSaveModelFromDetail(ScreeningDetailDto detail)
    {
        var defaultDose = detail.LichSuTre.MuiDaTiem
            .Count(m => m.MaVacXin == detail.HoSo.MaVacXinDangKy) + 1;

        var model = new SaveScreeningRequestDto
        {
            MaHoSoTiemChung = detail.HoSo.MaHoSoTiemChung,
            NhietDo = detail.NhietDo ?? 36.6m,
            Mach = detail.Mach ?? 110,
            HuyetAp = detail.HuyetAp,
            NhipTho = detail.NhipTho ?? 28,
            CanNang = detail.CanNang ?? 10.0m,
            TinhTrangHienTai = detail.TinhTrangHienTai ?? "Tỉnh táo, tim phổi bình thường, không sốt",
            KetLuan = detail.KetLuan ?? ScreeningConclusions.Eligible,
            LyDoKetLuan = detail.LyDoKetLuan,
            MaPhongTiemTiepNhan = detail.MaPhongTiemTiepNhan,
            MaCoSoChuyenTuyen = detail.MaCoSoChuyenTuyen,
            NgayHenTiemLai = detail.NgayHenTiemLai ?? DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
            MaVacXinHenLai = detail.HoSo.MaVacXinDangKy
        };

        if (detail.ChiDinhs.Count > 0)
        {
            model.ChiDinhVacXins = detail.ChiDinhs.Select(c => new CreatePrescriptionItemDto
            {
                MaVacXin = c.MaVacXin,
                ThuTuMuiTiem = c.ThuTuMuiTiem,
                LieuLuongChiDinh = c.LieuLuongChiDinh,
                DonViChiDinh = c.DonViChiDinh,
                DuongTiemChiDinh = c.DuongTiemChiDinh,
                GhiChu = c.GhiChu
            }).ToList();
        }
        else
        {
            model.ChiDinhVacXins =
            [
                new CreatePrescriptionItemDto
                {
                    MaVacXin = detail.HoSo.MaVacXinDangKy,
                    ThuTuMuiTiem = defaultDose,
                    LieuLuongChiDinh = 0.5m,
                    DonViChiDinh = "ml",
                    DuongTiemChiDinh = "Tiêm bắp"
                }
            ];
        }

        return model;
    }

    public class RiskCheckRequest
    {
        public string MaHoSoTre { get; set; } = string.Empty;
        public decimal? NhietDo { get; set; }
        public int? Mach { get; set; }
        public string? HuyetAp { get; set; }
        public int? NhipTho { get; set; }
        public decimal? CanNang { get; set; }
        public string? TinhTrangHienTai { get; set; }
        public string? KhaiBaoSucKhoe { get; set; }
    }
}
