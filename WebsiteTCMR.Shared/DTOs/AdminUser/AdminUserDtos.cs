using System.ComponentModel.DataAnnotations;

namespace WebsiteTCMR.Shared.DTOs.AdminUser;

public class UserListItemDto
{
    public string MaTK { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MaVaiTro { get; set; } = string.Empty;
    public string TenVaiTro { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? SdtLienHe { get; set; }

    // Thông tin thêm nếu là Nhân sự nội bộ
    public string? MaNhanSu { get; set; }
    public string? ChucDanhChuyenMon { get; set; }
    public string? TenPhong { get; set; }
    public DateOnly? HanGCNATT { get; set; }

    // Thông tin thêm nếu là Phụ huynh
    public string? MaKhachHang { get; set; }
    public string? SoCCCD { get; set; }
    public string? TrangThaiVNeID { get; set; }
}

public class RoleOptionDto
{
    public string MaVaiTro { get; set; } = string.Empty;
    public string TenVaiTro { get; set; } = string.Empty;
}

public class RoomOptionDto
{
    public string MaPhong { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class CreateStaffUserDto
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(50)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu khởi tạo.")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên.")]
    public string MatKhau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150)]
    public string HoTen { get; set; } = string.Empty;

    public DateOnly? NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "Nam";

    [Required(ErrorMessage = "Vui lòng chọn vai trò nội bộ.")]
    public string MaVaiTro { get; set; } = string.Empty;

    // Phần hồ sơ tbNhanSuYTe
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại 10 chữ số.")]
    [StringLength(10)]
    public string SDT { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    public string? MaPhongPhuTrach { get; set; }

    [StringLength(50)]
    public string? HocHamChucDanh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập chức danh chuyên môn.")]
    [StringLength(150)]
    public string ChucDanhChuyenMon { get; set; } = string.Empty;

    [StringLength(150)]
    public string? ChuyenMon { get; set; }

    [StringLength(50)]
    public string? SoCCHN { get; set; }

    [StringLength(50)]
    public string? SoGCNATT { get; set; }

    public DateOnly? HanGCNATT { get; set; }
    public bool ChuKySo { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class UpdateStaffUserDto
{
    public string MaTK { get; set; } = string.Empty;
    public string? MaNhanSu { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150)]
    public string HoTen { get; set; } = string.Empty;

    public DateOnly? NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "Khác";

    [Required(ErrorMessage = "Vui lòng chọn vai trò phân quyền.")]
    public string MaVaiTro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn trạng thái tài khoản.")]
    public string TrangThai { get; set; } = string.Empty;

    // Phần hồ sơ tbNhanSuYTe
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại 10 chữ số.")]
    [StringLength(10)]
    public string SDT { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    public string? MaPhongPhuTrach { get; set; }

    [StringLength(50)]
    public string? HocHamChucDanh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập chức danh chuyên môn.")]
    [StringLength(150)]
    public string ChucDanhChuyenMon { get; set; } = string.Empty;

    [StringLength(150)]
    public string? ChuyenMon { get; set; }

    [StringLength(50)]
    public string? SoCCHN { get; set; }

    [StringLength(50)]
    public string? SoGCNATT { get; set; }

    public DateOnly? HanGCNATT { get; set; }
    public bool ChuKySo { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class UpdateParentUserDto
{
    public string MaTK { get; set; } = string.Empty;
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150)]
    public string HoTen { get; set; } = string.Empty;

    public DateOnly? NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "Khác";

    [Required(ErrorMessage = "Vui lòng chọn trạng thái tài khoản.")]
    public string TrangThai { get; set; } = string.Empty;

    // Phần hồ sơ tbKhachHangPhuHuynh
    [Required(ErrorMessage = "Vui lòng nhập số CCCD.")]
    [StringLength(20)]
    public string SoCCCD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại 10 chữ số.")]
    [StringLength(10)]
    public string SDT { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn trạng thái VNeID.")]
    public string TrangThaiVNeID { get; set; } = "Đã xác thực";
}
