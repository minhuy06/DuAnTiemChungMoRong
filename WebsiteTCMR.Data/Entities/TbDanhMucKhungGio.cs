using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbDanhMucKhungGio
{
    public string MaKhungGio { get; set; } = null!;

    public string CaLam { get; set; } = null!;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public int SoCaToiDa { get; set; }

    public string NgayApDung { get; set; } = null!;

    public int KhoaDatLich { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual ICollection<TbLichHen> TbLichHen { get; set; } = new List<TbLichHen>();
}
