using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbKhachHangPhuHuynh
{
    public string MaKhachHang { get; set; } = null!;

    public string? MaTaiKhoan { get; set; }

    public string HoTen { get; set; } = null!;

    public string SoCccd { get; set; } = null!;

    public DateOnly? NgaySinh { get; set; }

    public string Sdt { get; set; } = null!;

    public string? Email { get; set; }

    public string? DiaChi { get; set; }

    public string TrangThaiVneId { get; set; } = null!;

    public virtual TbTaiKhoan? MaTaiKhoanNavigation { get; set; }

    public virtual ICollection<TbHoSoTre> TbHoSoTre { get; set; } = new List<TbHoSoTre>();
}
