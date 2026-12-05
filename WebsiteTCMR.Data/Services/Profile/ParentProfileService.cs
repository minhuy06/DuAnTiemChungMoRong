using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Profile;

namespace WebsiteTCMR.Data.Services.Profile;

public class ParentProfileService : IParentProfileService
{
    private readonly AppDbContext _db;

    public ParentProfileService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<ParentProfileDto>> GetProfileAsync(string maTk)
    {
        var tk = await _db.TbTaiKhoan
            .AsNoTracking()
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.MaTk == maTk);

        var kh = tk?.TbKhachHangPhuHuynh.FirstOrDefault();
        if (tk == null || kh == null)
            return ServiceResult<ParentProfileDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        return ServiceResult<ParentProfileDto>.Ok(new ParentProfileDto
        {
            MaTK = tk.MaTk,
            MaKhachHang = kh.MaKhachHang,
            TenDangNhap = tk.TenDangNhap,
            HoTen = kh.HoTen,
            NgaySinh = kh.NgaySinh ?? tk.NgaySinh,
            GioiTinh = tk.GioiTinh,
            SoCCCD = kh.SoCccd,
            SDT = kh.Sdt,
            Email = kh.Email,
            DiaChi = kh.DiaChi,
            TrangThaiVNeID = kh.TrangThaiVneId
        });
    }

    public async Task<ServiceResult<ParentProfileDto>> UpdateProfileAsync(string maTk, UpdateParentProfileDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.HoTen) || string.IsNullOrWhiteSpace(dto.SoCCCD) || string.IsNullOrWhiteSpace(dto.SDT))
            return ServiceResult<ParentProfileDto>.BadRequest("Họ tên, Số CCCD và Số điện thoại không được để trống.");

        var ngaySinh = DateOnly.FromDateTime(dto.NgaySinh);
        if (ngaySinh > DateOnly.FromDateTime(DateTime.Today).AddYears(-18))
            return ServiceResult<ParentProfileDto>.BadRequest("Phụ huynh phải từ đủ 18 tuổi trở lên.");

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<ParentProfileDto>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<ParentProfileDto>.BadRequest("Định dạng email không hợp lệ.");

        var cccd = dto.SoCCCD.Trim();

        var tk = await _db.TbTaiKhoan
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.MaTk == maTk);

        var kh = tk?.TbKhachHangPhuHuynh.FirstOrDefault();
        if (tk == null || kh == null)
            return ServiceResult<ParentProfileDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.SoCccd == cccd))
            return ServiceResult<ParentProfileDto>.Conflict("Số CCCD này đã được sử dụng bởi tài khoản khác.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Sdt == sdt))
            return ServiceResult<ParentProfileDto>.Conflict("Số điện thoại này đã được sử dụng bởi tài khoản khác.");

        if (email != null && await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Email == email))
            return ServiceResult<ParentProfileDto>.Conflict("Email này đã được sử dụng bởi tài khoản khác.");

        var hoTen = dto.HoTen.Trim();
        var gioiTinh = (dto.GioiTinh == "Nam" || dto.GioiTinh == "Nữ" || dto.GioiTinh == "Khác") ? dto.GioiTinh : "Khác";

        tk.HoTen = hoTen;
        tk.NgaySinh = ngaySinh;
        tk.GioiTinh = gioiTinh;

        kh.HoTen = hoTen;
        kh.NgaySinh = ngaySinh;
        kh.SoCccd = cccd;
        kh.Sdt = sdt;
        kh.Email = email;
        kh.DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim();

        await _db.SaveChangesAsync();
        return await GetProfileAsync(maTk);
    }

    public async Task<ServiceResult<object>> ChangePasswordAsync(string maTk, ChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MatKhauHienTai) || string.IsNullOrWhiteSpace(dto.MatKhauMoi))
            return ServiceResult<object>.BadRequest("Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.");

        if (dto.MatKhauMoi.Length < 6)
            return ServiceResult<object>.BadRequest("Mật khẩu mới phải có ít nhất 6 ký tự.");

        if (dto.MatKhauMoi != dto.XacNhanMatKhauMoi)
            return ServiceResult<object>.BadRequest("Mật khẩu xác nhận không khớp.");

        var tk = await _db.TbTaiKhoan.FirstOrDefaultAsync(x => x.MaTk == maTk);
        if (tk == null)
            return ServiceResult<object>.NotFound("Không tìm thấy tài khoản.");

        if (!BCrypt.Net.BCrypt.Verify(dto.MatKhauHienTai, tk.MatKhau))
            return ServiceResult<object>.BadRequest("Mật khẩu hiện tại không chính xác.");

        tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhauMoi);
        await _db.SaveChangesAsync();

        return ServiceResult<object>.Ok(null!, "Đổi mật khẩu thành công.");
    }
}