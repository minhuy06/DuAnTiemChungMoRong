using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Auth;

namespace WebsiteTCMR.Data.Services.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<AuthUserDto>> ValidateLoginAsync(LoginRequestDto dto, bool staffOnly = false)
    {
        if (string.IsNullOrWhiteSpace(dto.TenDangNhap) || string.IsNullOrWhiteSpace(dto.MatKhau))
            return ServiceResult<AuthUserDto>.BadRequest("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

        var username = dto.TenDangNhap.Trim();
        var tk = await _db.TbTaiKhoan
            .Include(x => x.MaVaiTroNavigation)
            .Include(x => x.TbNhanSuYte)
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.TenDangNhap == username);

        if (tk == null || !BCrypt.Net.BCrypt.Verify(dto.MatKhau, tk.MatKhau))
            return ServiceResult<AuthUserDto>.Unauthorized("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (staffOnly && tk.MaVaiTro == Roles.PhuHuynh)
            return ServiceResult<AuthUserDto>.Forbidden("Tài khoản Phụ huynh vui lòng đăng nhập tại cổng Khách hàng.");

        if (tk.TrangThai != AccountStatuses.Active)
            return ServiceResult<AuthUserDto>.Forbidden($"Tài khoản hiện đang ở trạng thái: {tk.TrangThai}.");

        if (tk.MaVaiTroNavigation.TrangThai != "Hoạt động")
            return ServiceResult<AuthUserDto>.Forbidden("Vai trò của tài khoản đã ngừng hoạt động.");

        return ServiceResult<AuthUserDto>.Ok(MapToAuthUserDto(tk), "Đăng nhập thành công.");
    }

    public async Task<ServiceResult<object>> RegisterParentAsync(RegisterParentRequestDto dto)
    {
        if (!await _db.TbVaiTro.AnyAsync(r => r.MaVaiTro == Roles.PhuHuynh && r.TrangThai == "Hoạt động"))
            return ServiceResult<object>.Forbidden("Vai trò Phụ huynh hiện không hoạt động, chưa thể đăng ký tài khoản.");

        if (string.IsNullOrWhiteSpace(dto.TenDangNhap) || string.IsNullOrWhiteSpace(dto.MatKhau) ||
            string.IsNullOrWhiteSpace(dto.HoTen) || string.IsNullOrWhiteSpace(dto.SoCCCD) || string.IsNullOrWhiteSpace(dto.SDT))
        {
            return ServiceResult<object>.BadRequest("Vui lòng điền đầy đủ các thông tin bắt buộc.");
        }

        if (dto.MatKhau.Length < 6)
            return ServiceResult<object>.BadRequest("Mật khẩu phải có ít nhất 6 ký tự.");

        var today = DateOnly.FromDateTime(DateTime.Today);
        var ngaySinh = DateOnly.FromDateTime(dto.NgaySinh);
        if (ngaySinh > today.AddYears(-18))
            return ServiceResult<object>.BadRequest("Người đăng ký tài khoản phụ huynh phải từ đủ 18 tuổi trở lên.");

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<object>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<object>.BadRequest("Định dạng email không hợp lệ.");

        var username = dto.TenDangNhap.Trim();
        var cccd = dto.SoCCCD.Trim();

        if (await _db.TbTaiKhoan.AnyAsync(x => x.TenDangNhap == username))
            return ServiceResult<object>.Conflict("Tên đăng nhập đã tồn tại.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.SoCccd == cccd))
            return ServiceResult<object>.Conflict("Số CCCD đã được đăng ký.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.Sdt == sdt))
            return ServiceResult<object>.Conflict("Số điện thoại đã được đăng ký.");

        if (email != null && await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.Email == email))
            return ServiceResult<object>.Conflict("Email đã được sử dụng cho tài khoản khác.");

        var stamp = DateTime.UtcNow.ToString("yyMMddHHmmssfff");
        var maTk = $"TK_{stamp}";
        var maKh = $"KH_{stamp}";
        var gioiTinh = (dto.GioiTinh == "Nam" || dto.GioiTinh == "Nữ" || dto.GioiTinh == "Khác") ? dto.GioiTinh : "Khác";

        using var tx = await _db.Database.BeginTransactionAsync();

        var taiKhoan = new TbTaiKhoan
        {
            MaTk = maTk,
            MaVaiTro = Roles.PhuHuynh,
            TenDangNhap = username,
            HoTen = dto.HoTen.Trim(),
            NgaySinh = ngaySinh,
            GioiTinh = gioiTinh,
            MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
            TrangThai = AccountStatuses.Active
        };

        var phuHuynh = new TbKhachHangPhuHuynh
        {
            MaKhachHang = maKh,
            MaTaiKhoan = maTk,
            HoTen = dto.HoTen.Trim(),
            SoCccd = cccd,
            NgaySinh = ngaySinh,
            Sdt = sdt,
            Email = email,
            DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim(),
            TrangThaiVneId = "Chưa xác thực"
        };

        _db.TbTaiKhoan.Add(taiKhoan);
        _db.TbKhachHangPhuHuynh.Add(phuHuynh);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<object>.Ok(new { MaTK = maTk, MaKhachHang = maKh }, "Đăng ký tài khoản thành công.");
    }

    public async Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(string maTk)
    {
        if (string.IsNullOrWhiteSpace(maTk))
            return ServiceResult<AuthUserDto>.Unauthorized("Phiên đăng nhập không hợp lệ.");

        var tk = await _db.TbTaiKhoan
            .AsNoTracking()
            .Include(x => x.MaVaiTroNavigation)
            .Include(x => x.TbNhanSuYte)
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.MaTk == maTk);

        if (tk == null)
            return ServiceResult<AuthUserDto>.NotFound("Không tìm thấy thông tin tài khoản.");

        if (tk.TrangThai != AccountStatuses.Active)
            return ServiceResult<AuthUserDto>.Forbidden($"Tài khoản hiện đang ở trạng thái: {tk.TrangThai}.");

        if (tk.MaVaiTroNavigation.TrangThai != "Hoạt động")
            return ServiceResult<AuthUserDto>.Forbidden("Vai trò của tài khoản đã ngừng hoạt động.");

        return ServiceResult<AuthUserDto>.Ok(MapToAuthUserDto(tk));
    }

    public List<Claim> BuildUserClaims(AuthUserDto user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.MaTK),
            new(CurrentUserClaims.MaTK, user.MaTK),
            new(ClaimTypes.Name, user.TenDangNhap),
            new(CurrentUserClaims.HoTen, user.HoTen),
            new(ClaimTypes.Role, user.MaVaiTro),
            new(CurrentUserClaims.TenVaiTro, user.TenVaiTro)
        };

        if (!string.IsNullOrEmpty(user.MaNhanSu))
            claims.Add(new Claim(CurrentUserClaims.MaNhanSu, user.MaNhanSu));

        if (!string.IsNullOrEmpty(user.MaKhachHang))
            claims.Add(new Claim(CurrentUserClaims.MaKhachHang, user.MaKhachHang));

        return claims;
    }

    private static AuthUserDto MapToAuthUserDto(TbTaiKhoan tk)
    {
        var khachHang = tk.TbKhachHangPhuHuynh.FirstOrDefault();
        return new AuthUserDto
        {
            MaTK = tk.MaTk,
            TenDangNhap = tk.TenDangNhap,
            HoTen = tk.HoTen,
            MaVaiTro = tk.MaVaiTro,
            TenVaiTro = tk.MaVaiTroNavigation.TenVaiTro,
            MaNhanSu = tk.TbNhanSuYte?.MaNhanSu,
            MaKhachHang = khachHang?.MaKhachHang
        };
    }
}
