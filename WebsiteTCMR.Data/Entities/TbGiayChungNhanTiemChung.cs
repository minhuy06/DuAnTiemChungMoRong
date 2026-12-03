using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbGiayChungNhanTiemChung
{
    public string SoGcn { get; set; } = null!;

    public string MaThucHienTiem { get; set; } = null!;

    public string MaDieuDuongIn { get; set; } = null!;

    public string MaBacSiKySo { get; set; } = null!;

    public string? SoGcnthayThe { get; set; }

    public int PhienBan { get; set; }

    public string QrdinhDanh { get; set; } = null!;

    public DateTime NgayCap { get; set; }

    public string? VacXinHenTiem { get; set; }

    public DateOnly? NgayHenTiep { get; set; }

    public int SoLanIn { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual ICollection<TbGiayChungNhanTiemChung> InverseSoGcnthayTheNavigation { get; set; } = new List<TbGiayChungNhanTiemChung>();

    public virtual TbNhanSuYte MaBacSiKySoNavigation { get; set; } = null!;

    public virtual TbNhanSuYte MaDieuDuongInNavigation { get; set; } = null!;

    public virtual TbThucHienTiem MaThucHienTiemNavigation { get; set; } = null!;

    public virtual TbGiayChungNhanTiemChung? SoGcnthayTheNavigation { get; set; }
}
