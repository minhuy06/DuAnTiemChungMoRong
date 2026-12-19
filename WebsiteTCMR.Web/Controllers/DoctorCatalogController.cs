using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.BacSiTiem)]
[Route("DoctorCatalog")]
public class DoctorCatalogController : Controller
{
    private readonly AppDbContext _db;
    public DoctorCatalogController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var maNhanSu = User.FindFirst(CurrentUserClaims.MaNhanSu)?.Value;
        if (string.IsNullOrWhiteSpace(maNhanSu)) return Forbid();

        var staff = await _db.TbNhanSuYte.AsNoTracking()
            .Include(x => x.MaPhongPhuTrachNavigation)
                .ThenInclude(x => x!.MaCoSoNavigation)
            .FirstOrDefaultAsync(x => x.MaNhanSu == maNhanSu);
        if (staff?.MaPhongPhuTrachNavigation?.MaCoSoNavigation is null)
        {
            ViewBag.Warning = "Tài khoản bác sĩ chưa được gán phòng khám/cơ sở phụ trách. Vui lòng liên hệ Admin để cấu hình.";
            return View(new List<TbCoSoLoVacXin>());
        }

        var facility = staff.MaPhongPhuTrachNavigation.MaCoSoNavigation;
        ViewBag.FacilityName = facility.TenCoSo;
        ViewBag.FacilityAddress = facility.DiaChi;
        var today = DateOnly.FromDateTime(DateTime.Today);
        var items = await _db.TbCoSoLoVacXin.AsNoTracking()
            .Where(x => x.MaCoSo == facility.MaCoSo
                && x.SoLuongTon > 0
                && x.TrangThai == "Đang sử dụng"
                && x.SoLoVacXinNavigation.TrangThai == "Đang lưu hành"
                && x.SoLoVacXinNavigation.Hsd >= today)
            .Include(x => x.SoLoVacXinNavigation)
                .ThenInclude(x => x.MaVacXinNavigation)
            .OrderBy(x => x.SoLoVacXinNavigation.Hsd)
            .ToListAsync();
        ViewBag.VaccineCount = items.Select(x => x.SoLoVacXinNavigation.MaVacXin).Distinct().Count();
        ViewBag.TotalDoses = items.Sum(x => x.SoLuongTon);
        return View(items);
    }

    [HttpGet("Vaccines")]
    public async Task<IActionResult> Vaccines(string? keyword, string? group)
    {
        var query = _db.TbDanhMucVacXin.AsNoTracking().Where(x => x.TrangThai == "Hoạt động");
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.TenVacXin.Contains(keyword) || x.NhaSanXuat.Contains(keyword));
        if (!string.IsNullOrWhiteSpace(group)) query = query.Where(x => x.NhomChuongTrinh == group);
        ViewBag.Keyword = keyword;
        ViewBag.Group = group;
        return View(await query.OrderBy(x => x.TenVacXin).ToListAsync());
    }
}
