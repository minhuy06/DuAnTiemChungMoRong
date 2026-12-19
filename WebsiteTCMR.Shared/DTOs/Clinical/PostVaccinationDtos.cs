using System.ComponentModel.DataAnnotations;

namespace WebsiteTCMR.Shared.DTOs.Clinical;

public class MonitoringQueueItemDto
{
    public string MaHoSoTheoDoi { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaPhongTheoDoi { get; set; } = string.Empty;
    public string TenPhongTheoDoi { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public DateTime ThoiDiemBatDau { get; set; }
    public DateTime? ThoiDiemKetThuc { get; set; }
    public DateTime ThoiDiemDu30Phut { get; set; }
    public int SoPhutConLai { get; set; }
    public bool DaDuThoiGianToiThieu { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public DateTime? LanDanhGiaGanNhat { get; set; }
    public string? TinhTrangGanNhat { get; set; }
    public string? MucDoPhanUngGanNhat { get; set; }
    public int SoMuiDaTiem { get; set; }
    public bool CoTheCapGiayChungNhan { get; set; }
}

public class InjectionCertificateSummaryDto
{
    public string MaThucHienTiem { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public string ViTriTiem { get; set; } = string.Empty;
    public DateTime ThoiDiemTiem { get; set; }
    public string TenBacSiTiem { get; set; } = string.Empty;
    public int PhienBanMuiTiem { get; set; }
    public string? SoGcnHieuLuc { get; set; }
    public int? PhienBanGcn { get; set; }
    public string? QrDinhDanh { get; set; }
    public int SoLanIn { get; set; }
    public string? TrangThaiGcn { get; set; }
}

public class MonitoringEvaluationItemDto
{
    public string MaDanhGia { get; set; } = string.Empty;
    public DateTime ThoiDiemDanhGia { get; set; }
    public decimal NhietDoSauTiem { get; set; }
    public string TinhTrang { get; set; } = string.Empty;
    public string? DauHieuViTriTiem { get; set; }
    public string? DauHieuToanThan { get; set; }
    public string? MucDoPhanUng { get; set; }
    public string? BienPhapXuTri { get; set; }
    public string? MaCoSoChuyenVien { get; set; }
    public string? TenCoSoChuyenVien { get; set; }
    public DateTime? ThoiDiemChuyenVien { get; set; }
    public string? GhiChu { get; set; }
    public string TenDieuDuong { get; set; } = string.Empty;
}

public class MonitoringDetailDto
{
    public MonitoringQueueItemDto ThongTin { get; set; } = new();
    public List<InjectionCertificateSummaryDto> MuiDaTiem { get; set; } = [];
    public List<MonitoringEvaluationItemDto> LichSuDanhGia { get; set; } = [];
}

public class SaveMonitoringEvaluationDto
{
    [Required]
    public string MaHoSoTheoDoi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn thời điểm đánh giá.")]
    public DateTime ThoiDiemDanhGia { get; set; } = DateTime.Now;

    [Range(34.0, 43.0, ErrorMessage = "Nhiệt độ sau tiêm phải nằm trong khoảng 34.0 - 43.0 °C.")]
    public decimal NhietDoSauTiem { get; set; } = 36.6m;

    [Required(ErrorMessage = "Vui lòng chọn tình trạng trẻ.")]
    public string TinhTrang { get; set; } = "Bình thường";

    [StringLength(200)]
    public string? DauHieuViTriTiem { get; set; }

    [StringLength(200)]
    public string? DauHieuToanThan { get; set; }

    [StringLength(50)]
    public string? MucDoPhanUng { get; set; }

    [StringLength(500)]
    public string? BienPhapXuTri { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public bool KetThucTheoDoi { get; set; }
}

public class CreateEmergencyTransferReportDto
{
    [Required]
    public string MaHoSoTheoDoi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập thời điểm phát hiện phản ứng.")]
    public DateTime ThoiDiemDanhGia { get; set; } = DateTime.Now;

    [Range(34.0, 43.0, ErrorMessage = "Nhiệt độ phải nằm trong khoảng 34.0 - 43.0 °C.")]
    public decimal NhietDoSauTiem { get; set; } = 38.0m;

    [StringLength(200)]
    public string? DauHieuViTriTiem { get; set; }

    [Required(ErrorMessage = "Vui lòng mô tả triệu chứng toàn thân.")]
    [StringLength(200)]
    public string DauHieuToanThan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn mức độ phản ứng.")]
    public string MucDoPhanUng { get; set; } = "Nhẹ";

    [Required(ErrorMessage = "Vui lòng ghi rõ biện pháp sơ cứu / xử trí.")]
    [StringLength(500)]
    public string BienPhapXuTri { get; set; } = string.Empty;

    public bool ChuyenVien { get; set; }

    public string? MaCoSoChuyenVien { get; set; }

    public DateTime? ThoiDiemChuyenVien { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class EmergencyReportPrintDto
{
    public string MaDanhGia { get; set; } = string.Empty;
    public string MaHoSoTheoDoi { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string? DiaChiCoSo { get; set; }
    public string TenPhongTheoDoi { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public DateTime ThoiDiemDanhGia { get; set; }
    public decimal NhietDoSauTiem { get; set; }
    public string? DauHieuViTriTiem { get; set; }
    public string? DauHieuToanThan { get; set; }
    public string? MucDoPhanUng { get; set; }
    public string? BienPhapXuTri { get; set; }
    public string? TenCoSoChuyenVien { get; set; }
    public DateTime? ThoiDiemChuyenVien { get; set; }
    public string? GhiChu { get; set; }
    public string TenDieuDuong { get; set; } = string.Empty;
    public string TrangThaiHoSo { get; set; } = string.Empty;
    public List<InjectionCertificateSummaryDto> MuiDaTiem { get; set; } = [];
}

public class CertificatePrintDto
{
    public string SoGcn { get; set; } = string.Empty;
    public string? SoGcnThayThe { get; set; }
    public int PhienBan { get; set; }
    public string QrDinhDanh { get; set; } = string.Empty;
    public string QrDataUri { get; set; } = string.Empty;
    public string QrSvgMarkup { get; set; } = string.Empty;
    public DateTime NgayCap { get; set; }
    public int SoLanIn { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string MaThucHienTiem { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string? MaDinhDanhTre { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public string? DiaChi { get; set; }
    public string TenCoSo { get; set; } = string.Empty;
    public string? DiaChiCoSo { get; set; }
    public string TenVacXin { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public decimal LieuLuong { get; set; }
    public string DonVi { get; set; } = string.Empty;
    public string DuongTiem { get; set; } = string.Empty;
    public string ViTriTiem { get; set; } = string.Empty;
    public DateTime ThoiDiemTiem { get; set; }
    public string TenBacSiKham { get; set; } = string.Empty;
    public string TenBacSiTiem { get; set; } = string.Empty;
    public string TenBacSiKySo { get; set; } = string.Empty;
    public string TenDieuDuongIn { get; set; } = string.Empty;
    public string? VacXinHenTiem { get; set; }
    public DateOnly? NgayHenTiep { get; set; }
    public string TrangThaiTheoDoi { get; set; } = string.Empty;
}

public class IssueCertificateRequestDto
{
    [Required]
    public string MaThucHienTiem { get; set; } = string.Empty;

    [StringLength(150)]
    public string? VacXinHenTiem { get; set; }

    public DateOnly? NgayHenTiep { get; set; }

    public bool IncrementPrintCount { get; set; } = true;
}

public class ClinicalReportFilterDto
{
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? MaCoSo { get; set; }
}

public class ClinicalReportDto
{
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public string? MaCoSo { get; set; }
    public int TongLuotSangLoc { get; set; }
    public int SoCaDuDieuKien { get; set; }
    public int SoCaHoanTiem { get; set; }
    public int SoCaChongChiDinh { get; set; }
    public int TongMuiDaTiem { get; set; }
    public int TongHoSoTheoDoi { get; set; }
    public int SoCaHoanTatTheoDoi { get; set; }
    public int SoCaPhanUngSauTiem { get; set; }
    public int SoCaChuyenVien { get; set; }
    public int TongGiayChungNhan { get; set; }
    public List<ClinicalReportByFacilityDto> TheoCoSo { get; set; } = [];
    public List<ClinicalReportByVaccineDto> TheoVacXin { get; set; } = [];
    public List<ClinicalReportReactionDto> ChiTietPhanUng { get; set; } = [];
}

public class ClinicalReportByFacilityDto
{
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public int SoLuotSangLoc { get; set; }
    public int SoMuiTiem { get; set; }
    public int SoPhanUngBatThuong { get; set; }
    public int SoChuyenVien { get; set; }
}

public class ClinicalReportByVaccineDto
{
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public int SoMuiDaTiem { get; set; }
    public int SoPhanUngLienQuan { get; set; }
}

public class ClinicalReportReactionDto
{
    public string MaDanhGia { get; set; } = string.Empty;
    public DateTime ThoiDiemDanhGia { get; set; }
    public string TenTre { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string MucDoPhanUng { get; set; } = string.Empty;
    public string? DauHieuToanThan { get; set; }
    public string? BienPhapXuTri { get; set; }
    public string? TenCoSoChuyenVien { get; set; }
}
