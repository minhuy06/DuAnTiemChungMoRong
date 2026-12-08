using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Reception;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class BaoCaoController : Controller
{
    private readonly IReceptionReportService _reportService;

    public BaoCaoController(IReceptionReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Báo cáo Lễ tân";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> DoanhThu(DateTime? tuNgay, DateTime? denNgay)
    {
        var (from, to) = ResolveRange(tuNgay, denNgay, defaultDays: 30);
        var report = await _reportService.GetRevenueReportAsync(from, to);

        ViewData["Title"] = "Báo cáo đối chiếu doanh thu";
        BindReportRange(from, to, report.TuNgay, report.DenNgay);
        return View(report);
    }

    [HttpGet]
    public async Task<IActionResult> LichHen(DateTime? tuNgay, DateTime? denNgay)
    {
        var (from, to) = ResolveRange(tuNgay, denNgay, defaultDays: 7);
        var report = await _reportService.GetAppointmentStatsAsync(from, to);

        ViewData["Title"] = "Thống kê lịch hẹn theo ca";
        BindReportRange(from, to, report.TuNgay, report.DenNgay);
        return View(report);
    }

    private void BindReportRange(DateOnly requestedFrom, DateOnly requestedTo, DateOnly actualFrom, DateOnly actualTo)
    {
        ViewBag.TuNgay = actualFrom.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = actualTo.ToString("yyyy-MM-dd");
        if (requestedFrom != actualFrom || requestedTo != actualTo)
        {
            ViewBag.RangeWarning =
                $"Khoảng ngày tối đa 366 ngày. Hệ thống đã điều chỉnh thành {actualFrom:dd/MM/yyyy} – {actualTo:dd/MM/yyyy} để lấy dữ liệu gần nhất.";
        }
    }

    private static (DateOnly From, DateOnly To) ResolveRange(DateTime? tuNgay, DateTime? denNgay, int defaultDays)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var to = denNgay.HasValue ? DateOnly.FromDateTime(denNgay.Value) : today;
        var from = tuNgay.HasValue
            ? DateOnly.FromDateTime(tuNgay.Value)
            : to.AddDays(-(defaultDays - 1));
        return (from, to);
    }
}
