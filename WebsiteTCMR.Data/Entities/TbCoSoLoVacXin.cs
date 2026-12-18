using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbCoSoLoVacXin
{
    public string MaLoCoSo { get; set; } = null!;

    public string MaCoSo { get; set; } = null!;

    public string SoLoVacXin { get; set; } = null!;

    public int SoLuongNhap { get; set; }

    public int SoLuongTon { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? LyDoNiemPhong { get; set; }

    public virtual TbCoSoYte MaCoSoNavigation { get; set; } = null!;

    public virtual TbLoVacXin SoLoVacXinNavigation { get; set; } = null!;

    public virtual ICollection<TbThucHienTiem> TbThucHienTiem { get; set; } = new List<TbThucHienTiem>();

    public virtual ICollection<TbLichSuKhoVacXin> TbLichSuKhoVacXin { get; set; } = new List<TbLichSuKhoVacXin>();
}
