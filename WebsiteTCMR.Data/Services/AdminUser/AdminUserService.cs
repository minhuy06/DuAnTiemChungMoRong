using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.AdminUser;

namespace WebsiteTCMR.Data.Services.AdminUser;

public class AdminUserService : IAdminUserService
{
    private readonly AppDbContext _db;

    public AdminUserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserListItemDto>> GetUsersAsync(string? keyword, string? maVaiTro, string? trangThai)
    {
        var query = _db.TbTaiKhoan
            .AsNoTracking()
            .Include(x => x.MaVaiTroNavigation)
            .Include(x => x.TbNhanSuYte)
                .ThenInclude(ns => ns!.MaPhongPhuTrachNavigation)
            .Include(x => x.TbKhachHangPhuHuynh)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaTk.Contains(kw) ||
                x.TenDangNhap.Contains(kw) ||
                x.HoTen.Contains(kw) ||
                (x.TbNhanSuYte != null && (x.TbNhanSuYte.MaNhanSu.Contains(kw) || x.TbNhanSuYte.Sdt.Contains(kw))) ||
                x.TbKhachHangPhuHuynh.Any(kh => kh.MaKhachHang.Contains(kw) || kh.Sdt.Contains(kw) || kh.SoCccd.Contains(kw)));
        }

        if (!string.IsNullOrWhiteSpace(maVaiTro))
            query = query.Where(x => x.MaVaiTro == maVaiTro);

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai);

        var items = await query
            .OrderBy(x => x.MaVaiTro == Roles.PhuHuynh ? 1 : 0)
            .ThenBy(x => x.MaTk)
            .ToListAsync();

        return items.Select(x =>
        {
            var ns = x.TbNhanSuYte;
            var kh = x.TbKhachHangPhuHuynh.FirstOrDefault();

            return new UserListItemDto
            {
                MaTK = x.MaTk,
                TenDangNhap = x.TenDangNhap,
                HoTen = x.HoTen,
                MaVaiTro = x.MaVaiTro,
                TenVaiTro = x.MaVaiTroNavigation.TenVaiTro,
                TrangThai = x.TrangThai,
                SdtLienHe = ns?.Sdt ?? kh?.Sdt,
                MaNhanSu = ns?.MaNhanSu,
                ChucDanhChuyenMon = ns?.ChucDanhChuyenMon,
                TenPhong = ns?.MaPhongPhuTrachNavigation?.TenPhong,
                HanGCNATT = ns?.HanGcnatt,
                MaKhachHang = kh?.MaKhachHang,
                SoCCCD = kh?.SoCccd,
                TrangThaiVNeID = kh?.TrangThaiVneId
            };
        }).ToList();
    }

    public async Task<List<RoleOptionDto>> GetRolesAsync(bool staffRolesOnly = false)
    {
        var query = _db.TbVaiTro.AsNoTracking().Where(r => r.TrangThai == "Hoạt động");
        if (staffRolesOnly)
            query = query.Where(r => r.MaVaiTro != Roles.PhuHuynh);

        return await query
            .OrderBy(r => r.MaVaiTro)
            .Select(r => new RoleOptionDto { MaVaiTro = r.MaVaiTro, TenVaiTro = r.TenVaiTro })
            .ToListAsync();
    }

    public async Task<List<RoomOptionDto>> GetActiveRoomsAsync()
    {
        return await _db.TbDanhMucPhongKham
            .AsNoTracking()
            .Include(p => p.MaCoSoNavigation)
            .Where(p => p.TrangThai == "Hoạt động")
            .OrderBy(p => p.MaCoSo)
            .ThenBy(p => p.MaPhong)
            .Select(p => new RoomOptionDto
            {
                MaPhong = p.MaPhong,
                DisplayName = $"{p.MaCoSoNavigation.TenCoSo} — {p.TenPhong} ({p.PhanLoaiPhong})"
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<string>> CreateStaffAsync(CreateStaffUserDto dto)
    {
        if (dto.MaVaiTro == Roles.PhuHuynh)
            return ServiceResult<string>.BadRequest("Tài khoản Phụ huynh chỉ được đăng ký qua cổng Khách hàng.");

        if (!await _db.TbVaiTro.AnyAsync(r => r.MaVaiTro == dto.MaVaiTro && r.TrangThai == "Hoạt động" && r.MaVaiTro != Roles.PhuHuynh))
            return ServiceResult<string>.BadRequest("Vai trò không tồn tại hoặc đã ngừng hoạt động.");

        if (dto.NgaySinh.HasValue && DateTime.Today.Year - dto.NgaySinh.Value.Year < 18)
            return ServiceResult<string>.BadRequest("Nhân sự phải từ đủ 18 tuổi trở lên.");

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<string>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<string>.BadRequest("Định dạng email không hợp lệ.");

        var username = dto.TenDangNhap.Trim();
        var soCchn = string.IsNullOrWhiteSpace(dto.SoCCHN) ? null : dto.SoCCHN.Trim();

        if (await _db.TbTaiKhoan.AnyAsync(x => x.TenDangNhap == username))
            return ServiceResult<string>.Conflict("Tên đăng nhập đã tồn tại.");

        if (await _db.TbNhanSuYte.AnyAsync(x => x.Sdt == sdt))
            return ServiceResult<string>.Conflict("Số điện thoại này đã được gắn cho nhân sự khác.");

        if (email != null && await _db.TbNhanSuYte.AnyAsync(x => x.Email == email))
            return ServiceResult<string>.Conflict("Email này đã được sử dụng bởi nhân sự khác.");

        if (soCchn != null && await _db.TbNhanSuYte.AnyAsync(x => x.SoCchn == soCchn))
            return ServiceResult<string>.Conflict("Số chứng chỉ hành nghề (CCHN) đã tồn tại.");

        var stamp = DateTime.UtcNow.ToString("yyMMddHHmmssfff");
        var maTk = $"TK_{stamp}";
        var maNs = $"NS_{stamp}";
        var gioiTinh = NormalizeGender(dto.GioiTinh);

        using var tx = await _db.Database.BeginTransactionAsync();

        var taiKhoan = new TbTaiKhoan
        {
            MaTk = maTk,
            MaVaiTro = dto.MaVaiTro,
            TenDangNhap = username,
            HoTen = dto.HoTen.Trim(),
            NgaySinh = dto.NgaySinh,
            GioiTinh = gioiTinh,
            MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau),
            TrangThai = AccountStatuses.Active
        };

        var nhanSu = new TbNhanSuYte
        {
            MaNhanSu = maNs,
            MaTaiKhoan = maTk,
            MaPhongPhuTrach = string.IsNullOrWhiteSpace(dto.MaPhongPhuTrach) ? null : dto.MaPhongPhuTrach,
            HocHamChucDanh = EmptyToNull(dto.HocHamChucDanh),
            ChucDanhChuyenMon = dto.ChucDanhChuyenMon.Trim(),
            ChuyenMon = EmptyToNull(dto.ChuyenMon),
            SoCchn = soCchn,
            SoGcnatt = EmptyToNull(dto.SoGCNATT),
            HanGcnatt = dto.HanGCNATT,
            ChuKySo = dto.ChuKySo,
            GhiChu = EmptyToNull(dto.GhiChu),
            Email = email,
            Sdt = sdt
        };

        _db.TbTaiKhoan.Add(taiKhoan);
        _db.TbNhanSuYte.Add(nhanSu);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<string>.Ok(maTk, $"Đã tạo đồng bộ tài khoản {username} và hồ sơ nhân sự {maNs} thành công.");
    }

    public async Task<ServiceResult<UpdateStaffUserDto>> GetStaffForEditAsync(string maTk)
    {
        var tk = await _db.TbTaiKhoan
            .AsNoTracking()
            .Include(x => x.TbNhanSuYte)
            .FirstOrDefaultAsync(x => x.MaTk == maTk && x.MaVaiTro != Roles.PhuHuynh);

        if (tk == null)
            return ServiceResult<UpdateStaffUserDto>.NotFound("Không tìm thấy tài khoản nhân sự nội bộ.");

        var ns = tk.TbNhanSuYte;
        return ServiceResult<UpdateStaffUserDto>.Ok(new UpdateStaffUserDto
        {
            MaTK = tk.MaTk,
            MaNhanSu = ns?.MaNhanSu,
            TenDangNhap = tk.TenDangNhap,
            HoTen = tk.HoTen,
            NgaySinh = tk.NgaySinh,
            GioiTinh = tk.GioiTinh ?? "Khác",
            MaVaiTro = tk.MaVaiTro,
            TrangThai = tk.TrangThai,
            SDT = ns?.Sdt ?? string.Empty,
            Email = ns?.Email,
            MaPhongPhuTrach = ns?.MaPhongPhuTrach,
            HocHamChucDanh = ns?.HocHamChucDanh,
            ChucDanhChuyenMon = ns?.ChucDanhChuyenMon ?? string.Empty,
            ChuyenMon = ns?.ChuyenMon,
            SoCCHN = ns?.SoCchn,
            SoGCNATT = ns?.SoGcnatt,
            HanGCNATT = ns?.HanGcnatt,
            ChuKySo = ns?.ChuKySo ?? false,
            GhiChu = ns?.GhiChu
        });
    }

    public async Task<ServiceResult<object>> UpdateStaffAsync(UpdateStaffUserDto dto, string currentAdminMaTk)
    {
        if (dto.MaVaiTro == Roles.PhuHuynh)
            return ServiceResult<object>.BadRequest("Không thể đổi vai trò nhân sự nội bộ sang Phụ huynh.");

        if (!await _db.TbVaiTro.AnyAsync(r => r.MaVaiTro == dto.MaVaiTro && r.TrangThai == "Hoạt động" && r.MaVaiTro != Roles.PhuHuynh))
            return ServiceResult<object>.BadRequest("Vai trò không tồn tại hoặc đã ngừng hoạt động.");

        if (dto.NgaySinh.HasValue && DateTime.Today.Year - dto.NgaySinh.Value.Year < 18)
            return ServiceResult<object>.BadRequest("Nhân sự phải từ đủ 18 tuổi trở lên.");

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<object>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = EmptyToNull(dto.Email);
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<object>.BadRequest("Định dạng email không hợp lệ.");

        var soCchn = EmptyToNull(dto.SoCCHN);

        var tk = await _db.TbTaiKhoan
            .Include(x => x.TbNhanSuYte)
            .FirstOrDefaultAsync(x => x.MaTk == dto.MaTK && x.MaVaiTro != Roles.PhuHuynh);

        if (tk == null)
            return ServiceResult<object>.NotFound("Không tìm thấy tài khoản nhân sự.");

        if (tk.MaTk == currentAdminMaTk)
        {
            if (dto.TrangThai != AccountStatuses.Active)
                return ServiceResult<object>.BadRequest("Bạn không thể tự khóa tài khoản Admin đang đăng nhập.");
            if (dto.MaVaiTro != Roles.Admin)
                return ServiceResult<object>.BadRequest("Bạn không thể tự hạ quyền tài khoản Admin đang đăng nhập.");
        }

        var currentMaNs = tk.TbNhanSuYte?.MaNhanSu;

        if (await _db.TbNhanSuYte.AnyAsync(x => x.MaNhanSu != currentMaNs && x.Sdt == sdt))
            return ServiceResult<object>.Conflict("Số điện thoại này đã được sử dụng bởi nhân sự khác.");

        if (email != null && await _db.TbNhanSuYte.AnyAsync(x => x.MaNhanSu != currentMaNs && x.Email == email))
            return ServiceResult<object>.Conflict("Email này đã được sử dụng bởi nhân sự khác.");

        if (soCchn != null && await _db.TbNhanSuYte.AnyAsync(x => x.MaNhanSu != currentMaNs && x.SoCchn == soCchn))
            return ServiceResult<object>.Conflict("Số chứng chỉ hành nghề (CCHN) này đã tồn tại.");

        tk.HoTen = dto.HoTen.Trim();
        tk.NgaySinh = dto.NgaySinh;
        tk.GioiTinh = NormalizeGender(dto.GioiTinh);
        tk.MaVaiTro = dto.MaVaiTro;
        tk.TrangThai = dto.TrangThai;

        if (tk.TbNhanSuYte == null)
        {
            _db.TbNhanSuYte.Add(new TbNhanSuYte
            {
                MaNhanSu = $"NS_{DateTime.UtcNow:yyMMddHHmmssfff}",
                MaTaiKhoan = tk.MaTk,
                MaPhongPhuTrach = EmptyToNull(dto.MaPhongPhuTrach),
                HocHamChucDanh = EmptyToNull(dto.HocHamChucDanh),
                ChucDanhChuyenMon = dto.ChucDanhChuyenMon.Trim(),
                ChuyenMon = EmptyToNull(dto.ChuyenMon),
                SoCchn = soCchn,
                SoGcnatt = EmptyToNull(dto.SoGCNATT),
                HanGcnatt = dto.HanGCNATT,
                ChuKySo = dto.ChuKySo,
                GhiChu = EmptyToNull(dto.GhiChu),
                Email = email,
                Sdt = sdt
            });
        }
        else
        {
            var ns = tk.TbNhanSuYte;
            ns.MaPhongPhuTrach = EmptyToNull(dto.MaPhongPhuTrach);
            ns.HocHamChucDanh = EmptyToNull(dto.HocHamChucDanh);
            ns.ChucDanhChuyenMon = dto.ChucDanhChuyenMon.Trim();
            ns.ChuyenMon = EmptyToNull(dto.ChuyenMon);
            ns.SoCchn = soCchn;
            ns.SoGcnatt = EmptyToNull(dto.SoGCNATT);
            ns.HanGcnatt = dto.HanGCNATT;
            ns.ChuKySo = dto.ChuKySo;
            ns.GhiChu = EmptyToNull(dto.GhiChu);
            ns.Email = email;
            ns.Sdt = sdt;
        }

        await _db.SaveChangesAsync();
        return ServiceResult<object>.Ok(null!, $"Cập nhật hồ sơ và phân quyền cho {tk.TenDangNhap} thành công.");
    }

    public async Task<ServiceResult<UpdateParentUserDto>> GetParentForEditAsync(string maTk)
    {
        var tk = await _db.TbTaiKhoan
            .AsNoTracking()
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.MaTk == maTk && x.MaVaiTro == Roles.PhuHuynh);

        var kh = tk?.TbKhachHangPhuHuynh.FirstOrDefault();
        if (tk == null || kh == null)
            return ServiceResult<UpdateParentUserDto>.NotFound("Không tìm thấy hồ sơ tài khoản Phụ huynh.");

        return ServiceResult<UpdateParentUserDto>.Ok(new UpdateParentUserDto
        {
            MaTK = tk.MaTk,
            MaKhachHang = kh.MaKhachHang,
            TenDangNhap = tk.TenDangNhap,
            HoTen = kh.HoTen,
            NgaySinh = kh.NgaySinh ?? tk.NgaySinh,
            GioiTinh = tk.GioiTinh ?? "Khác",
            TrangThai = tk.TrangThai,
            SoCCCD = kh.SoCccd,
            SDT = kh.Sdt,
            Email = kh.Email,
            DiaChi = kh.DiaChi,
            TrangThaiVNeID = kh.TrangThaiVneId
        });
    }

    public async Task<ServiceResult<object>> UpdateParentAsync(UpdateParentUserDto dto)
    {
        if (dto.NgaySinh.HasValue && DateTime.Today.Year - dto.NgaySinh.Value.Year < 18)
            return ServiceResult<object>.BadRequest("Phụ huynh phải từ đủ 18 tuổi trở lên.");

        var sdt = dto.SDT.Trim();
        if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            return ServiceResult<object>.BadRequest("Số điện thoại phải gồm đúng 10 chữ số.");

        var email = EmptyToNull(dto.Email);
        if (email != null && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            return ServiceResult<object>.BadRequest("Định dạng email không hợp lệ.");

        var cccd = dto.SoCCCD.Trim();

        var tk = await _db.TbTaiKhoan
            .Include(x => x.TbKhachHangPhuHuynh)
            .FirstOrDefaultAsync(x => x.MaTk == dto.MaTK && x.MaVaiTro == Roles.PhuHuynh);

        var kh = tk?.TbKhachHangPhuHuynh.FirstOrDefault();
        if (tk == null || kh == null)
            return ServiceResult<object>.NotFound("Không tìm thấy tài khoản Phụ huynh.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.SoCccd == cccd))
            return ServiceResult<object>.Conflict("Số CCCD này đã được đăng ký cho phụ huynh khác.");

        if (await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Sdt == sdt))
            return ServiceResult<object>.Conflict("Số điện thoại này đã được đăng ký cho phụ huynh khác.");

        if (email != null && await _db.TbKhachHangPhuHuynh.AnyAsync(x => x.MaKhachHang != kh.MaKhachHang && x.Email == email))
            return ServiceResult<object>.Conflict("Email này đã được đăng ký cho phụ huynh khác.");

        var hoTen = dto.HoTen.Trim();
        tk.HoTen = hoTen;
        tk.NgaySinh = dto.NgaySinh;
        tk.GioiTinh = NormalizeGender(dto.GioiTinh);
        tk.TrangThai = dto.TrangThai;

        kh.HoTen = hoTen;
        kh.NgaySinh = dto.NgaySinh;
        kh.SoCccd = cccd;
        kh.Sdt = sdt;
        kh.Email = email;
        kh.DiaChi = EmptyToNull(dto.DiaChi);
        kh.TrangThaiVneId = dto.TrangThaiVNeID == "Đã xác thực" ? "Đã xác thực" : "Chưa xác thực";

        await _db.SaveChangesAsync();
        return ServiceResult<object>.Ok(null!, $"Cập nhật hồ sơ phụ huynh {tk.TenDangNhap} thành công.");
    }

    public async Task<ServiceResult<object>> ToggleLockAsync(string targetMaTk, string currentAdminMaTk)
    {
        if (targetMaTk == currentAdminMaTk)
            return ServiceResult<object>.BadRequest("Bạn không thể tự khóa tài khoản Admin đang đăng nhập.");

        var tk = await _db.TbTaiKhoan.FirstOrDefaultAsync(x => x.MaTk == targetMaTk);
        if (tk == null)
            return ServiceResult<object>.NotFound("Không tìm thấy tài khoản.");

        tk.TrangThai = tk.TrangThai == AccountStatuses.Active
            ? AccountStatuses.Locked
            : AccountStatuses.Active;

        await _db.SaveChangesAsync();
        return ServiceResult<object>.Ok(null!, $"Đã chuyển trạng thái tài khoản {tk.TenDangNhap} sang: {tk.TrangThai}.");
    }

    public async Task<ServiceResult<object>> ResetPasswordAsync(string targetMaTk, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            return ServiceResult<object>.BadRequest("Mật khẩu cấp lại phải có ít nhất 6 ký tự.");

        var tk = await _db.TbTaiKhoan.FirstOrDefaultAsync(x => x.MaTk == targetMaTk);
        if (tk == null)
            return ServiceResult<object>.NotFound("Không tìm thấy tài khoản.");

        tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _db.SaveChangesAsync();

        return ServiceResult<object>.Ok(null!, $"Đã đặt lại mật khẩu mới cho tài khoản {tk.TenDangNhap}.");
    }

    private static string NormalizeGender(string? gender) =>
        (gender == "Nam" || gender == "Nữ" || gender == "Khác") ? gender : "Khác";

    private static string? EmptyToNull(string? input) =>
        string.IsNullOrWhiteSpace(input) ? null : input.Trim();
}
