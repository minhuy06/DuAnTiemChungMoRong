using System.ComponentModel.DataAnnotations;

namespace WebsiteTCMR.Web.Models;

public class RoleEditViewModel
{
    [Required] public string MaVaiTro { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập tên vai trò.")]
    [StringLength(100)] public string TenVaiTro { get; set; } = string.Empty;
    [StringLength(500)] public string? MoTa { get; set; }
    public string TrangThai { get; set; } = "Hoạt động";
    public int SoTaiKhoan { get; set; }
}
