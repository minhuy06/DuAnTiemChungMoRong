using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.DieuDuong + "," + Roles.BacSiSangLoc + "," + Roles.BacSiTiem)]
public class ClinicalReportController : ClinicalControllerBase
{
    private readonly IPostVaccinationService _postService;
    private readonly IScreeningService _screeningService;

    public ClinicalReportController(
        IPostVaccinationService postService,
        IScreeningService screeningService)
    {
        _postService = postService;
        _screeningService = screeningService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? tuNgay, DateOnly? denNgay, string? maCoSo)
    {
        var filter = new ClinicalReportFilterDto
        {
            TuNgay = tuNgay,
            DenNgay = denNgay,
            MaCoSo = maCoSo
        };

        var report = await _postService.GetClinicalReportAsync(filter);
        if (User.IsInRole(Roles.Admin))
            report.ChiTietPhanUng.Clear();
        ViewBag.Facilities = await _screeningService.GetFacilitiesAsync();
        return View(report);
    }
}
