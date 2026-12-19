namespace WebsiteTCMR.Shared.DTOs.Children;

public class ChildVerificationQueueItemDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string HoTenTre { get; set; } = string.Empty;
    public DateOnly NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public string? MaDinhDanhTre { get; set; }
    public string? TienSuDiUng { get; set; }
    public DateTime NgayTao { get; set; }
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string SoCccdPhuHuynh { get; set; } = string.Empty;
    public string SdtPhuHuynh { get; set; } = string.Empty;
}
