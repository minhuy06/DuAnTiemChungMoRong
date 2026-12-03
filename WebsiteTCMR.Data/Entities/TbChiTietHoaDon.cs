using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbChiTietHoaDon
{
    public string MaChiTietHd { get; set; } = null!;

    public string MaHoaDon { get; set; } = null!;

    public string MaVacXin { get; set; } = null!;

    public decimal DonGia { get; set; }

    public int SoLuong { get; set; }

    public string? GhiChu { get; set; }

    public virtual TbHoaDonThanhToan MaHoaDonNavigation { get; set; } = null!;

    public virtual TbDanhMucVacXin MaVacXinNavigation { get; set; } = null!;
}
