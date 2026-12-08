using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public class BillingService : IBillingService
{
    private const string StatusUnpaid = "Chưa thanh toán";
    private const string StatusPaid = "Đã thanh toán";
    private const string StatusFree = "Miễn phí";
    private const string StatusCancelled = "Đã hủy";

    private readonly AppDbContext _db;

    public BillingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<InvoiceListItemDto>> GetInvoicesAsync(string? trangThai, string? keyword)
    {
        var query = _db.TbHoaDonThanhToan
            .AsNoTracking()
            .Include(x => x.TbChiTietHoaDon).ThenInclude(c => c.MaVacXinNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaLichHenNavigation)
                .ThenInclude(l => l.MaHoSoTreNavigation)
                .ThenInclude(t => t.MaKhachHangNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoaDon.Contains(kw) ||
                (x.SoBienLai != null && x.SoBienLai.Contains(kw)) ||
                x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw));
        }

        var list = await query
            .OrderByDescending(x => x.NgayTao)
            .Take(200)
            .ToListAsync();

        return list.Select(x =>
        {
            var tre = x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation;
            var tong = x.TbChiTietHoaDon.Sum(c => c.DonGia * c.SoLuong);
            var tenVacXin = string.Join(", ", x.TbChiTietHoaDon.Select(c => c.MaVacXinNavigation.TenVacXin));

            return new InvoiceListItemDto
            {
                MaHoaDon = x.MaHoaDon,
                MaHoSoTiemChung = x.MaHoSoTiemChung,
                TenTre = tre.HoTen,
                TenPhuHuynh = tre.MaKhachHangNavigation.HoTen,
                SdtPhuHuynh = tre.MaKhachHangNavigation.Sdt,
                TenVacXin = tenVacXin,
                TongTien = tong,
                TrangThai = x.TrangThai,
                PhuongThuc = x.PhuongThuc,
                SoBienLai = x.SoBienLai,
                NgayTao = x.NgayTao,
                ThoiDiemXacNhan = x.ThoiDiemXacNhan,
                CoTheThanhToan = x.TrangThai == StatusUnpaid
            };
        }).ToList();
    }

    public async Task<ServiceResult<InvoiceDetailDto>> GetInvoiceAsync(string maHoaDon)
    {
        var x = await _db.TbHoaDonThanhToan
            .AsNoTracking()
            .Include(i => i.TbChiTietHoaDon).ThenInclude(c => c.MaVacXinNavigation)
            .Include(i => i.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaLichHenNavigation)
                .ThenInclude(l => l.MaHoSoTreNavigation)
                .ThenInclude(t => t.MaKhachHangNavigation)
            .Include(i => i.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaPhongKhamNavigation)
                .ThenInclude(p => p.MaCoSoNavigation)
            .FirstOrDefaultAsync(i => i.MaHoaDon == maHoaDon);

        if (x == null)
            return ServiceResult<InvoiceDetailDto>.NotFound("Không tìm thấy hóa đơn.");

        return ServiceResult<InvoiceDetailDto>.Ok(MapDetail(x));
    }

    public async Task<ServiceResult<InvoiceDetailDto>> ConfirmPaymentAsync(
        string maHoaDon, string maNhanSu, ConfirmPaymentDto dto)
    {
        if (string.IsNullOrWhiteSpace(maNhanSu))
            return ServiceResult<InvoiceDetailDto>.Unauthorized("Không xác định được nhân sự xác nhận.");

        if (string.IsNullOrWhiteSpace(dto.PhuongThuc))
            return ServiceResult<InvoiceDetailDto>.BadRequest("Vui lòng chọn phương thức thanh toán.");

        var phuongThuc = dto.PhuongThuc.Trim();
        if (phuongThuc is not ("Tiền mặt" or "Chuyển khoản"))
            return ServiceResult<InvoiceDetailDto>.BadRequest("Phương thức thanh toán không hợp lệ.");

        var invoice = await _db.TbHoaDonThanhToan
            .Include(i => i.TbChiTietHoaDon).ThenInclude(c => c.MaVacXinNavigation)
            .Include(i => i.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaLichHenNavigation)
                .ThenInclude(l => l.MaHoSoTreNavigation)
                .ThenInclude(t => t.MaKhachHangNavigation)
            .Include(i => i.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaPhongKhamNavigation)
                .ThenInclude(p => p.MaCoSoNavigation)
            .FirstOrDefaultAsync(i => i.MaHoaDon == maHoaDon);

        if (invoice == null)
            return ServiceResult<InvoiceDetailDto>.NotFound("Không tìm thấy hóa đơn.");

        if (invoice.TrangThai != StatusUnpaid)
            return ServiceResult<InvoiceDetailDto>.BadRequest($"Hóa đơn đang ở trạng thái \"{invoice.TrangThai}\", không thể thu thêm.");

        var tong = invoice.TbChiTietHoaDon.Sum(c => c.DonGia * c.SoLuong);
        invoice.PhuongThuc = phuongThuc;
        invoice.MaThamChieu = string.IsNullOrWhiteSpace(dto.MaThamChieu) ? null : dto.MaThamChieu.Trim();
        invoice.SoThucNhan = tong;
        invoice.SoBienLai = $"BL{DateTime.Now:yyMMddHHmmss}";
        invoice.MaNguoiXacNhan = maNhanSu;
        invoice.ThoiDiemXacNhan = DateTime.Now;
        invoice.TrangThai = tong <= 0 ? StatusFree : StatusPaid;
        invoice.DaDoiChieu = phuongThuc == "Tiền mặt";
        invoice.NoiDungDoiChieu = phuongThuc == "Tiền mặt"
            ? "Đã kiểm đếm tiền mặt tại quầy"
            : "Chờ đối chiếu chuyển khoản cuối ca";

        // Nếu hồ sơ đang chờ thanh toán thì chuyển sang chờ tiêm (sau khi thu)
        var hstc = invoice.MaHoSoTiemChungNavigation;
        if (hstc.TrangThai == "Chờ thanh toán")
            hstc.TrangThai = "Chờ tiêm";

        await _db.SaveChangesAsync();
        return ServiceResult<InvoiceDetailDto>.Ok(MapDetail(invoice), "Xác nhận thanh toán thành công.");
    }

    private static InvoiceDetailDto MapDetail(Entities.TbHoaDonThanhToan x)
    {
        var tre = x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation;
        var lines = x.TbChiTietHoaDon.Select(c => new InvoiceLineDto
        {
            MaVacXin = c.MaVacXin,
            TenVacXin = c.MaVacXinNavigation.TenVacXin,
            DonGia = c.DonGia,
            SoLuong = c.SoLuong,
            GhiChu = c.GhiChu
        }).ToList();

        return new InvoiceDetailDto
        {
            MaHoaDon = x.MaHoaDon,
            MaHoSoTiemChung = x.MaHoSoTiemChung,
            TenTre = tre.HoTen,
            TenPhuHuynh = tre.MaKhachHangNavigation.HoTen,
            SdtPhuHuynh = tre.MaKhachHangNavigation.Sdt,
            TenCoSo = x.MaHoSoTiemChungNavigation.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
            TrangThai = x.TrangThai,
            PhuongThuc = x.PhuongThuc,
            SoBienLai = x.SoBienLai,
            SoThucNhan = x.SoThucNhan,
            TongTien = lines.Sum(l => l.ThanhTien),
            NgayTao = x.NgayTao,
            ThoiDiemXacNhan = x.ThoiDiemXacNhan,
            ChiTiet = lines
        };
    }
}
