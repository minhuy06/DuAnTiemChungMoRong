using System.ComponentModel.DataAnnotations;

namespace WebsiteTCMR.Shared.DTOs.Clinical;

public class InjectionQueueItemDto
{
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaPhieuSangLoc { get; set; } = string.Empty;
    public int SoThuTu { get; set; }
    public DateTime ThoiDiemTiepNhan { get; set; }
    public DateTime ThoiGianKham { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public string? MaPhongTiem { get; set; }
    public string? TenPhongTiem { get; set; }
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string TenBacSiKham { get; set; } = string.Empty;
    public int TongSoMuiChiDinh { get; set; }
    public int SoMuiDaTiem { get; set; }
    public string TomTatChiDinh { get; set; } = string.Empty;
}

public class PrescriptionExecutionItemDto
{
    public string MaChiDinh { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public decimal LieuLuongChiDinh { get; set; }
    public string DonViChiDinh { get; set; } = string.Empty;
    public string DuongTiemChiDinh { get; set; } = string.Empty;
    public string ViTriTiemMacDinh { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? MaThucHienTiem { get; set; }
    public string? MaLoCoSo { get; set; }
    public string? SoLoVacXin { get; set; }
    public DateTime? ThoiDiemTiem { get; set; }
    public string? ViTriTiemThucTe { get; set; }
    public string? TenBacSiTiem { get; set; }
    public int PhienBan { get; set; }
    public string? TrangThaiThucHien { get; set; }
    public List<AvailableBatchDto> LoKhaDung { get; set; } = [];
}

public class AvailableBatchDto
{
    public string MaLoCoSo { get; set; } = string.Empty;
    public string SoLoVacXin { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public DateOnly? NgaySanXuat { get; set; }
    public DateOnly Hsd { get; set; }
    public int SoLuongTon { get; set; }
    public string TrangThaiLo { get; set; } = string.Empty;
    public string TrangThaiLoCoSo { get; set; } = string.Empty;
    public bool IsNearExpiry { get; set; }
}

public class InjectionExecutionDetailDto
{
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaPhieuSangLoc { get; set; } = string.Empty;
    public int SoThuTu { get; set; }
    public string TrangThaiHoSo { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string? MaPhongTiem { get; set; }
    public string? TenPhongTiem { get; set; }
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
    public decimal NhietDo { get; set; }
    public decimal CanNang { get; set; }
    public string TinhTrangHienTai { get; set; } = string.Empty;
    public string KetLuanSangLoc { get; set; } = string.Empty;
    public string TenBacSiKham { get; set; } = string.Empty;
    public string TrangThaiThanhToan { get; set; } = string.Empty;
    public List<PrescriptionExecutionItemDto> ChiDinhs { get; set; } = [];
    public List<RoomOptionDto> PhongTheoDois { get; set; } = [];
}

public class ConfirmInjectionRequestDto
{
    [Required]
    public string MaChiDinh { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn lô vắc-xin thực tế.")]
    public string MaLoCoSo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập vị trí tiêm/uống.")]
    [StringLength(100)]
    public string ViTriTiem { get; set; } = string.Empty;

    public DateTime? ThoiDiemTiem { get; set; }

    public string? MaPhongTheoDoi { get; set; }
}

public class AdjustInjectionRequestDto
{
    [Required]
    public string MaThucHienTiem { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn lô vắc-xin.")]
    public string MaLoCoSo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập vị trí tiêm.")]
    [StringLength(100)]
    public string ViTriTiem { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng ghi rõ lý do điều chỉnh.")]
    [StringLength(300)]
    public string LyDoDieuChinh { get; set; } = string.Empty;

    public int PhienBanHienTai { get; set; }
}

public class FacilityInventoryItemDto
{
    public string MaLoCoSo { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public string SoLoVacXin { get; set; } = string.Empty;
    public DateOnly? NgaySanXuat { get; set; }
    public DateOnly Hsd { get; set; }
    public int SoLuongNhap { get; set; }
    public int SoLuongTon { get; set; }
    public string TrangThaiLo { get; set; } = string.Empty;
    public string TrangThaiLoCoSo { get; set; } = string.Empty;
    public string? LyDoNiemPhong { get; set; }
}
