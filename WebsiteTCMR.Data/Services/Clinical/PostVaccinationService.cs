using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Utilities;

namespace WebsiteTCMR.Data.Services.Clinical;

public class PostVaccinationService : IPostVaccinationService
{
    private readonly AppDbContext _db;

    public PostVaccinationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<MonitoringQueueItemDto>> GetMonitoringQueueAsync(
        string? maPhongTheoDoi,
        string? keyword,
        string? trangThai)
    {
        var query = _db.TbHoSoTheoDoiSauTiem
            .AsNoTracking()
            .Include(x => x.MaPhongTheoDoiNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh)
            .Include(x => x.TbChiTietTheoDoiSauTiem)
            .AsQueryable();

        if (string.IsNullOrWhiteSpace(trangThai))
        {
            query = query.Where(x =>
                x.TrangThai == VaccinationRecordStatuses.Monitoring ||
                x.TrangThai == VaccinationRecordStatuses.NeedHandling);
        }
        else if (!string.Equals(trangThai, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.TrangThai == trangThai.Trim());
        }

        if (!string.IsNullOrWhiteSpace(maPhongTheoDoi) && !string.Equals(maPhongTheoDoi, "ALL", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.MaPhongTheoDoi == maPhongTheoDoi);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoSoTheoDoi.Contains(kw) ||
                x.MaHoSoTiemChung.Contains(kw) ||
                x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw));
        }

        var list = await query
            .OrderByDescending(x => x.TrangThai == VaccinationRecordStatuses.NeedHandling)
            .ThenByDescending(x => x.ThoiDiemBatDau)
            .Take(200)
            .ToListAsync();

        var now = DateTime.Now;
        return list.Select(x => MapQueueItem(x, now)).ToList();
    }

    public async Task<ServiceResult<MonitoringDetailDto>> GetMonitoringDetailAsync(string maHoSoTheoDoi)
    {
        if (string.IsNullOrWhiteSpace(maHoSoTheoDoi))
            return ServiceResult<MonitoringDetailDto>.BadRequest("Thiếu mã hồ sơ theo dõi.");

        var td = await _db.TbHoSoTheoDoiSauTiem
            .AsNoTracking()
            .Include(x => x.MaPhongTheoDoiNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaLoCoSoNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.TbGiayChungNhanTiemChung)
            .Include(x => x.TbChiTietTheoDoiSauTiem).ThenInclude(d => d.MaDieuDuongNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.TbChiTietTheoDoiSauTiem).ThenInclude(d => d.MaCoSoChuyenVienNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTheoDoi == maHoSoTheoDoi.Trim());

        if (td == null)
            return ServiceResult<MonitoringDetailDto>.NotFound("Không tìm thấy hồ sơ theo dõi sau tiêm.");

        var injections = (td.MaHoSoTiemChungNavigation.TbPhieuSangLoc?.TbChiTietChiDinh ?? [])
            .Where(c => c.TbThucHienTiem != null)
            .Select(c =>
            {
                var tht = c.TbThucHienTiem!;
                var latestGcn = tht.TbGiayChungNhanTiemChung
                    .OrderByDescending(g => g.TrangThai == CertificateStatuses.Active)
                    .ThenByDescending(g => g.PhienBan)
                    .FirstOrDefault();

                return new InjectionCertificateSummaryDto
                {
                    MaThucHienTiem = tht.MaThucHienTiem,
                    MaVacXin = c.MaVacXin,
                    TenVacXin = c.MaVacXinNavigation.TenVacXin,
                    ThuTuMuiTiem = c.ThuTuMuiTiem,
                    SoLoVacXin = tht.MaLoCoSoNavigation.SoLoVacXin,
                    ViTriTiem = tht.ViTriTiem,
                    ThoiDiemTiem = tht.ThoiDiemTiem,
                    TenBacSiTiem = tht.MaBacSiTiemNavigation.MaTaiKhoanNavigation.HoTen,
                    PhienBanMuiTiem = tht.PhienBan,
                    SoGcnHieuLuc = latestGcn?.TrangThai == CertificateStatuses.Active ? latestGcn.SoGcn : null,
                    PhienBanGcn = latestGcn?.PhienBan,
                    QrDinhDanh = latestGcn?.QrdinhDanh,
                    SoLanIn = latestGcn?.SoLanIn ?? 0,
                    TrangThaiGcn = latestGcn?.TrangThai
                };
            })
            .ToList();

        var evaluations = td.TbChiTietTheoDoiSauTiem
            .OrderByDescending(d => d.ThoiDiemDanhGia)
            .Select(d => new MonitoringEvaluationItemDto
            {
                MaDanhGia = d.MaDanhGia,
                ThoiDiemDanhGia = d.ThoiDiemDanhGia,
                NhietDoSauTiem = d.NhietDoSauTiem,
                TinhTrang = d.TinhTrang,
                DauHieuViTriTiem = d.DauHieuViTriTiem,
                DauHieuToanThan = d.DauHieuToanThan,
                MucDoPhanUng = d.MucDoPhanUng,
                BienPhapXuTri = d.BienPhapXuTri,
                MaCoSoChuyenVien = d.MaCoSoChuyenVien,
                TenCoSoChuyenVien = d.MaCoSoChuyenVienNavigation?.TenCoSo,
                ThoiDiemChuyenVien = d.ThoiDiemChuyenVien,
                GhiChu = d.GhiChu,
                TenDieuDuong = d.MaDieuDuongNavigation.MaTaiKhoanNavigation.HoTen
            })
            .ToList();

        return ServiceResult<MonitoringDetailDto>.Ok(new MonitoringDetailDto
        {
            ThongTin = MapQueueItem(td, DateTime.Now),
            MuiDaTiem = injections,
            LichSuDanhGia = evaluations
        });
    }

    public async Task<ServiceResult<MonitoringDetailDto>> SaveEvaluationAsync(string maNhanSu, SaveMonitoringEvaluationDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<MonitoringDetailDto>.Unauthorized("Không xác định được thông tin điều dưỡng.");

        if (dto.NhietDoSauTiem < 34.0m || dto.NhietDoSauTiem > 43.0m)
            return ServiceResult<MonitoringDetailDto>.BadRequest("Nhiệt độ sau tiêm phải trong khoảng 34.0 - 43.0 °C.");

        if (dto.TinhTrang is not (PostReactionStatuses.Normal or PostReactionStatuses.Abnormal))
            return ServiceResult<MonitoringDetailDto>.BadRequest("Tình trạng đánh giá không hợp lệ.");

        var td = await _db.TbHoSoTheoDoiSauTiem
            .Include(x => x.MaHoSoTiemChungNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTheoDoi == dto.MaHoSoTheoDoi);

        if (td == null)
            return ServiceResult<MonitoringDetailDto>.NotFound("Không tìm thấy hồ sơ theo dõi sau tiêm.");

        if (td.TrangThai == VaccinationRecordStatuses.Transferred)
            return ServiceResult<MonitoringDetailDto>.Conflict("Hồ sơ này đã chuyển viện, không thể tiếp tục cập nhật theo dõi tại trạm.");

        if (dto.ThoiDiemDanhGia < td.ThoiDiemBatDau || dto.ThoiDiemDanhGia > DateTime.Now.AddMinutes(5))
            return ServiceResult<MonitoringDetailDto>.BadRequest("Thời điểm đánh giá không được trước thời điểm bắt đầu theo dõi hoặc ở tương lai.");

        if (dto.TinhTrang == PostReactionStatuses.Abnormal)
        {
            if (string.IsNullOrWhiteSpace(dto.MucDoPhanUng) || !ReactionSeverityLevels.All.Contains(dto.MucDoPhanUng))
                return ServiceResult<MonitoringDetailDto>.BadRequest("Khi ghi nhận bất thường, vui lòng chọn mức độ phản ứng hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.DauHieuToanThan) && string.IsNullOrWhiteSpace(dto.DauHieuViTriTiem))
                return ServiceResult<MonitoringDetailDto>.BadRequest("Vui lòng mô tả dấu hiệu bất thường tại vị trí tiêm hoặc toàn thân.");

            if (dto.KetThucTheoDoi)
                return ServiceResult<MonitoringDetailDto>.BadRequest("Không thể kết thúc theo dõi khi trẻ đang có dấu hiệu bất thường.");
        }

        if (dto.KetThucTheoDoi)
        {
            var minEnd = td.ThoiDiemBatDau.AddMinutes(ClinicalDefaults.MinimumMonitoringMinutes);
            if (DateTime.Now < minEnd)
                return ServiceResult<MonitoringDetailDto>.BadRequest($"Chưa đủ thời gian theo dõi tối thiểu {ClinicalDefaults.MinimumMonitoringMinutes} phút (đủ lúc {minEnd:HH:mm}). Bạn có thể lưu đánh giá mà chưa kết thúc.");
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        _db.TbChiTietTheoDoiSauTiem.Add(new TbChiTietTheoDoiSauTiem
        {
            MaDanhGia = QrCodeHelper.GenerateShortCode("DG_"),
            MaHoSoTheoDoi = td.MaHoSoTheoDoi,
            MaDieuDuong = staff.MaNhanSu,
            ThoiDiemDanhGia = dto.ThoiDiemDanhGia,
            NhietDoSauTiem = dto.NhietDoSauTiem,
            TinhTrang = dto.TinhTrang,
            DauHieuViTriTiem = string.IsNullOrWhiteSpace(dto.DauHieuViTriTiem) ? null : dto.DauHieuViTriTiem.Trim(),
            DauHieuToanThan = string.IsNullOrWhiteSpace(dto.DauHieuToanThan) ? null : dto.DauHieuToanThan.Trim(),
            MucDoPhanUng = dto.TinhTrang == PostReactionStatuses.Abnormal ? dto.MucDoPhanUng : null,
            BienPhapXuTri = string.IsNullOrWhiteSpace(dto.BienPhapXuTri) ? null : dto.BienPhapXuTri.Trim(),
            GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim()
        });

        if (dto.TinhTrang == PostReactionStatuses.Abnormal)
        {
            td.TrangThai = VaccinationRecordStatuses.NeedHandling;
            td.MaHoSoTiemChungNavigation.TrangThai = VaccinationRecordStatuses.NeedHandling;
        }
        else if (dto.KetThucTheoDoi)
        {
            td.TrangThai = VaccinationRecordStatuses.MonitoringCompleted;
            td.ThoiDiemKetThuc = dto.ThoiDiemDanhGia;
            td.MaHoSoTiemChungNavigation.TrangThai = VaccinationRecordStatuses.MonitoringCompleted;
        }
        else
        {
            td.TrangThai = VaccinationRecordStatuses.Monitoring;
            td.MaHoSoTiemChungNavigation.TrangThai = VaccinationRecordStatuses.Monitoring;
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetMonitoringDetailAsync(td.MaHoSoTheoDoi);
    }

    public async Task<ServiceResult<string>> CreateEmergencyTransferReportAsync(string maNhanSu, CreateEmergencyTransferReportDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<string>.Unauthorized("Không xác định được thông tin điều dưỡng.");

        if (!ReactionSeverityLevels.All.Contains(dto.MucDoPhanUng))
            return ServiceResult<string>.BadRequest("Mức độ phản ứng không hợp lệ.");

        if (string.IsNullOrWhiteSpace(dto.DauHieuToanThan) || string.IsNullOrWhiteSpace(dto.BienPhapXuTri))
            return ServiceResult<string>.BadRequest("Vui lòng nhập đầy đủ triệu chứng lâm sàng và biện pháp xử trí.");

        var td = await _db.TbHoSoTheoDoiSauTiem
            .Include(x => x.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.TbGiayChungNhanTiemChung)
            .FirstOrDefaultAsync(x => x.MaHoSoTheoDoi == dto.MaHoSoTheoDoi);

        if (td == null)
            return ServiceResult<string>.NotFound("Không tìm thấy hồ sơ theo dõi sau tiêm.");

        if (dto.ThoiDiemDanhGia < td.ThoiDiemBatDau)
            return ServiceResult<string>.BadRequest("Thời điểm phát hiện phản ứng không thể trước thời điểm bắt đầu theo dõi.");

        if (dto.ChuyenVien)
        {
            if (string.IsNullOrWhiteSpace(dto.MaCoSoChuyenVien))
                return ServiceResult<string>.BadRequest("Vui lòng chọn cơ sở y tế tiếp nhận chuyển viện.");

            var facilityExists = await _db.TbCoSoYte.AsNoTracking().AnyAsync(c => c.MaCoSo == dto.MaCoSoChuyenVien);
            if (!facilityExists)
                return ServiceResult<string>.BadRequest("Cơ sở chuyển viện không tồn tại.");
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        var maDanhGia = QrCodeHelper.GenerateShortCode("DG_");
        var thoiDiemChuyen = dto.ChuyenVien ? (dto.ThoiDiemChuyenVien ?? DateTime.Now) : (DateTime?)null;

        _db.TbChiTietTheoDoiSauTiem.Add(new TbChiTietTheoDoiSauTiem
        {
            MaDanhGia = maDanhGia,
            MaHoSoTheoDoi = td.MaHoSoTheoDoi,
            MaDieuDuong = staff.MaNhanSu,
            MaCoSoChuyenVien = dto.ChuyenVien ? dto.MaCoSoChuyenVien : null,
            ThoiDiemDanhGia = dto.ThoiDiemDanhGia,
            NhietDoSauTiem = dto.NhietDoSauTiem,
            TinhTrang = PostReactionStatuses.Abnormal,
            DauHieuViTriTiem = string.IsNullOrWhiteSpace(dto.DauHieuViTriTiem) ? null : dto.DauHieuViTriTiem.Trim(),
            DauHieuToanThan = dto.DauHieuToanThan.Trim(),
            MucDoPhanUng = dto.MucDoPhanUng,
            BienPhapXuTri = dto.BienPhapXuTri.Trim(),
            ThoiDiemChuyenVien = thoiDiemChuyen,
            GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim()
        });

        if (dto.ChuyenVien)
        {
            td.TrangThai = VaccinationRecordStatuses.Transferred;
            td.ThoiDiemKetThuc = thoiDiemChuyen;
            td.MaHoSoTiemChungNavigation.TrangThai = VaccinationRecordStatuses.Transferred;

            var certs = (td.MaHoSoTiemChungNavigation.TbPhieuSangLoc?.TbChiTietChiDinh ?? [])
                .Where(c => c.TbThucHienTiem != null)
                .SelectMany(c => c.TbThucHienTiem!.TbGiayChungNhanTiemChung)
                .Where(g => g.TrangThai == CertificateStatuses.Active);
            foreach (var g in certs)
            {
                g.TrangThai = CertificateStatuses.Revoked;
            }
        }
        else
        {
            td.TrangThai = VaccinationRecordStatuses.NeedHandling;
            td.MaHoSoTiemChungNavigation.TrangThai = VaccinationRecordStatuses.NeedHandling;
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<string>.Ok(maDanhGia, "Đã lập biên bản xử trí phản ứng sau tiêm.");
    }

    public async Task<ServiceResult<EmergencyReportPrintDto>> GetEmergencyReportPrintAsync(string maDanhGia)
    {
        var dg = await _db.TbChiTietTheoDoiSauTiem
            .AsNoTracking()
            .Include(d => d.MaDieuDuongNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(d => d.MaCoSoChuyenVienNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaPhongTheoDoiNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaLoCoSoNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .FirstOrDefaultAsync(d => d.MaDanhGia == maDanhGia);

        if (dg == null)
            return ServiceResult<EmergencyReportPrintDto>.NotFound("Không tìm thấy biên bản đánh giá sau tiêm.");

        var td = dg.MaHoSoTheoDoiNavigation;
        var hstc = td.MaHoSoTiemChungNavigation;
        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;

        var shots = (hstc.TbPhieuSangLoc?.TbChiTietChiDinh ?? [])
            .Where(c => c.TbThucHienTiem != null)
            .Select(c => new InjectionCertificateSummaryDto
            {
                MaThucHienTiem = c.TbThucHienTiem!.MaThucHienTiem,
                TenVacXin = c.MaVacXinNavigation.TenVacXin,
                ThuTuMuiTiem = c.ThuTuMuiTiem,
                SoLoVacXin = c.TbThucHienTiem.MaLoCoSoNavigation.SoLoVacXin,
                ViTriTiem = c.TbThucHienTiem.ViTriTiem,
                ThoiDiemTiem = c.TbThucHienTiem.ThoiDiemTiem,
                TenBacSiTiem = c.TbThucHienTiem.MaBacSiTiemNavigation.MaTaiKhoanNavigation.HoTen
            }).ToList();

        return ServiceResult<EmergencyReportPrintDto>.Ok(new EmergencyReportPrintDto
        {
            MaDanhGia = dg.MaDanhGia,
            MaHoSoTheoDoi = td.MaHoSoTheoDoi,
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            TenCoSo = td.MaPhongTheoDoiNavigation.MaCoSoNavigation.TenCoSo,
            DiaChiCoSo = td.MaPhongTheoDoiNavigation.MaCoSoNavigation.DiaChi,
            TenPhongTheoDoi = td.MaPhongTheoDoiNavigation.TenPhong,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            ThoiDiemDanhGia = dg.ThoiDiemDanhGia,
            NhietDoSauTiem = dg.NhietDoSauTiem,
            DauHieuViTriTiem = dg.DauHieuViTriTiem,
            DauHieuToanThan = dg.DauHieuToanThan,
            MucDoPhanUng = dg.MucDoPhanUng,
            BienPhapXuTri = dg.BienPhapXuTri,
            TenCoSoChuyenVien = dg.MaCoSoChuyenVienNavigation?.TenCoSo,
            ThoiDiemChuyenVien = dg.ThoiDiemChuyenVien,
            GhiChu = dg.GhiChu,
            TenDieuDuong = dg.MaDieuDuongNavigation.MaTaiKhoanNavigation.HoTen,
            TrangThaiHoSo = td.TrangThai,
            MuiDaTiem = shots
        });
    }

    public async Task<ServiceResult<CertificatePrintDto>> GetOrIssueCertificatePrintAsync(
        string maNhanSu,
        IssueCertificateRequestDto dto,
        string? verificationBaseUrl = null)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<CertificatePrintDto>.Unauthorized("Không xác định được thông tin điều dưỡng cấp giấy.");

        var tht = await _db.TbThucHienTiem
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(t => t.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbHoSoTheoDoiSauTiem)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(tr => tr.MaKhachHangNavigation)
            .Include(t => t.TbGiayChungNhanTiemChung).ThenInclude(g => g.MaDieuDuongInNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.TbGiayChungNhanTiemChung).ThenInclude(g => g.MaBacSiKySoNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .FirstOrDefaultAsync(t => t.MaThucHienTiem == dto.MaThucHienTiem);

        if (tht == null)
            return ServiceResult<CertificatePrintDto>.NotFound("Không tìm thấy mũi tiêm thực tế.");

        var chiDinh = tht.MaChiDinhNavigation;
        var psl = chiDinh.MaPhieuSangLocNavigation;
        var hstc = psl.MaHoSoTiemChungNavigation;
        var td = hstc.TbHoSoTheoDoiSauTiem;

        if (td == null || td.TrangThai != VaccinationRecordStatuses.MonitoringCompleted)
            return ServiceResult<CertificatePrintDto>.BadRequest("Chỉ cấp hoặc in Giấy chứng nhận khi hồ sơ theo dõi sau tiêm đã đạt trạng thái Hoàn tất theo dõi.");

        using var tx = await _db.Database.BeginTransactionAsync();

        var activeCert = tht.TbGiayChungNhanTiemChung
            .FirstOrDefault(g => g.TrangThai == CertificateStatuses.Active);

        if (activeCert == null)
        {
            var lastReplaced = tht.TbGiayChungNhanTiemChung
                .Where(g => g.TrangThai == CertificateStatuses.Replaced)
                .OrderByDescending(g => g.PhienBan)
                .FirstOrDefault();

            var soGcn = QrCodeHelper.GenerateCertificateNumber();
            var vx = chiDinh.MaVacXinNavigation;

            var vacXinHen = dto.VacXinHenTiem;
            var ngayHen = dto.NgayHenTiep;
            if (string.IsNullOrWhiteSpace(vacXinHen) && chiDinh.ThuTuMuiTiem < vx.SoMuiCoBan)
            {
                vacXinHen = $"{vx.TenVacXin} (Mũi {chiDinh.ThuTuMuiTiem + 1})";
                ngayHen ??= DateOnly.FromDateTime(tht.ThoiDiemTiem).AddDays(vx.KhoangCachToiThieuNgay > 0 ? vx.KhoangCachToiThieuNgay : 28);
            }

            activeCert = new TbGiayChungNhanTiemChung
            {
                SoGcn = soGcn,
                MaThucHienTiem = tht.MaThucHienTiem,
                MaDieuDuongIn = staff.MaNhanSu,
                MaBacSiKySo = psl.MaBacSi,
                SoGcnthayThe = lastReplaced?.SoGcn,
                PhienBan = (lastReplaced?.PhienBan ?? 0) + 1,
                QrdinhDanh = QrCodeHelper.BuildQrIdentifier(soGcn),
                NgayCap = DateTime.Now,
                VacXinHenTiem = string.IsNullOrWhiteSpace(vacXinHen) ? null : vacXinHen.Trim(),
                NgayHenTiep = ngayHen,
                SoLanIn = dto.IncrementPrintCount ? 1 : 0,
                TrangThai = CertificateStatuses.Active
            };
            _db.TbGiayChungNhanTiemChung.Add(activeCert);
        }
        else if (dto.IncrementPrintCount)
        {
            activeCert.SoLanIn += 1;
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;
        var coSo = tht.MaLoCoSoNavigation.MaCoSoNavigation;
        var qrPayload = QrCodeHelper.BuildQrPayload(activeCert.QrdinhDanh, verificationBaseUrl);

        var tenDieuDuongIn = activeCert.MaDieuDuongIn == staff.MaNhanSu
            ? staff.MaTaiKhoanNavigation.HoTen
            : activeCert.MaDieuDuongInNavigation?.MaTaiKhoanNavigation?.HoTen ?? staff.MaTaiKhoanNavigation.HoTen;

        var tenBacSiKySo = activeCert.MaBacSiKySoNavigation?.MaTaiKhoanNavigation?.HoTen
            ?? psl.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen;

        return ServiceResult<CertificatePrintDto>.Ok(new CertificatePrintDto
        {
            SoGcn = activeCert.SoGcn,
            SoGcnThayThe = activeCert.SoGcnthayThe,
            PhienBan = activeCert.PhienBan,
            QrDinhDanh = activeCert.QrdinhDanh,
            QrDataUri = QrCodeHelper.GeneratePngDataUri(qrPayload),
            QrSvgMarkup = QrCodeHelper.GenerateSvgMarkup(qrPayload),
            NgayCap = activeCert.NgayCap,
            SoLanIn = activeCert.SoLanIn,
            TrangThai = activeCert.TrangThai,
            MaThucHienTiem = tht.MaThucHienTiem,
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            MaDinhDanhTre = tre.MaDinhDanh,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            DiaChi = ph.DiaChi,
            TenCoSo = coSo.TenCoSo,
            DiaChiCoSo = coSo.DiaChi,
            TenVacXin = chiDinh.MaVacXinNavigation.TenVacXin,
            ThuTuMuiTiem = chiDinh.ThuTuMuiTiem,
            SoLoVacXin = tht.MaLoCoSoNavigation.SoLoVacXin,
            LieuLuong = chiDinh.LieuLuongChiDinh,
            DonVi = chiDinh.DonViChiDinh,
            DuongTiem = chiDinh.DuongTiemChiDinh,
            ViTriTiem = tht.ViTriTiem,
            ThoiDiemTiem = tht.ThoiDiemTiem,
            TenBacSiKham = psl.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen,
            TenBacSiTiem = tht.MaBacSiTiemNavigation.MaTaiKhoanNavigation.HoTen,
            TenBacSiKySo = tenBacSiKySo,
            TenDieuDuongIn = tenDieuDuongIn,
            VacXinHenTiem = activeCert.VacXinHenTiem,
            NgayHenTiep = activeCert.NgayHenTiep,
            TrangThaiTheoDoi = td.TrangThai
        });
    }

    public async Task<ClinicalReportDto> GetClinicalReportAsync(ClinicalReportFilterDto filter)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var fromDate = filter.TuNgay ?? today.AddDays(-90);
        var toDate = filter.DenNgay ?? today;
        if (toDate < fromDate)
            (fromDate, toDate) = (toDate, fromDate);

        var start = fromDate.ToDateTime(TimeOnly.MinValue);
        var end = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var facilityFilter = string.IsNullOrWhiteSpace(filter.MaCoSo) || filter.MaCoSo == "ALL" ? null : filter.MaCoSo;

        var screenings = await _db.TbPhieuSangLoc
            .AsNoTracking()
            .Include(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaPhongKhamNavigation).ThenInclude(pk => pk.MaCoSoNavigation)
            .Where(p => p.ThoiGianKham >= start && p.ThoiGianKham < end &&
                        (facilityFilter == null || p.MaHoSoTiemChungNavigation.MaPhongKhamNavigation.MaCoSo == facilityFilter))
            .ToListAsync();

        var injections = await _db.TbThucHienTiem
            .AsNoTracking()
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbHoSoTheoDoiSauTiem).ThenInclude(td => td!.TbChiTietTheoDoiSauTiem)
            .Where(t => t.ThoiDiemTiem >= start && t.ThoiDiemTiem < end &&
                        (facilityFilter == null || t.MaLoCoSoNavigation.MaCoSo == facilityFilter))
            .ToListAsync();

        var monitorings = await _db.TbHoSoTheoDoiSauTiem
            .AsNoTracking()
            .Include(td => td.MaPhongTheoDoiNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Where(td => td.ThoiDiemBatDau >= start && td.ThoiDiemBatDau < end &&
                         (facilityFilter == null || td.MaPhongTheoDoiNavigation.MaCoSo == facilityFilter))
            .ToListAsync();

        var reactions = await _db.TbChiTietTheoDoiSauTiem
            .AsNoTracking()
            .Include(d => d.MaCoSoChuyenVienNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaPhongTheoDoiNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation)
            .Where(d => d.ThoiDiemDanhGia >= start && d.ThoiDiemDanhGia < end &&
                        d.TinhTrang == PostReactionStatuses.Abnormal &&
                        (facilityFilter == null || d.MaHoSoTheoDoiNavigation.MaPhongTheoDoiNavigation.MaCoSo == facilityFilter))
            .OrderByDescending(d => d.ThoiDiemDanhGia)
            .ToListAsync();

        var certCount = await _db.TbGiayChungNhanTiemChung
            .AsNoTracking()
            .Where(g => g.NgayCap >= start && g.NgayCap < end &&
                        g.TrangThai == CertificateStatuses.Active &&
                        (facilityFilter == null || g.MaThucHienTiemNavigation.MaLoCoSoNavigation.MaCoSo == facilityFilter))
            .CountAsync();

        var facilityIds = screenings.Select(s => s.MaHoSoTiemChungNavigation.MaPhongKhamNavigation.MaCoSo)
            .Union(injections.Select(i => i.MaLoCoSoNavigation.MaCoSo))
            .Union(reactions.Select(r => r.MaHoSoTheoDoiNavigation.MaPhongTheoDoiNavigation.MaCoSo))
            .Distinct()
            .ToList();

        var facilityNames = await _db.TbCoSoYte
            .AsNoTracking()
            .Where(c => facilityIds.Contains(c.MaCoSo))
            .ToDictionaryAsync(c => c.MaCoSo, c => c.TenCoSo);

        var byFacility = facilityIds.Select(fid => new ClinicalReportByFacilityDto
        {
            MaCoSo = fid,
            TenCoSo = facilityNames.GetValueOrDefault(fid, fid),
            SoLuotSangLoc = screenings.Count(s => s.MaHoSoTiemChungNavigation.MaPhongKhamNavigation.MaCoSo == fid),
            SoMuiTiem = injections.Count(i => i.MaLoCoSoNavigation.MaCoSo == fid),
            SoPhanUngBatThuong = reactions.Count(r => r.MaHoSoTheoDoiNavigation.MaPhongTheoDoiNavigation.MaCoSo == fid),
            SoChuyenVien = monitorings.Count(m => m.MaPhongTheoDoiNavigation.MaCoSo == fid && m.TrangThai == VaccinationRecordStatuses.Transferred)
        }).OrderByDescending(x => x.SoMuiTiem).ToList();

        var byVaccine = injections
            .GroupBy(i => new
            {
                i.MaChiDinhNavigation.MaVacXin,
                i.MaChiDinhNavigation.MaVacXinNavigation.TenVacXin,
                i.MaChiDinhNavigation.MaVacXinNavigation.NhomChuongTrinh
            })
            .Select(g => new ClinicalReportByVaccineDto
            {
                MaVacXin = g.Key.MaVacXin,
                TenVacXin = g.Key.TenVacXin,
                NhomChuongTrinh = g.Key.NhomChuongTrinh,
                SoMuiDaTiem = g.Count(),
                SoPhanUngLienQuan = g.Count(i =>
                    i.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.TbHoSoTheoDoiSauTiem?
                        .TbChiTietTheoDoiSauTiem.Any(d => d.TinhTrang == PostReactionStatuses.Abnormal) == true)
            })
            .OrderByDescending(x => x.SoMuiDaTiem)
            .ToList();

        return new ClinicalReportDto
        {
            TuNgay = fromDate,
            DenNgay = toDate,
            MaCoSo = facilityFilter,
            TongLuotSangLoc = screenings.Count,
            SoCaDuDieuKien = screenings.Count(s => s.KetLuan == ScreeningConclusions.Eligible),
            SoCaHoanTiem = screenings.Count(s => s.KetLuan == ScreeningConclusions.Deferred),
            SoCaChongChiDinh = screenings.Count(s => s.KetLuan == ScreeningConclusions.Contraindicated),
            TongMuiDaTiem = injections.Count,
            TongHoSoTheoDoi = monitorings.Count,
            SoCaHoanTatTheoDoi = monitorings.Count(m => m.TrangThai == VaccinationRecordStatuses.MonitoringCompleted),
            SoCaPhanUngSauTiem = reactions.Select(r => r.MaHoSoTheoDoi).Distinct().Count(),
            SoCaChuyenVien = monitorings.Count(m => m.TrangThai == VaccinationRecordStatuses.Transferred),
            TongGiayChungNhan = certCount,
            TheoCoSo = byFacility,
            TheoVacXin = byVaccine,
            ChiTietPhanUng = reactions.Select(r => new ClinicalReportReactionDto
            {
                MaDanhGia = r.MaDanhGia,
                ThoiDiemDanhGia = r.ThoiDiemDanhGia,
                TenTre = r.MaHoSoTheoDoiNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.HoTen,
                TenCoSo = r.MaHoSoTheoDoiNavigation.MaPhongTheoDoiNavigation.MaCoSoNavigation.TenCoSo,
                MucDoPhanUng = r.MucDoPhanUng ?? "Bất thường",
                DauHieuToanThan = r.DauHieuToanThan,
                BienPhapXuTri = r.BienPhapXuTri,
                TenCoSoChuyenVien = r.MaCoSoChuyenVienNavigation?.TenCoSo
            }).ToList()
        };
    }

    private static MonitoringQueueItemDto MapQueueItem(TbHoSoTheoDoiSauTiem td, DateTime now)
    {
        var hstc = td.MaHoSoTiemChungNavigation;
        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;
        var targetEnd = td.ThoiDiemBatDau.AddMinutes(ClinicalDefaults.MinimumMonitoringMinutes);
        var minsLeft = (int)Math.Max(0, Math.Ceiling((targetEnd - now).TotalMinutes));
        var latestEval = td.TbChiTietTheoDoiSauTiem.OrderByDescending(d => d.ThoiDiemDanhGia).FirstOrDefault();

        return new MonitoringQueueItemDto
        {
            MaHoSoTheoDoi = td.MaHoSoTheoDoi,
            MaHoSoTiemChung = td.MaHoSoTiemChung,
            MaPhongTheoDoi = td.MaPhongTheoDoi,
            TenPhongTheoDoi = td.MaPhongTheoDoiNavigation.TenPhong,
            MaCoSo = td.MaPhongTheoDoiNavigation.MaCoSo,
            TenCoSo = td.MaPhongTheoDoiNavigation.MaCoSoNavigation.TenCoSo,
            MaHoSoTre = tre.MaHoSoTre,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            TienSuDiUng = tre.TienSuDiUng,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            ThoiDiemBatDau = td.ThoiDiemBatDau,
            ThoiDiemKetThuc = td.ThoiDiemKetThuc,
            ThoiDiemDu30Phut = targetEnd,
            SoPhutConLai = minsLeft,
            DaDuThoiGianToiThieu = now >= targetEnd,
            TrangThai = td.TrangThai,
            LanDanhGiaGanNhat = latestEval?.ThoiDiemDanhGia,
            TinhTrangGanNhat = latestEval?.TinhTrang,
            MucDoPhanUngGanNhat = latestEval?.MucDoPhanUng,
            SoMuiDaTiem = hstc.TbPhieuSangLoc?.TbChiTietChiDinh.Count(c => c.TrangThai == PrescriptionItemStatuses.Injected) ?? 0,
            CoTheCapGiayChungNhan = td.TrangThai == VaccinationRecordStatuses.MonitoringCompleted
        };
    }
}
