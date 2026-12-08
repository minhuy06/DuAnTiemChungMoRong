using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public class GuardianService : IGuardianService
{
    private readonly AppDbContext _db;

    public GuardianService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<List<ParentLookupDto>>> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 3)
            return ServiceResult<List<ParentLookupDto>>.BadRequest("Nhập ít nhất 3 ký tự (SĐT, CCCD, mã KH hoặc họ tên).");

        var kw = keyword.Trim();
        var parents = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .Include(x => x.TbHoSoTre)
            .Where(x =>
                x.MaKhachHang.Contains(kw) ||
                x.Sdt.Contains(kw) ||
                x.SoCccd.Contains(kw) ||
                x.HoTen.Contains(kw))
            .OrderBy(x => x.HoTen)
            .Take(30)
            .ToListAsync();

        var result = parents.Select(p => new ParentLookupDto
        {
            MaKhachHang = p.MaKhachHang,
            HoTen = p.HoTen,
            Sdt = p.Sdt,
            SoCCCD = p.SoCccd,
            Children = p.TbHoSoTre
                .OrderBy(c => c.HoTen)
                .Select(c => new ChildLookupDto
                {
                    MaHoSoTre = c.MaHoSoTre,
                    HoTen = c.HoTen,
                    NgaySinh = c.NgaySinh,
                    GioiTinh = c.GioiTinh
                }).ToList()
        }).ToList();

        return ServiceResult<List<ParentLookupDto>>.Ok(result);
    }

    public async Task<ServiceResult<ReceptionGuardianDto>> GetByMaKhachHangAsync(string maKhachHang)
    {
        var kh = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .Include(x => x.MaTaiKhoanNavigation)
            .FirstOrDefaultAsync(x => x.MaKhachHang == maKhachHang);

        if (kh?.MaTaiKhoanNavigation == null || kh.MaTaiKhoanNavigation.MaVaiTro != Roles.PhuHuynh)
            return ServiceResult<ReceptionGuardianDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var tk = kh.MaTaiKhoanNavigation;
        return ServiceResult<ReceptionGuardianDto>.Ok(new ReceptionGuardianDto
        {
            MaTK = tk.MaTk,
            MaKhachHang = kh.MaKhachHang,
            TenDangNhap = tk.TenDangNhap,
            HoTen = kh.HoTen,
            NgaySinh = kh.NgaySinh ?? tk.NgaySinh,
            GioiTinh = tk.GioiTinh ?? "Khác",
            SoCCCD = kh.SoCccd,
            SDT = kh.Sdt,
            Email = kh.Email,
            DiaChi = kh.DiaChi,
            TrangThaiVNeID = kh.TrangThaiVneId,
            TrangThaiTaiKhoan = tk.TrangThai
        });
    }

    public async Task<ServiceResult<ReceptionGuardianDto>> UpdateAsync(ReceptionGuardianDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.HoTen) || string.IsNullOrWhiteSpace(dto.SoCCCD) || string.IsNullOrWhiteSpace(dto.SDT))
            return ServiceResult<ReceptionGuardianDto>.BadRequest("Họ tên, CCCD và SĐT không được để trống.");

        if (dto.NgaySinh.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (dto.NgaySinh.Value > today.AddYears(-18))
                return ServiceResult<ReceptionGuardianDto>.BadRequest("Phụ huynh phải từ đủ 18 tuổi trở lên.");
        }

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<ReceptionGuardianDto>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<ReceptionGuardianDto>.BadRequest("Định dạng email không hợp lệ.");

        var cccd = dto.SoCCCD.Trim();

        var kh = await _db.TbKhachHangPhuHuynh
            .Include(x => x.MaTaiKhoanNavigation)
            .FirstOrDefaultAsync(x => x.MaKhachHang == dto.MaKhachHang);

        var tk = kh?.MaTaiKhoanNavigation;
        if (kh == null || tk == null || tk.MaVaiTro != Roles.PhuHuynh)
            return ServiceResult<ReceptionGuardianDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.SoCccd == cccd))
            return ServiceResult<ReceptionGuardianDto>.Conflict("Số CCCD đã được dùng bởi phụ huynh khác.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Sdt == sdt))
            return ServiceResult<ReceptionGuardianDto>.Conflict("Số điện thoại đã được dùng bởi phụ huynh khác.");

        if (email != null &&
            await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Email == email))
            return ServiceResult<ReceptionGuardianDto>.Conflict("Email đã được dùng bởi phụ huynh khác.");

        var hoTen = dto.HoTen.Trim();
        var gioiTinh = dto.GioiTinh is "Nam" or "Nữ" or "Khác" ? dto.GioiTinh : "Khác";

        tk.HoTen = hoTen;
        tk.NgaySinh = dto.NgaySinh;
        tk.GioiTinh = gioiTinh;

        kh.HoTen = hoTen;
        kh.NgaySinh = dto.NgaySinh;
        kh.SoCccd = cccd;
        kh.Sdt = sdt;
        kh.Email = email;
        kh.DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim();
        kh.TrangThaiVneId = dto.TrangThaiVNeID == "Đã xác thực" ? "Đã xác thực" : "Chưa xác thực";

        await _db.SaveChangesAsync();

        var refreshed = await GetByMaKhachHangAsync(kh.MaKhachHang);
        if (!refreshed.IsSuccess || refreshed.Response.Data == null)
            return ServiceResult<ReceptionGuardianDto>.Ok(
                new ReceptionGuardianDto
                {
                    MaTK = tk.MaTk,
                    MaKhachHang = kh.MaKhachHang,
                    TenDangNhap = tk.TenDangNhap,
                    HoTen = kh.HoTen,
                    NgaySinh = kh.NgaySinh,
                    GioiTinh = tk.GioiTinh ?? "Khác",
                    SoCCCD = kh.SoCccd,
                    SDT = kh.Sdt,
                    Email = kh.Email,
                    DiaChi = kh.DiaChi,
                    TrangThaiVNeID = kh.TrangThaiVneId,
                    TrangThaiTaiKhoan = tk.TrangThai
                },
                "Cập nhật hồ sơ phụ huynh thành công.");

        return ServiceResult<ReceptionGuardianDto>.Ok(refreshed.Response.Data, "Cập nhật hồ sơ phụ huynh thành công.");
    }
}
