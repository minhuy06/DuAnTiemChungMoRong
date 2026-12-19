namespace WebsiteTCMR.Shared.DTOs.Profile;

public class ParentProfileDto
{
    public string MaTK { get; set; } = string.Empty;
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateOnly? NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string SoCCCD { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? DiaChi { get; set; }
    public string TrangThaiVNeID { get; set; } = string.Empty;
}

public class UpdateParentProfileDto
{
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = string.Empty;
    public string SoCCCD { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? DiaChi { get; set; }
}

public class ChangePasswordDto
{
    public string MatKhauHienTai { get; set; } = string.Empty;
    public string MatKhauMoi { get; set; } = string.Empty;
    public string XacNhanMatKhauMoi { get; set; } = string.Empty;
}