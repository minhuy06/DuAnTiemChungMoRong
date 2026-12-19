using System.ComponentModel.DataAnnotations;
using WebsiteTCMR.Shared.Enums;

namespace WebsiteTCMR.Shared.DTOs.Clinical;

public class ScreeningQueueItemDto
{
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaLichHen { get; set; } = string.Empty;
    public int SoThuTu { get; set; }
    public DateTime ThoiDiemTiepNhan { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public string MaVacXinDangKy { get; set; } = string.Empty;
    public string TenVacXinDangKy { get; set; } = string.Empty;
    public string MaPhongKham { get; set; } = string.Empty;
    public string TenPhongKham { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
    public bool DaCoPhieuSangLoc { get; set; }
    public string? KetLuan { get; set; }
}

public class ChildClinicalHistoryDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string? MaDinhDanh { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateOnly NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public string? DiaChi { get; set; }
    public List<PastInjectionItemDto> MuiDaTiem { get; set; } = [];
    public List<PastScreeningItemDto> LichSuSangLoc { get; set; } = [];
    public List<PastReactionItemDto> PhanUngSauTiem { get; set; } = [];
}

public class PastInjectionItemDto
{
    public string MaThucHienTiem { get; set; } = string.Empty;
    public DateTime ThoiDiemTiem { get; set; }
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public string ViTriTiem { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string TenBacSiTiem { get; set; } = string.Empty;
    public string? SoGcn { get; set; }
}

public class PastScreeningItemDto
{
    public string MaPhieuSangLoc { get; set; } = string.Empty;
    public DateTime ThoiGianKham { get; set; }
    public decimal NhietDo { get; set; }
    public decimal CanNang { get; set; }
    public string TinhTrangHienTai { get; set; } = string.Empty;
    public string KetLuan { get; set; } = string.Empty;
    public string? LyDoKetLuan { get; set; }
    public string TenBacSi { get; set; } = string.Empty;
}

public class PastReactionItemDto
{
    public string MaDanhGia { get; set; } = string.Empty;
    public DateTime ThoiDiemDanhGia { get; set; }
    public decimal NhietDoSauTiem { get; set; }
    public string TinhTrang { get; set; } = string.Empty;
    public string? MucDoPhanUng { get; set; }
    public string? DauHieuToanThan { get; set; }
    public string? BienPhapXuTri { get; set; }
}

public class PrescriptionItemDto
{
    public string MaChiDinh { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int ThuTuMuiTiem { get; set; }
    public decimal LieuLuongChiDinh { get; set; }
    public string DonViChiDinh { get; set; } = "ml";
    public string DuongTiemChiDinh { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}

public class ScreeningDetailDto
{
    public ScreeningQueueItemDto HoSo { get; set; } = new();
    public ChildClinicalHistoryDto LichSuTre { get; set; } = new();
    public string? MaPhieuSangLoc { get; set; }
    public DateTime? ThoiGianKham { get; set; }
    public decimal? NhietDo { get; set; }
    public int? Mach { get; set; }
    public string? HuyetAp { get; set; }
    public int? NhipTho { get; set; }
    public decimal? CanNang { get; set; }
    public string? TinhTrangHienTai { get; set; }
    public string? KetLuan { get; set; }
    public string? LyDoKetLuan { get; set; }
    public string? MaPhongTiemTiepNhan { get; set; }
    public string? TenPhongTiemTiepNhan { get; set; }
    public string? MaCoSoChuyenTuyen { get; set; }
    public string? TenCoSoChuyenTuyen { get; set; }
    public DateOnly? NgayHenTiemLai { get; set; }
    public string? TrangThaiPhieu { get; set; }
    public string? TenBacSiKham { get; set; }
    public List<PrescriptionItemDto> ChiDinhs { get; set; } = [];
    public ScreeningRiskSuggestionDto? GoiYAi { get; set; }
}

public class CreatePrescriptionItemDto
{
    [Required(ErrorMessage = "Vui lòng chọn vắc-xin chỉ định.")]
    public string MaVacXin { get; set; } = string.Empty;

    [Range(1, 20, ErrorMessage = "Thứ tự mũi phải từ 1 trở lên.")]
    public int ThuTuMuiTiem { get; set; } = 1;

    [Range(0.01, 50, ErrorMessage = "Liều lượng phải lớn hơn 0.")]
    public decimal LieuLuongChiDinh { get; set; } = 0.5m;

    [Required(ErrorMessage = "Vui lòng nhập đơn vị.")]
    [StringLength(30)]
    public string DonViChiDinh { get; set; } = "ml";

    [Required(ErrorMessage = "Vui lòng nhập đường tiêm/uống.")]
    [StringLength(50)]
    public string DuongTiemChiDinh { get; set; } = "Tiêm bắp";

    [StringLength(300)]
    public string? GhiChu { get; set; }
}

public class SaveScreeningRequestDto
{
    [Required]
    public string MaHoSoTiemChung { get; set; } = string.Empty;

    [Range(34.0, 43.0, ErrorMessage = "Nhiệt độ phải nằm trong khoảng 34.0 - 43.0 °C.")]
    public decimal NhietDo { get; set; } = 36.6m;

    [Range(40, 250, ErrorMessage = "Mạch phải lớn hơn 0 (40 - 250 lần/phút).")]
    public int Mach { get; set; } = 110;

    [StringLength(20)]
    public string? HuyetAp { get; set; }

    [Range(10, 100, ErrorMessage = "Nhịp thở phải lớn hơn 0 (10 - 100 lần/phút).")]
    public int NhipTho { get; set; } = 28;

    [Range(0.5, 150, ErrorMessage = "Cân nặng phải lớn hơn 0.")]
    public decimal CanNang { get; set; } = 10.0m;

    [Required(ErrorMessage = "Vui lòng nhập đánh giá tình trạng hiện tại.")]
    [StringLength(500)]
    public string TinhTrangHienTai { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn kết luận khám sàng lọc.")]
    public string KetLuan { get; set; } = string.Empty;

    [StringLength(500)]
    public string? LyDoKetLuan { get; set; }

    public string? MaPhongTiemTiepNhan { get; set; }
    public string? MaCoSoChuyenTuyen { get; set; }
    public DateOnly? NgayHenTiemLai { get; set; }
    public string? MaKhungGioHenLai { get; set; }
    public string? MaVacXinHenLai { get; set; }
    public List<CreatePrescriptionItemDto> ChiDinhVacXins { get; set; } = [];
}

public class TransferToInjectionRoomDto
{
    [Required]
    public string MaHoSoTiemChung { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn phòng tiêm tiếp nhận.")]
    public string MaPhongTiemTiepNhan { get; set; } = string.Empty;
}

public class CreateDeferralAppointmentDto
{
    [Required]
    public string MaHoSoTiemChung { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lý do hoãn tiêm.")]
    [StringLength(500)]
    public string LyDoHoan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày hẹn tiêm lại.")]
    public DateOnly NgayHenTiemLai { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn vắc-xin hẹn lại.")]
    public string MaVacXinHenLai { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn khung giờ hẹn.")]
    public string MaKhungGio { get; set; } = string.Empty;
}

public class ScreeningRiskSuggestionDto
{
    public InjectionRiskLevel RiskLevel { get; set; }
    public string RiskLabel { get; set; } = string.Empty;
    public string SuggestedConclusion { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<string> Warnings { get; set; } = [];
    public bool IsFromMlModel { get; set; }
}

public class ScreeningPrintSlipDto
{
    public PrintFormType FormType { get; set; }
    public string TieuDePhieu { get; set; } = string.Empty;
    public string MaPhieuSangLoc { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public int SoThuTu { get; set; }
    public DateTime ThoiGianKham { get; set; }
    public string TenCoSo { get; set; } = string.Empty;
    public string? DiaChiCoSo { get; set; }
    public string TenPhongKham { get; set; } = string.Empty;
    public string? TenPhongTiemTiepNhan { get; set; }
    public string TenBacSiKham { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string? MaDinhDanhTre { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public decimal NhietDo { get; set; }
    public int Mach { get; set; }
    public string? HuyetAp { get; set; }
    public int NhipTho { get; set; }
    public decimal CanNang { get; set; }
    public string TinhTrangHienTai { get; set; } = string.Empty;
    public string KetLuan { get; set; } = string.Empty;
    public string? LyDoKetLuan { get; set; }
    public DateOnly? NgayHenTiemLai { get; set; }
    public string? TrangThaiThanhToan { get; set; }
    public List<PrescriptionItemDto> ChiDinhs { get; set; } = [];
}

public class VaccineOptionDto
{
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public string ViTriTiem { get; set; } = string.Empty;
    public int SoMuiCoBan { get; set; }
    public decimal DonGia { get; set; }
}

public class RoomOptionDto
{
    public string MaPhong { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string PhanLoaiPhong { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string DisplayName => $"{TenPhong} ({TenCoSo})";
}

public class FacilityOptionDto
{
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string LoaiCoSo { get; set; } = string.Empty;
    public string? DiaChi { get; set; }
}

public class TimeSlotOptionDto
{
    public string MaKhungGio { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
