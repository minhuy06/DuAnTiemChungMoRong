namespace WebsiteTCMR.Shared.DTOs.Clinical;

public class ParentChildSummaryDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateOnly NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? MaDinhDanh { get; set; }
    public string? TienSuDiUng { get; set; }
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public int TongSoMuiDaTiem { get; set; }
}

public class ImmunizationHistoryFilterDto
{
    public string? MaHoSoTre { get; set; }
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? MaVacXin { get; set; }
}

public class ImmunizationHistoryItemDto
{
    public string MaThucHienTiem { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public DateTime ThoiDiemTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string TrangThaiTheoDoi { get; set; } = string.Empty;
    public string? SoGcn { get; set; }
    public string? QrDinhDanh { get; set; }
    public string? TrangThaiGcn { get; set; }
    public DateOnly? NgayHenTiep { get; set; }
    public string? VacXinHenTiem { get; set; }
}

public class ImmunizationHistoryDetailDto
{
    public string MaThucHienTiem { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string? GioiTinhTre { get; set; }
    public string? MaDinhDanhTre { get; set; }
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public decimal LieuLuong { get; set; }
    public string DonVi { get; set; } = string.Empty;
    public string DuongTiem { get; set; } = string.Empty;
    public string ViTriTiem { get; set; } = string.Empty;
    public DateTime ThoiDiemTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public DateOnly HsdLo { get; set; }
    public string TenCoSo { get; set; } = string.Empty;
    public string? DiaChiCoSo { get; set; }
    public string TenBacSiKham { get; set; } = string.Empty;
    public string TenBacSiTiem { get; set; } = string.Empty;
    public string KetQuaSangLoc { get; set; } = string.Empty;
    public decimal? NhietDoSangLoc { get; set; }
    public decimal? CanNangSangLoc { get; set; }
    public string KetQuaTheoDoiSauTiem { get; set; } = string.Empty;
    public string? PhanUngSauTiem { get; set; }
    public string? SoGcn { get; set; }
    public int? PhienBanGcn { get; set; }
    public string? QrDinhDanh { get; set; }
    public string? QrDataUri { get; set; }
    public DateTime? NgayCapGcn { get; set; }
    public string? TrangThaiGcn { get; set; }
    public string? VacXinHenTiem { get; set; }
    public DateOnly? NgayHenTiep { get; set; }
}

public class QrCertificateVerifyDto
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public string SoGcn { get; set; } = string.Empty;
    public int PhienBan { get; set; }
    public string? SoGcnThayThe { get; set; }
    public string QrDinhDanh { get; set; } = string.Empty;
    public string QrDataUri { get; set; } = string.Empty;
    public string TrangThaiGcn { get; set; } = string.Empty;
    public DateTime NgayCap { get; set; }
    public string TenTre { get; set; } = string.Empty;
    public DateOnly NgaySinhTre { get; set; }
    public string TenVacXin { get; set; } = string.Empty;
    public int ThuTuMuiTiem { get; set; }
    public string SoLoVacXin { get; set; } = string.Empty;
    public DateTime ThoiDiemTiem { get; set; }
    public string TenCoSo { get; set; } = string.Empty;
    public string TenBacSiTiem { get; set; } = string.Empty;
    public string TenBacSiKySo { get; set; } = string.Empty;
    public string TenDieuDuongIn { get; set; } = string.Empty;
    public string? VacXinHenTiem { get; set; }
    public DateOnly? NgayHenTiep { get; set; }
}
