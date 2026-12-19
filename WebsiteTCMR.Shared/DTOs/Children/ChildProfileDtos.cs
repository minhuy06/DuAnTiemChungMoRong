namespace WebsiteTCMR.Shared.DTOs.Children;

public class ChildProfileDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string MaKhachHang { get; set; } = string.Empty;
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public string? MaDinhDanh { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateOnly NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? TienSuDiUng { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public DateTime NgayTao { get; set; }
}

public class CreateChildProfileDto
{
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = string.Empty;
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public string? MaDinhDanh { get; set; }
    public string? TienSuDiUng { get; set; }
}

public class UpdateChildProfileDto
{
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = string.Empty;
    public string QuanHeVoiTre { get; set; } = string.Empty;
    public string? MaDinhDanh { get; set; }
    public string? TienSuDiUng { get; set; }
}
