using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public class ReceptionService : IReceptionService
{
    private const string StatusBooked = "Đã đặt";
    private const string StatusConfirmed = "Đã xác nhận";
    private const string StatusReceived = "Đã tiếp nhận";
    private const string StatusCancelled = "Đã hủy";
    private const string HstcWaitingScreening = "Chờ khám sàng lọc";

    private readonly AppDbContext _db;

    public ReceptionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ReceptionQueueItemDto>> GetWaitingQueueAsync(DateOnly? ngayHen, string? keyword)
    {
        var date = ngayHen ?? DateOnly.FromDateTime(DateTime.Today);

        var query = _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .Where(x =>
                x.NgayHen == date &&
                x.TbHoSoTiemChung == null &&
                (x.TrangThai == StatusBooked || x.TrangThai == StatusConfirmed));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw) ||
                x.MaLichHen.Contains(kw));
        }

        var list = await query
            .OrderBy(x => x.MaKhungGioNavigation.GioBatDau)
            .ThenBy(x => x.NgayTao)
            .ToListAsync();

        return list.Select(x => new ReceptionQueueItemDto
        {
            MaLichHen = x.MaLichHen,
            TenTre = x.MaHoSoTreNavigation.HoTen,
            TenPhuHuynh = x.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen,
            SdtPhuHuynh = x.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt,
            TenVacXin = x.MaVacXinNavigation.TenVacXin,
            TenCoSo = x.MaPhongNavigation.MaCoSoNavigation.TenCoSo,
            TenPhong = x.MaPhongNavigation.TenPhong,
            NgayHen = x.NgayHen,
            TenKhungGio = $"{x.MaKhungGioNavigation.CaLam} {x.MaKhungGioNavigation.GioBatDau:HH:mm} - {x.MaKhungGioNavigation.GioKetThuc:HH:mm}",
            TrangThaiLichHen = x.TrangThai
        }).ToList();
    }

    public async Task<List<ReceptionRecordDto>> GetTodayRecordsAsync(DateOnly? ngayHen)
    {
        var date = ngayHen ?? DateOnly.FromDateTime(DateTime.Today);

        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = date.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var list = await _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaVacXinNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoaDonThanhToan)
            .Where(x => x.ThoiDiemTiepNhan >= start && x.ThoiDiemTiepNhan < end)
            .OrderByDescending(x => x.ThoiDiemTiepNhan)
            .ToListAsync();

        return list.Select(x =>
        {
            var invoice = x.TbHoaDonThanhToan
                .OrderByDescending(h => h.NgayTao)
                .FirstOrDefault(h => h.TrangThai != "Đã hủy");

            return new ReceptionRecordDto
            {
                MaHoSoTiemChung = x.MaHoSoTiemChung,
                MaLichHen = x.MaLichHen,
                SoThuTu = x.SoThuTu,
                TenTre = x.MaLichHenNavigation.MaHoSoTreNavigation.HoTen,
                TenPhuHuynh = x.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen,
                TenVacXin = x.MaLichHenNavigation.MaVacXinNavigation.TenVacXin,
                TenPhong = x.MaPhongKhamNavigation.TenPhong,
                TenCoSo = x.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
                ThoiDiemTiepNhan = x.ThoiDiemTiepNhan,
                TrangThai = x.TrangThai,
                MaHoaDon = invoice?.MaHoaDon,
                TrangThaiHoaDon = invoice?.TrangThai
            };
        }).ToList();
    }

    public async Task<ServiceResult<ReceptionRecordDto>> CheckInAsync(string maLichHen, string maNhanSuLeTan)
    {
        if (string.IsNullOrWhiteSpace(maNhanSuLeTan))
            return ServiceResult<ReceptionRecordDto>.Unauthorized("Không xác định được nhân sự lễ tân đang đăng nhập.");

        var staffExists = await _db.TbNhanSuYte.AnyAsync(x => x.MaNhanSu == maNhanSuLeTan);
        if (!staffExists)
            return ServiceResult<ReceptionRecordDto>.BadRequest("Tài khoản lễ tân chưa gắn mã nhân sự.");

        var lich = await _db.TbLichHen
            .Include(x => x.TbHoSoTiemChung)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen);

        if (lich == null)
            return ServiceResult<ReceptionRecordDto>.NotFound("Không tìm thấy lịch hẹn.");

        if (lich.MaHoSoTreNavigation.TrangThai != ChildProfileStatuses.Verified)
            return ServiceResult<ReceptionRecordDto>.BadRequest("Hồ sơ trẻ chưa xác minh. Vui lòng đối chiếu giấy tờ và xác minh hồ sơ trước khi tiếp nhận.");

        if (lich.TbHoSoTiemChung != null)
            return ServiceResult<ReceptionRecordDto>.Conflict("Lịch hẹn này đã được tiếp nhận.");

        if (lich.TrangThai is not (StatusBooked or StatusConfirmed))
            return ServiceResult<ReceptionRecordDto>.BadRequest($"Không thể tiếp nhận lịch ở trạng thái \"{lich.TrangThai}\".");

        if (lich.TrangThai == StatusCancelled)
            return ServiceResult<ReceptionRecordDto>.BadRequest("Lịch hẹn đã hủy.");

        // Nếu còn Đã đặt thì tự xác nhận khi tiếp nhận
        if (lich.TrangThai == StatusBooked)
            lich.TrangThai = StatusConfirmed;

        var todayStart = DateTime.Today;
        var todayEnd = todayStart.AddDays(1);
        var nextStt = await _db.TbHoSoTiemChung
            .Where(x =>
                x.MaPhongKham == lich.MaPhong &&
                x.ThoiDiemTiepNhan >= todayStart &&
                x.ThoiDiemTiepNhan < todayEnd)
            .Select(x => (int?)x.SoThuTu)
            .MaxAsync() ?? 0;

        var maHstc = $"HSTC_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var hstc = new TbHoSoTiemChung
        {
            MaHoSoTiemChung = maHstc,
            MaLichHen = lich.MaLichHen,
            MaPhongKham = lich.MaPhong,
            SoThuTu = nextStt + 1,
            ThoiDiemTiepNhan = DateTime.Now,
            MaLeTanTiepNhan = maNhanSuLeTan,
            TrangThai = HstcWaitingScreening
        };

        lich.TrangThai = StatusReceived;

        // Tạo hóa đơn chờ thanh toán theo đơn giá vắc-xin
        var donGia = lich.MaVacXinNavigation.DonGia;
        var maHd = $"HD_{DateTime.UtcNow:yyMMddHHmmssfff}";
        var invoice = new TbHoaDonThanhToan
        {
            MaHoaDon = maHd,
            MaHoSoTiemChung = maHstc,
            SoThucNhan = 0,
            DaDoiChieu = false,
            TrangThai = donGia <= 0 ? "Miễn phí" : "Chưa thanh toán",
            ThoiDiemXacNhan = donGia <= 0 ? DateTime.Now : null,
            MaNguoiXacNhan = donGia <= 0 ? maNhanSuLeTan : null,
            NoiDungDoiChieu = donGia <= 0 ? "Vắc-xin miễn phí chương trình TCMR" : "Chờ phụ huynh thanh toán tại quầy",
            NgayTao = DateTime.Now
        };

        var line = new TbChiTietHoaDon
        {
            MaChiTietHd = $"CTHD_{DateTime.UtcNow:yyMMddHHmmssfff}",
            MaHoaDon = maHd,
            MaVacXin = lich.MaVacXin,
            DonGia = donGia,
            SoLuong = 1,
            GhiChu = donGia <= 0 ? "Miễn phí TCMR" : "Vắc-xin dịch vụ"
        };

        _db.TbHoSoTiemChung.Add(hstc);
        _db.TbHoaDonThanhToan.Add(invoice);
        _db.TbChiTietHoaDon.Add(line);
        await _db.SaveChangesAsync();

        return ServiceResult<ReceptionRecordDto>.Ok(new ReceptionRecordDto
        {
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            MaLichHen = lich.MaLichHen,
            SoThuTu = hstc.SoThuTu,
            TenTre = lich.MaHoSoTreNavigation.HoTen,
            TenPhuHuynh = lich.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen,
            TenVacXin = lich.MaVacXinNavigation.TenVacXin,
            TenPhong = lich.MaPhongNavigation.TenPhong,
            TenCoSo = lich.MaPhongNavigation.MaCoSoNavigation.TenCoSo,
            ThoiDiemTiepNhan = hstc.ThoiDiemTiepNhan,
            TrangThai = hstc.TrangThai,
            MaHoaDon = invoice.MaHoaDon,
            TrangThaiHoaDon = invoice.TrangThai
        }, $"Tiếp nhận thành công. Số thứ tự: {hstc.SoThuTu}");
    }
}
