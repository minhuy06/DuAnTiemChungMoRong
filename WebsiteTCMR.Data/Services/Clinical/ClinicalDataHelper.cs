using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Data.Services.Clinical;

/// <summary>
/// Các hàm truy vấn dùng chung cho các dịch vụ lâm sàng (nhân sự, cơ sở, phòng ban, hóa đơn).
/// </summary>
internal static class ClinicalDataHelper
{
    public static async Task<TbNhanSuYte?> GetStaffContextAsync(AppDbContext db, string maNhanSu)
    {
        if (string.IsNullOrWhiteSpace(maNhanSu))
            return null;

        return await db.TbNhanSuYte
            .AsNoTracking()
            .Include(x => x.MaTaiKhoanNavigation)
            .Include(x => x.MaPhongPhuTrachNavigation)
            .FirstOrDefaultAsync(x => x.MaNhanSu == maNhanSu);
    }

    public static async Task<string> GetPaymentStatusLabelAsync(AppDbContext db, string maHoSoTiemChung)
    {
        var invoice = await db.TbHoaDonThanhToan
            .AsNoTracking()
            .Where(x => x.MaHoSoTiemChung == maHoSoTiemChung && x.TrangThai != InvoiceStatuses.Cancelled)
            .OrderByDescending(x => x.NgayTao)
            .FirstOrDefaultAsync();

        return invoice?.TrangThai ?? "Chưa lập hóa đơn";
    }
}
