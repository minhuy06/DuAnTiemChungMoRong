using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private readonly AppDbContext _db;
    public CatalogController(AppDbContext db) => _db = db;

    // GET: api/catalog/vaccines?keyword=&age=&group=&minPrice=&maxPrice=
    [HttpGet("vaccines")]
    public async Task<IActionResult> GetVaccines(
        [FromQuery] string? keyword,
        [FromQuery] string? age,
        [FromQuery] string? group,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var query = _db.TbDanhMucVacXin.AsNoTracking()
            .Where(x => x.TrangThai == "Hoạt động");
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.TenVacXin.Contains(keyword) || x.NhaSanXuat.Contains(keyword));
        if (!string.IsNullOrWhiteSpace(age))
            query = query.Where(x => x.DoTuoiChiDinh.Contains(age));
        if (!string.IsNullOrWhiteSpace(group))
            query = query.Where(x => x.NhomChuongTrinh == group);
        if (minPrice.HasValue) query = query.Where(x => x.DonGia >= minPrice.Value);
        if (maxPrice.HasValue) query = query.Where(x => x.DonGia <= maxPrice.Value);

        var data = await query.OrderBy(x => x.TenVacXin)
            .Select(x => new
            {
                x.MaVacXin, x.TenVacXin, x.MoTa, x.NhomChuongTrinh,
                x.NhaSanXuat, x.DoTuoiChiDinh, x.SoMuiCoBan,
                x.KhoangCachToiThieuNgay, x.ViTriTiem, x.DonGia, x.TrangThai
            }).ToListAsync();
        return Ok(new { success = true, total = data.Count, data });
    }

    [HttpGet("vaccines/{id}")]
    public async Task<IActionResult> GetVaccine(string id)
    {
        var item = await _db.TbDanhMucVacXin.AsNoTracking()
            .Where(x => x.MaVacXin == id && x.TrangThai == "Hoạt động")
            .Select(x => new {
                x.MaVacXin, x.TenVacXin, x.MoTa, x.NhomChuongTrinh,
                x.NhaSanXuat, x.DoTuoiChiDinh, x.SoMuiCoBan,
                x.KhoangCachToiThieuNgay, x.ViTriTiem, x.DonGia, x.TrangThai
            }).FirstOrDefaultAsync();
        return item is null ? NotFound(new { message = "Không tìm thấy vắc-xin." }) : Ok(item);
    }

    [HttpGet("facilities")]
    public async Task<IActionResult> GetFacilities()
    {
        var data = await _db.TbCoSoYte.AsNoTracking()
            .OrderBy(x => x.TenCoSo)
            .Select(x => new { x.MaCoSo, x.TenCoSo, x.LoaiCoSo, x.DiaChi, x.Sdt, x.GioLamViec })
            .ToListAsync();
        return Ok(new { success = true, total = data.Count, data });
    }

    [HttpGet("facilities/{id}/inventory")]
    public async Task<IActionResult> GetFacilityInventory(string id)
    {
        var exists = await _db.TbCoSoYte.AnyAsync(x => x.MaCoSo == id);
        if (!exists) return NotFound(new { message = "Không tìm thấy cơ sở y tế." });

        var data = await _db.TbCoSoLoVacXin.AsNoTracking()
            .Where(x => x.MaCoSo == id)
            .Select(x => new {
                x.MaLoCoSo, x.MaCoSo, x.SoLoVacXin, x.SoLuongNhap, x.SoLuongTon,
                x.TrangThai, x.LyDoNiemPhong,
                TenVacXin = x.SoLoVacXinNavigation.MaVacXinNavigation.TenVacXin,
                HanSuDung = x.SoLoVacXinNavigation.Hsd
            }).OrderBy(x => x.HanSuDung).ToListAsync();
        return Ok(new { success = true, total = data.Count, data });
    }


    [HttpGet("facilities/{id}/rooms")]
    public async Task<IActionResult> GetFacilityRooms(string id)
    {
        var exists = await _db.TbCoSoYte.AnyAsync(x => x.MaCoSo == id);
        if (!exists) return NotFound(new { message = "Không tìm thấy cơ sở y tế." });
        var data = await _db.TbDanhMucPhongKham.AsNoTracking()
            .Where(x => x.MaCoSo == id && x.TrangThai == "Hoạt động")
            .OrderBy(x => x.TenPhong)
            .Select(x => new { x.MaPhong, x.TenPhong, x.PhanLoaiPhong, x.SucChuaMoiCa, x.ViTriTang })
            .ToListAsync();
        return Ok(new { success = true, total = data.Count, data });
    }

    [HttpGet("time-slots")]
    public async Task<IActionResult> GetTimeSlots()
    {
        var data = await _db.TbDanhMucKhungGio.AsNoTracking()
            .Where(x => x.TrangThai == "Hoạt động")
            .OrderBy(x => x.GioBatDau)
            .Select(x => new { x.MaKhungGio, x.CaLam, x.GioBatDau, x.GioKetThuc, x.SoCaToiDa, x.NgayApDung, x.KhoaDatLich })
            .ToListAsync();
        return Ok(new { success = true, total = data.Count, data });
    }

    [HttpGet("guides")]
    public IActionResult GetGuides()
    {
        // Database hiện chưa có bảng bài viết cẩm nang. Nội dung mẫu tạm thời,
        // cần thay bằng dữ liệu quản trị khi nhóm thống nhất bổ sung bảng.
        var data = new[]
        {
            new { id = 1, title = "Chuẩn bị trước khi đưa trẻ đi tiêm", category = "Trước tiêm",
                summary = "Cho trẻ ăn uống, nghỉ ngơi phù hợp và mang theo sổ tiêm chủng." },
            new { id = 2, title = "Theo dõi trẻ sau tiêm chủng", category = "Sau tiêm",
                summary = "Theo dõi trẻ tại cơ sở y tế và tiếp tục quan sát theo hướng dẫn của nhân viên y tế." },
            new { id = 3, title = "Khi nào cần liên hệ cơ sở y tế?", category = "Lưu ý",
                summary = "Liên hệ nhân viên y tế khi trẻ có biểu hiện bất thường hoặc khiến gia đình lo lắng." }
        };
        return Ok(new { success = true, total = data.Length, data });
    }
}
