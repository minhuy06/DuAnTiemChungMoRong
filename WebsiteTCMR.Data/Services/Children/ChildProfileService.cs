using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Data.Services.Children;

public class ChildProfileService : IChildProfileService
{
    private static readonly HashSet<string> AllowedGenders = new(StringComparer.Ordinal)
    {
        "Nam", "Nữ", "Khác"
    };

    private readonly AppDbContext _db;

    public ChildProfileService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<List<ChildProfileDto>>> GetMyChildrenAsync(string maTk)
    {
        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<List<ChildProfileDto>>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var entities = await _db.TbHoSoTre
            .AsNoTracking()
            .Where(x => x.MaKhachHang == maKh)
            .OrderByDescending(x => x.NgayTao)
            .ToListAsync();

        var list = entities.Select(MapToDto).ToList();
        return ServiceResult<List<ChildProfileDto>>.Ok(list);
    }

    public async Task<ServiceResult<ChildProfileDto>> GetByIdAsync(string maTk, string maHoSoTre)
    {
        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<ChildProfileDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var entity = await _db.TbHoSoTre
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaHoSoTre == maHoSoTre && x.MaKhachHang == maKh);

        if (entity == null)
            return ServiceResult<ChildProfileDto>.NotFound("Không tìm thấy hồ sơ trẻ hoặc bạn không có quyền xem.");

        return ServiceResult<ChildProfileDto>.Ok(MapToDto(entity));
    }

    public async Task<ServiceResult<ChildProfileDto>> CreateAsync(string maTk, CreateChildProfileDto dto)
    {
        var validationError = ValidateInput(dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.QuanHeVoiTre, dto.MaDinhDanh, dto.TienSuDiUng);
        if (validationError != null)
            return ServiceResult<ChildProfileDto>.BadRequest(validationError);

        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<ChildProfileDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var maDinhDanh = NormalizeOptional(dto.MaDinhDanh);
        if (maDinhDanh != null && await _db.TbHoSoTre.AnyAsync(x => x.MaDinhDanh == maDinhDanh))
            return ServiceResult<ChildProfileDto>.Conflict("Mã định danh này đã được dùng cho hồ sơ trẻ khác.");

        var entity = new TbHoSoTre
        {
            MaHoSoTre = $"TRE_{DateTime.UtcNow:yyMMddHHmmssfff}",
            MaKhachHang = maKh,
            HoTen = dto.HoTen.Trim(),
            NgaySinh = DateOnly.FromDateTime(dto.NgaySinh),
            GioiTinh = NormalizeGender(dto.GioiTinh),
            QuanHeVoiTre = dto.QuanHeVoiTre.Trim(),
            MaDinhDanh = maDinhDanh,
            TienSuDiUng = NormalizeOptional(dto.TienSuDiUng),
            TrangThai = ChildProfileStatuses.PendingVerification,
            NgayTao = DateTime.Now
        };

        _db.TbHoSoTre.Add(entity);
        await _db.SaveChangesAsync();

        return ServiceResult<ChildProfileDto>.Ok(MapToDto(entity), "Thêm hồ sơ trẻ thành công.");
    }

    public async Task<ServiceResult<ChildProfileDto>> UpdateAsync(string maTk, string maHoSoTre, UpdateChildProfileDto dto)
    {
        var validationError = ValidateInput(dto.HoTen, dto.NgaySinh, dto.GioiTinh, dto.QuanHeVoiTre, dto.MaDinhDanh, dto.TienSuDiUng);
        if (validationError != null)
            return ServiceResult<ChildProfileDto>.BadRequest(validationError);

        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<ChildProfileDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var entity = await _db.TbHoSoTre
            .FirstOrDefaultAsync(x => x.MaHoSoTre == maHoSoTre && x.MaKhachHang == maKh);

        if (entity == null)
            return ServiceResult<ChildProfileDto>.NotFound("Không tìm thấy hồ sơ trẻ hoặc bạn không có quyền sửa.");

        var maDinhDanh = NormalizeOptional(dto.MaDinhDanh);
        if (maDinhDanh != null &&
            await _db.TbHoSoTre.AnyAsync(x => x.MaHoSoTre != maHoSoTre && x.MaDinhDanh == maDinhDanh))
        {
            return ServiceResult<ChildProfileDto>.Conflict("Mã định danh này đã được dùng cho hồ sơ trẻ khác.");
        }

        var hoTen = dto.HoTen.Trim();
        var ngaySinh = DateOnly.FromDateTime(dto.NgaySinh);
        var gioiTinh = NormalizeGender(dto.GioiTinh);
        var quanHe = dto.QuanHeVoiTre.Trim();
        var identityChanged = entity.HoTen != hoTen ||
                              entity.NgaySinh != ngaySinh ||
                              entity.GioiTinh != gioiTinh ||
                              entity.QuanHeVoiTre != quanHe ||
                              entity.MaDinhDanh != maDinhDanh;

        entity.HoTen = hoTen;
        entity.NgaySinh = ngaySinh;
        entity.GioiTinh = gioiTinh;
        entity.QuanHeVoiTre = quanHe;
        entity.MaDinhDanh = maDinhDanh;
        entity.TienSuDiUng = NormalizeOptional(dto.TienSuDiUng);

        if (identityChanged && entity.TrangThai == ChildProfileStatuses.Verified)
        {
            entity.TrangThai = ChildProfileStatuses.PendingVerification;
            entity.MaNhanSuXacMinh = null;
            entity.ThoiDiemXacMinh = null;
        }

        await _db.SaveChangesAsync();
        return ServiceResult<ChildProfileDto>.Ok(MapToDto(entity), "Cập nhật hồ sơ trẻ thành công.");
    }

    private async Task<string?> ResolveMaKhachHangAsync(string maTk)
    {
        if (string.IsNullOrWhiteSpace(maTk))
            return null;

        return await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .Where(x => x.MaTaiKhoan == maTk)
            .Select(x => x.MaKhachHang)
            .FirstOrDefaultAsync();
    }

    private static string? ValidateInput(
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        string quanHeVoiTre,
        string? maDinhDanh,
        string? tienSuDiUng)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            return "Họ tên trẻ không được để trống.";

        if (hoTen.Trim().Length > 150)
            return "Họ tên trẻ tối đa 150 ký tự.";

        if (string.IsNullOrWhiteSpace(quanHeVoiTre))
            return "Vui lòng chọn quan hệ với trẻ.";

        if (quanHeVoiTre.Trim().Length > 50)
            return "Quan hệ với trẻ tối đa 50 ký tự.";

        var birth = DateOnly.FromDateTime(ngaySinh);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (birth > today)
            return "Ngày sinh không được lớn hơn ngày hiện tại.";

        if (birth < today.AddYears(-18))
            return "Hồ sơ này dành cho trẻ dưới 18 tuổi.";

        if (!AllowedGenders.Contains(NormalizeGender(gioiTinh)))
            return "Giới tính không hợp lệ.";

        var id = NormalizeOptional(maDinhDanh);
        if (id != null)
        {
            // Mã định danh cá nhân (12 số) — tùy chọn; nếu nhập phải đúng định dạng & unique (xử lý ở Create/Update)
            if (!Regex.IsMatch(id, @"^\d{12}$"))
                return "Mã định danh phải gồm đúng 12 chữ số (để trống nếu chưa có).";
        }

        var allergy = NormalizeOptional(tienSuDiUng);
        if (allergy != null && allergy.Length > 500)
            return "Tiền sử dị ứng tối đa 500 ký tự.";

        return null;
    }

    private static string NormalizeGender(string? gioiTinh)
    {
        var value = (gioiTinh ?? string.Empty).Trim();
        return AllowedGenders.Contains(value) ? value : "Khác";
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ChildProfileDto MapToDto(TbHoSoTre x) => new()
    {
        MaHoSoTre = x.MaHoSoTre,
        MaKhachHang = x.MaKhachHang,
        QuanHeVoiTre = x.QuanHeVoiTre,
        MaDinhDanh = x.MaDinhDanh,
        HoTen = x.HoTen,
        NgaySinh = x.NgaySinh,
        GioiTinh = x.GioiTinh,
        TienSuDiUng = x.TienSuDiUng,
        TrangThai = x.TrangThai,
        NgayTao = x.NgayTao
    };
}
