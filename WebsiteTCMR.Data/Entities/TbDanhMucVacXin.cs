using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbDanhMucVacXin
{
    public string MaVacXin { get; set; } = null!;

    public string TenVacXin { get; set; } = null!;

    public string MoTa { get; set; } = null!;

    public string NhomChuongTrinh { get; set; } = null!;

    public string NhaSanXuat { get; set; } = null!;

    public string DoTuoiChiDinh { get; set; } = null!;

    public int SoMuiCoBan { get; set; }

    public int KhoangCachToiThieuNgay { get; set; }

    public string ViTriTiem { get; set; } = null!;

    public decimal DonGia { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual ICollection<TbChiTietChiDinh> TbChiTietChiDinh { get; set; } = new List<TbChiTietChiDinh>();

    public virtual ICollection<TbChiTietHoaDon> TbChiTietHoaDon { get; set; } = new List<TbChiTietHoaDon>();

    public virtual ICollection<TbLichHen> TbLichHen { get; set; } = new List<TbLichHen>();

    public virtual ICollection<TbLoVacXin> TbLoVacXin { get; set; } = new List<TbLoVacXin>();
}
