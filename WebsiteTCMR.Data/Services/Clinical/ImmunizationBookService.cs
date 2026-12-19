using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Utilities;

namespace WebsiteTCMR.Data.Services.Clinical;

public class ImmunizationBookService : IImmunizationBookService
{
    private readonly AppDbContext _db;

    public ImmunizationBookService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<List<ParentChildSummaryDto>>> GetMyChildrenAsync(string maTk)
    {
        var parent = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTk);

        if (parent == null)
            return ServiceResult<List<ParentChildSummaryDto>>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var children = await _db.TbHoSoTre
            .AsNoTracking()
            .Where(t => t.MaKhachHang == parent.MaKhachHang)
            .OrderBy(t => t.HoTen)
            .ToListAsync();

        var childIds = children.Select(c => c.MaHoSoTre).ToList();
        var counts = await _db.TbThucHienTiem
            .AsNoTracking()
            .Where(t => childIds.Contains(t.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre))
            .GroupBy(t => t.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre)
            .Select(g => new { MaHoSoTre = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.MaHoSoTre, x => x.Count);

        var result = children.Select(c => new ParentChildSummaryDto
        {
            MaHoSoTre = c.MaHoSoTre,
            HoTen = c.HoTen,
            NgaySinh = c.NgaySinh,
            GioiTinh = c.GioiTinh,
            MaDinhDanh = c.MaDinhDanh,
            TienSuDiUng = c.TienSuDiUng,
            QuanHeVoiTre = c.QuanHeVoiTre,
            TongSoMuiDaTiem = counts.GetValueOrDefault(c.MaHoSoTre, 0)
        }).ToList();

        return ServiceResult<List<ParentChildSummaryDto>>.Ok(result);
    }

    public async Task<List<VaccineOptionDto>> GetVaccinesForFilterAsync() =>
        await _db.TbDanhMucVacXin
            .AsNoTracking()
            .OrderBy(v => v.TenVacXin)
            .Select(v => new VaccineOptionDto
            {
                MaVacXin = v.MaVacXin,
                TenVacXin = v.TenVacXin,
                NhomChuongTrinh = v.NhomChuongTrinh,
                ViTriTiem = v.ViTriTiem,
                SoMuiCoBan = v.SoMuiCoBan,
                DonGia = v.DonGia
            })
            .ToListAsync();

    public async Task<ServiceResult<List<ImmunizationHistoryItemDto>>> GetHistoryAsync(string maTk, ImmunizationHistoryFilterDto filter)
    {
        if (filter.TuNgay.HasValue && filter.DenNgay.HasValue && filter.TuNgay.Value > filter.DenNgay.Value)
            return ServiceResult<List<ImmunizationHistoryItemDto>>.BadRequest("Ngày bắt đầu không được sau ngày kết thúc.");

        var parent = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTk);

        if (parent == null)
            return ServiceResult<List<ImmunizationHistoryItemDto>>.Unauthorized("Không xác định được tài khoản phụ huynh.");

        if (!string.IsNullOrWhiteSpace(filter.MaHoSoTre))
        {
            var ownsChild = await _db.TbHoSoTre.AsNoTracking().AnyAsync(c =>
                c.MaHoSoTre == filter.MaHoSoTre.Trim() &&
                c.MaKhachHang == parent.MaKhachHang);
            if (!ownsChild)
                return ServiceResult<List<ImmunizationHistoryItemDto>>.Forbidden("Bạn không có quyền truy cập lịch sử tiêm chủng của trẻ này.");
        }

        var query = _db.TbThucHienTiem
            .AsNoTracking()
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbHoSoTheoDoiSauTiem)
            .Include(t => t.TbGiayChungNhanTiemChung)
            .Where(t => t.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHang == parent.MaKhachHang);

        if (!string.IsNullOrWhiteSpace(filter.MaHoSoTre))
            query = query.Where(t => t.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre == filter.MaHoSoTre.Trim());

        if (!string.IsNullOrWhiteSpace(filter.MaVacXin))
            query = query.Where(t => t.MaChiDinhNavigation.MaVacXin == filter.MaVacXin.Trim());

        if (filter.TuNgay.HasValue)
        {
            var start = filter.TuNgay.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(t => t.ThoiDiemTiem >= start);
        }

        if (filter.DenNgay.HasValue)
        {
            var end = filter.DenNgay.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(t => t.ThoiDiemTiem < end);
        }

        var list = await query
            .OrderByDescending(t => t.ThoiDiemTiem)
            .Take(200)
            .ToListAsync();

        var items = list.Select(t =>
        {
            var chiDinh = t.MaChiDinhNavigation;
            var hstc = chiDinh.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation;
            var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
            var td = hstc.TbHoSoTheoDoiSauTiem;
            var cert = t.TbGiayChungNhanTiemChung
                .OrderByDescending(g => g.TrangThai == CertificateStatuses.Active)
                .ThenByDescending(g => g.PhienBan)
                .FirstOrDefault();

            return new ImmunizationHistoryItemDto
            {
                MaThucHienTiem = t.MaThucHienTiem,
                MaHoSoTiemChung = hstc.MaHoSoTiemChung,
                MaHoSoTre = tre.MaHoSoTre,
                TenTre = tre.HoTen,
                MaVacXin = chiDinh.MaVacXin,
                TenVacXin = chiDinh.MaVacXinNavigation.TenVacXin,
                ThuTuMuiTiem = chiDinh.ThuTuMuiTiem,
                ThoiDiemTiem = t.ThoiDiemTiem,
                SoLoVacXin = t.MaLoCoSoNavigation.SoLoVacXin,
                TenCoSo = t.MaLoCoSoNavigation.MaCoSoNavigation.TenCoSo,
                TrangThaiTheoDoi = td?.TrangThai ?? ClinicalDefaults.NotUpdatedText,
                SoGcn = cert?.SoGcn,
                QrDinhDanh = cert?.QrdinhDanh,
                TrangThaiGcn = cert?.TrangThai,
                NgayHenTiep = cert?.NgayHenTiep,
                VacXinHenTiem = cert?.VacXinHenTiem
            };
        }).ToList();

        return ServiceResult<List<ImmunizationHistoryItemDto>>.Ok(items);
    }

    public async Task<ServiceResult<ImmunizationHistoryDetailDto>> GetHistoryDetailAsync(string maTk, string maThucHienTiem)
    {
        if (string.IsNullOrWhiteSpace(maThucHienTiem))
            return ServiceResult<ImmunizationHistoryDetailDto>.BadRequest("Thiếu mã mũi tiêm.");

        var parent = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaTaiKhoan == maTk);

        if (parent == null)
            return ServiceResult<ImmunizationHistoryDetailDto>.Unauthorized("Không xác định được tài khoản phụ huynh.");

        var tht = await _db.TbThucHienTiem
            .AsNoTracking()
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.SoLoVacXinNavigation)
            .Include(t => t.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbHoSoTheoDoiSauTiem).ThenInclude(td => td!.TbChiTietTheoDoiSauTiem)
            .Include(t => t.TbGiayChungNhanTiemChung)
            .FirstOrDefaultAsync(t => t.MaThucHienTiem == maThucHienTiem.Trim());

        if (tht == null)
            return ServiceResult<ImmunizationHistoryDetailDto>.NotFound("Bản ghi mũi tiêm không còn tồn tại.");

        var chiDinh = tht.MaChiDinhNavigation;
        var psl = chiDinh.MaPhieuSangLocNavigation;
        var hstc = psl.MaHoSoTiemChungNavigation;
        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;

        if (tre.MaKhachHang != parent.MaKhachHang)
            return ServiceResult<ImmunizationHistoryDetailDto>.Forbidden("Bạn không có quyền xem thông tin mũi tiêm này.");

        var td = hstc.TbHoSoTheoDoiSauTiem;
        var latestEval = td?.TbChiTietTheoDoiSauTiem
            .OrderByDescending(d => d.ThoiDiemDanhGia)
            .FirstOrDefault();

        var cert = tht.TbGiayChungNhanTiemChung
            .OrderByDescending(g => g.TrangThai == CertificateStatuses.Active)
            .ThenByDescending(g => g.PhienBan)
            .FirstOrDefault();

        var phanUngText = latestEval == null
            ? ClinicalDefaults.NotUpdatedText
            : latestEval.TinhTrang == PostReactionStatuses.Abnormal
                ? $"{latestEval.TinhTrang} ({latestEval.MucDoPhanUng ?? "Không rõ mức độ"}): {latestEval.DauHieuToanThan ?? latestEval.DauHieuViTriTiem ?? "Đang theo dõi"}"
                : $"{latestEval.TinhTrang} — {latestEval.DauHieuToanThan ?? "Ổn định"}";

        var detail = new ImmunizationHistoryDetailDto
        {
            MaThucHienTiem = tht.MaThucHienTiem,
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            MaHoSoTre = tre.MaHoSoTre,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            MaDinhDanhTre = tre.MaDinhDanh,
            TenPhuHuynh = parent.HoTen,
            MaVacXin = chiDinh.MaVacXin,
            TenVacXin = chiDinh.MaVacXinNavigation.TenVacXin,
            NhomChuongTrinh = chiDinh.MaVacXinNavigation.NhomChuongTrinh,
            ThuTuMuiTiem = chiDinh.ThuTuMuiTiem,
            LieuLuong = chiDinh.LieuLuongChiDinh,
            DonVi = chiDinh.DonViChiDinh,
            DuongTiem = chiDinh.DuongTiemChiDinh,
            ViTriTiem = tht.ViTriTiem,
            ThoiDiemTiem = tht.ThoiDiemTiem,
            SoLoVacXin = tht.MaLoCoSoNavigation.SoLoVacXin,
            HsdLo = tht.MaLoCoSoNavigation.SoLoVacXinNavigation.Hsd,
            TenCoSo = tht.MaLoCoSoNavigation.MaCoSoNavigation.TenCoSo,
            DiaChiCoSo = tht.MaLoCoSoNavigation.MaCoSoNavigation.DiaChi,
            TenBacSiKham = psl.MaBacSiNavigation?.MaTaiKhoanNavigation?.HoTen ?? ClinicalDefaults.NotUpdatedText,
            TenBacSiTiem = tht.MaBacSiTiemNavigation?.MaTaiKhoanNavigation?.HoTen ?? ClinicalDefaults.NotUpdatedText,
            KetQuaSangLoc = psl.KetLuan ?? ClinicalDefaults.NotUpdatedText,
            NhietDoSangLoc = psl.NhietDo,
            CanNangSangLoc = psl.CanNang,
            KetQuaTheoDoiSauTiem = td?.TrangThai ?? ClinicalDefaults.NotUpdatedText,
            PhanUngSauTiem = phanUngText,
            SoGcn = cert?.SoGcn,
            PhienBanGcn = cert?.PhienBan,
            QrDinhDanh = cert?.QrdinhDanh,
            QrDataUri = cert != null ? QrCodeHelper.GeneratePngDataUri(cert.QrdinhDanh) : null,
            NgayCapGcn = cert?.NgayCap,
            TrangThaiGcn = cert?.TrangThai,
            VacXinHenTiem = cert?.VacXinHenTiem,
            NgayHenTiep = cert?.NgayHenTiep
        };

        return ServiceResult<ImmunizationHistoryDetailDto>.Ok(detail);
    }

    public async Task<ServiceResult<QrCertificateVerifyDto>> VerifyCertificateByQrAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return ServiceResult<QrCertificateVerifyDto>.BadRequest("Vui lòng nhập mã QR định danh hoặc số giấy chứng nhận.");

        var normalized = code.Trim();

        var cert = await _db.TbGiayChungNhanTiemChung
            .AsNoTracking()
            .Include(g => g.MaDieuDuongInNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(g => g.MaBacSiKySoNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(g => g.MaThucHienTiemNavigation).ThenInclude(t => t.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(g => g.MaThucHienTiemNavigation).ThenInclude(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(g => g.MaThucHienTiemNavigation).ThenInclude(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(g => g.MaThucHienTiemNavigation).ThenInclude(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation)
            .FirstOrDefaultAsync(g => g.QrdinhDanh == normalized || g.SoGcn == normalized);

        if (cert == null)
            return ServiceResult<QrCertificateVerifyDto>.NotFound("Không tìm thấy giấy chứng nhận tương ứng với mã đã nhập.");

        var tht = cert.MaThucHienTiemNavigation;
        var chiDinh = tht.MaChiDinhNavigation;
        var tre = chiDinh.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTreNavigation;
        var isValid = cert.TrangThai == CertificateStatuses.Active;

        var msg = cert.TrangThai switch
        {
            CertificateStatuses.Active => "Giấy chứng nhận hợp lệ và đang có hiệu lực.",
            CertificateStatuses.Replaced => "Giấy chứng nhận này đã được thay thế bởi phiên bản cập nhật mới hơn.",
            CertificateStatuses.Revoked => "Giấy chứng nhận này đã bị thu hồi.",
            _ => $"Trạng thái chứng nhận: {cert.TrangThai}."
        };

        return ServiceResult<QrCertificateVerifyDto>.Ok(new QrCertificateVerifyDto
        {
            IsValid = isValid,
            Message = msg,
            SoGcn = cert.SoGcn,
            PhienBan = cert.PhienBan,
            SoGcnThayThe = cert.SoGcnthayThe,
            QrDinhDanh = cert.QrdinhDanh,
            QrDataUri = QrCodeHelper.GeneratePngDataUri(cert.QrdinhDanh),
            TrangThaiGcn = cert.TrangThai,
            NgayCap = cert.NgayCap,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            TenVacXin = chiDinh.MaVacXinNavigation.TenVacXin,
            ThuTuMuiTiem = chiDinh.ThuTuMuiTiem,
            SoLoVacXin = tht.MaLoCoSoNavigation.SoLoVacXin,
            ThoiDiemTiem = tht.ThoiDiemTiem,
            TenCoSo = tht.MaLoCoSoNavigation.MaCoSoNavigation.TenCoSo,
            TenBacSiTiem = tht.MaBacSiTiemNavigation.MaTaiKhoanNavigation.HoTen,
            TenBacSiKySo = cert.MaBacSiKySoNavigation.MaTaiKhoanNavigation.HoTen,
            TenDieuDuongIn = cert.MaDieuDuongInNavigation.MaTaiKhoanNavigation.HoTen,
            VacXinHenTiem = cert.VacXinHenTiem,
            NgayHenTiep = cert.NgayHenTiep
        });
    }
}
