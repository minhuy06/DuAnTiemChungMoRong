using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbTaiKhoan
{
    public string MaTk { get; set; } = null!;

    public string MaVaiTro { get; set; } = null!;

    public string TenDangNhap { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string MatKhau { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public virtual TbVaiTro MaVaiTroNavigation { get; set; } = null!;

    public virtual ICollection<TbKhachHangPhuHuynh> TbKhachHangPhuHuynh { get; set; } = new List<TbKhachHangPhuHuynh>();

    public virtual TbNhanSuYte? TbNhanSuYte { get; set; }
}
