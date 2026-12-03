using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbThucHienTiem
{
    public string MaThucHienTiem { get; set; } = null!;

    public string MaChiDinh { get; set; } = null!;

    public string MaLoCoSo { get; set; } = null!;

    public string MaBacSiTiem { get; set; } = null!;

    public DateTime ThoiDiemTiem { get; set; }

    public string ViTriTiem { get; set; } = null!;

    public int PhienBan { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public virtual TbNhanSuYte MaBacSiTiemNavigation { get; set; } = null!;

    public virtual TbChiTietChiDinh MaChiDinhNavigation { get; set; } = null!;

    public virtual TbCoSoLoVacXin MaLoCoSoNavigation { get; set; } = null!;

    public virtual ICollection<TbGiayChungNhanTiemChung> TbGiayChungNhanTiemChung { get; set; } = new List<TbGiayChungNhanTiemChung>();
}
