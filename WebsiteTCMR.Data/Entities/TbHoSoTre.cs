using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbHoSoTre
{
    public string MaHoSoTre { get; set; } = null!;

    public string MaKhachHang { get; set; } = null!;

    public string QuanHeVoiTre { get; set; } = null!;

    public string? MaDinhDanh { get; set; }

    public string HoTen { get; set; } = null!;

    public DateOnly NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? TienSuDiUng { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public string? MaNhanSuXacMinh { get; set; }

    public DateTime? ThoiDiemXacMinh { get; set; }

    public virtual TbKhachHangPhuHuynh MaKhachHangNavigation { get; set; } = null!;

    public virtual TbNhanSuYte? MaNhanSuXacMinhNavigation { get; set; }

    public virtual ICollection<TbLichHen> TbLichHen { get; set; } = new List<TbLichHen>();
}
