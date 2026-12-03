using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbLichHen
{
    public string MaLichHen { get; set; } = null!;

    public string MaHoSoTre { get; set; } = null!;

    public string MaPhong { get; set; } = null!;

    public string MaVacXin { get; set; } = null!;

    public DateOnly NgayHen { get; set; }

    public string MaKhungGio { get; set; } = null!;

    public string? NoiDungKhaiBaoSucKhoe { get; set; }

    public string KenhDat { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public string? LyDoHuy { get; set; }

    public virtual TbHoSoTre MaHoSoTreNavigation { get; set; } = null!;

    public virtual TbDanhMucKhungGio MaKhungGioNavigation { get; set; } = null!;

    public virtual TbDanhMucPhongKham MaPhongNavigation { get; set; } = null!;

    public virtual TbDanhMucVacXin MaVacXinNavigation { get; set; } = null!;

    public virtual TbHoSoTiemChung? TbHoSoTiemChung { get; set; }
}
