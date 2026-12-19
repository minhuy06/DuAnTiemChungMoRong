using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Data.Services.Children;

public sealed class ChildVerificationService : IChildVerificationService
{
    private readonly AppDbContext _db;

    public ChildVerificationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<List<ChildVerificationQueueItemDto>>> GetPendingAsync()
    {
        var children = await _db.TbHoSoTre
            .AsNoTracking()
            .Include(x => x.MaKhachHangNavigation)
            .Where(x => x.TrangThai == ChildProfileStatuses.PendingVerification)
            .OrderBy(x => x.NgayTao)
            .ToListAsync();

        return ServiceResult<List<ChildVerificationQueueItemDto>>.Ok(children.Select(Map).ToList());
    }

    public async Task<ServiceResult<ChildVerificationQueueItemDto>> VerifyAsync(
        string maNhanSu,
        string maHoSoTre)
    {
        if (string.IsNullOrWhiteSpace(maNhanSu))
            return ServiceResult<ChildVerificationQueueItemDto>.Unauthorized("Không xác định được nhân viên đang xác minh.");

        var staffExists = await _db.TbNhanSuYte.AnyAsync(x => x.MaNhanSu == maNhanSu);
        if (!staffExists)
            return ServiceResult<ChildVerificationQueueItemDto>.BadRequest("Tài khoản Lễ tân chưa được gắn mã nhân sự.");

        var child = await _db.TbHoSoTre
            .Include(x => x.MaKhachHangNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTre == maHoSoTre);

        if (child == null)
            return ServiceResult<ChildVerificationQueueItemDto>.NotFound("Không tìm thấy hồ sơ trẻ.");

        if (child.TrangThai == ChildProfileStatuses.Verified)
            return ServiceResult<ChildVerificationQueueItemDto>.Conflict("Hồ sơ trẻ đã được xác minh trước đó.");

        if (child.TrangThai != ChildProfileStatuses.PendingVerification)
            return ServiceResult<ChildVerificationQueueItemDto>.BadRequest("Trạng thái hồ sơ không hợp lệ để xác minh.");

        child.TrangThai = ChildProfileStatuses.Verified;
        child.MaNhanSuXacMinh = maNhanSu;
        child.ThoiDiemXacMinh = DateTime.Now;
        await _db.SaveChangesAsync();

        return ServiceResult<ChildVerificationQueueItemDto>.Ok(Map(child), "Đã xác minh hồ sơ trẻ.");
    }

    private static ChildVerificationQueueItemDto Map(TbHoSoTre child) => new()
    {
        MaHoSoTre = child.MaHoSoTre,
        HoTenTre = child.HoTen,
        NgaySinh = child.NgaySinh,
        GioiTinh = child.GioiTinh,
        QuanHeVoiTre = child.QuanHeVoiTre,
        MaDinhDanhTre = child.MaDinhDanh,
        TienSuDiUng = child.TienSuDiUng,
        NgayTao = child.NgayTao,
        MaKhachHang = child.MaKhachHang,
        TenPhuHuynh = child.MaKhachHangNavigation.HoTen,
        SoCccdPhuHuynh = child.MaKhachHangNavigation.SoCccd,
        SdtPhuHuynh = child.MaKhachHangNavigation.Sdt
    };
}
