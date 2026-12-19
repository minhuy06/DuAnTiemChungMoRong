using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public class ReceptionReportService : IReceptionReportService
{
    private const string StatusUnpaid = "Chưa thanh toán";
    private const string StatusPaid = "Đã thanh toán";
    private const string StatusFree = "Miễn phí";
    private const string StatusCancelled = "Đã hủy";

    private const string ApptBooked = "Đã đặt";
    private const string ApptConfirmed = "Đã xác nhận";
    private const string ApptReceived = "Đã tiếp nhận";
    private const string ApptCancelled = "Đã hủy";
    private const string ApptNoShow = "Vắng mặt";

    private readonly AppDbContext _db;

    public ReceptionReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<RevenueReportDto> GetRevenueReportAsync(DateOnly tuNgay, DateOnly denNgay)
    {
        NormalizeRange(ref tuNgay, ref denNgay);
        var from = tuNgay.ToDateTime(TimeOnly.MinValue);
        var toExclusive = denNgay.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var invoices = await _db.TbHoaDonThanhToan
            .AsNoTracking()
            .Include(x => x.TbChiTietHoaDon)
            .Include(x => x.MaHoSoTiemChungNavigation)
                .ThenInclude(h => h.MaLichHenNavigation)
                .ThenInclude(l => l.MaHoSoTreNavigation)
                .ThenInclude(t => t.MaKhachHangNavigation)
            .Where(x => x.NgayTao >= from && x.NgayTao < toExclusive)
            .OrderByDescending(x => x.NgayTao)
            .ToListAsync();

        var rows = invoices.Select(x =>
        {
            var tong = x.TbChiTietHoaDon.Sum(c => c.DonGia * c.SoLuong);
            var tre = x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation;
            var chenh = x.TrangThai is StatusPaid or StatusFree
                ? x.SoThucNhan - tong
                : 0m;

            return new RevenueInvoiceRowDto
            {
                MaHoaDon = x.MaHoaDon,
                SoBienLai = x.SoBienLai,
                TenTre = tre.HoTen,
                TenPhuHuynh = tre.MaKhachHangNavigation.HoTen,
                TrangThai = x.TrangThai,
                PhuongThuc = x.PhuongThuc,
                TongTien = tong,
                SoThucNhan = x.SoThucNhan,
                ChenhLech = chenh,
                DaDoiChieu = x.DaDoiChieu,
                NgayTao = x.NgayTao,
                ThoiDiemXacNhan = x.ThoiDiemXacNhan
            };
        }).ToList();

        var paidOrFree = rows.Where(x => x.TrangThai is StatusPaid or StatusFree).ToList();
        var unpaid = rows.Where(x => x.TrangThai == StatusUnpaid).ToList();

        var report = new RevenueReportDto
        {
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TongHoaDon = rows.Count,
            SoDaThanhToan = rows.Count(x => x.TrangThai == StatusPaid),
            SoChuaThanhToan = unpaid.Count,
            SoMienPhi = rows.Count(x => x.TrangThai == StatusFree),
            SoDaHuy = rows.Count(x => x.TrangThai == StatusCancelled),
            TongPhaiThu = paidOrFree.Sum(x => x.TongTien) + unpaid.Sum(x => x.TongTien),
            TongThucThu = paidOrFree.Sum(x => x.SoThucNhan),
            TongChuaThu = unpaid.Sum(x => x.TongTien),
            ChenhLechDoiChieu = paidOrFree.Sum(x => x.ChenhLech),
            SoHoaDonChenhLech = paidOrFree.Count(x => x.ChenhLech != 0),
            SoChuaDoiChieu = paidOrFree.Count(x => !x.DaDoiChieu),
            TheoPhuongThuc = paidOrFree
                .GroupBy(x => string.IsNullOrWhiteSpace(x.PhuongThuc) ? "(Không ghi nhận)" : x.PhuongThuc!)
                .Select(g => new RevenueByMethodDto
                {
                    PhuongThuc = g.Key,
                    SoHoaDon = g.Count(),
                    TongThucThu = g.Sum(x => x.SoThucNhan)
                })
                .OrderByDescending(x => x.TongThucThu)
                .ToList(),
            TheoNgay = rows
                .GroupBy(x => DateOnly.FromDateTime(x.NgayTao))
                .Select(g => new RevenueDailyDto
                {
                    Ngay = g.Key,
                    SoHoaDon = g.Count(),
                    TongPhaiThu = g.Where(x => x.TrangThai != StatusCancelled).Sum(x => x.TongTien),
                    TongThucThu = g.Where(x => x.TrangThai is StatusPaid or StatusFree).Sum(x => x.SoThucNhan),
                    TongChuaThu = g.Where(x => x.TrangThai == StatusUnpaid).Sum(x => x.TongTien)
                })
                .OrderBy(x => x.Ngay)
                .ToList(),
            ChiTietCanDoiChieu = rows
                .Where(x => x.TrangThai is StatusPaid or StatusFree)
                .Where(x => !x.DaDoiChieu || x.ChenhLech != 0)
                .OrderByDescending(x => Math.Abs(x.ChenhLech))
                .ThenByDescending(x => x.NgayTao)
                .Take(100)
                .ToList()
        };

        return report;
    }

    public async Task<AppointmentStatsReportDto> GetAppointmentStatsAsync(DateOnly tuNgay, DateOnly denNgay)
    {
        NormalizeRange(ref tuNgay, ref denNgay);

        var appointments = await _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaKhungGioNavigation)
            .Where(x => x.NgayHen >= tuNgay && x.NgayHen <= denNgay)
            .ToListAsync();

        static decimal Rate(int part, int total) =>
            total <= 0 ? 0m : Math.Round(part * 100m / total, 1);

        var tong = appointments.Count;
        var received = appointments.Count(x => x.TrangThai == ApptReceived);
        var cancelled = appointments.Count(x => x.TrangThai == ApptCancelled);
        var noShow = appointments.Count(x => x.TrangThai == ApptNoShow);

        var report = new AppointmentStatsReportDto
        {
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TongLich = tong,
            SoDaDat = appointments.Count(x => x.TrangThai == ApptBooked),
            SoDaXacNhan = appointments.Count(x => x.TrangThai == ApptConfirmed),
            SoDaTiepNhan = received,
            SoDaHuy = cancelled,
            SoVangMat = noShow,
            TyLeDenKham = Rate(received, tong),
            TyLeHuy = Rate(cancelled, tong),
            TyLeVangMat = Rate(noShow, tong),
            TheoKenh = appointments
                .GroupBy(x => string.IsNullOrWhiteSpace(x.KenhDat) ? "(Không rõ)" : x.KenhDat)
                .Select(g =>
                {
                    var total = g.Count();
                    var den = g.Count(x => x.TrangThai == ApptReceived);
                    var huy = g.Count(x => x.TrangThai == ApptCancelled);
                    return new AppointmentChannelStatDto
                    {
                        KenhDat = g.Key,
                        TongLich = total,
                        SoDaTiepNhan = den,
                        SoDaHuy = huy,
                        TyLeDenKham = Rate(den, total),
                        TyLeHuy = Rate(huy, total)
                    };
                })
                .OrderByDescending(x => x.TongLich)
                .ToList(),
            TheoCa = appointments
                .GroupBy(x => new
                {
                    x.MaKhungGio,
                    x.MaKhungGioNavigation.CaLam,
                    Ten = $"{x.MaKhungGioNavigation.CaLam} {x.MaKhungGioNavigation.GioBatDau:HH:mm} - {x.MaKhungGioNavigation.GioKetThuc:HH:mm}",
                    x.MaKhungGioNavigation.GioBatDau
                })
                .Select(g =>
                {
                    var total = g.Count();
                    var den = g.Count(x => x.TrangThai == ApptReceived);
                    var huy = g.Count(x => x.TrangThai == ApptCancelled);
                    var vang = g.Count(x => x.TrangThai == ApptNoShow);
                    return new AppointmentSlotStatDto
                    {
                        MaKhungGio = g.Key.MaKhungGio,
                        CaLam = g.Key.CaLam,
                        TenKhungGio = g.Key.Ten,
                        TongLich = total,
                        SoDaDat = g.Count(x => x.TrangThai == ApptBooked),
                        SoDaXacNhan = g.Count(x => x.TrangThai == ApptConfirmed),
                        SoDaTiepNhan = den,
                        SoDaHuy = huy,
                        SoVangMat = vang,
                        TyLeDenKham = Rate(den, total),
                        TyLeHuy = Rate(huy, total),
                        TyLeVangMat = Rate(vang, total)
                    };
                })
                .OrderBy(x => x.CaLam)
                .ThenBy(x => x.TenKhungGio)
                .ToList()
        };

        return report;
    }

    private static void NormalizeRange(ref DateOnly tuNgay, ref DateOnly denNgay)
    {
        if (denNgay < tuNgay)
            (tuNgay, denNgay) = (denNgay, tuNgay);

        // Giới hạn tối đa 366 ngày: giữ ngày kết thúc (thường là hiện tại),
        // kéo ngày bắt đầu lên — tránh cắt mất dữ liệu gần đây.
        if (denNgay > tuNgay.AddDays(366))
            tuNgay = denNgay.AddDays(-366);
    }
}
