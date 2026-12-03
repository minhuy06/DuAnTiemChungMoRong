using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbChiTietChiDinh
{
    public string MaChiDinh { get; set; } = null!;

    public string MaPhieuSangLoc { get; set; } = null!;

    public string MaVacXin { get; set; } = null!;

    public int ThuTuMuiTiem { get; set; }

    public decimal LieuLuongChiDinh { get; set; }

    public string DonViChiDinh { get; set; } = null!;

    public string DuongTiemChiDinh { get; set; } = null!;

    public string? GhiChu { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual TbPhieuSangLoc MaPhieuSangLocNavigation { get; set; } = null!;

    public virtual TbDanhMucVacXin MaVacXinNavigation { get; set; } = null!;

    public virtual TbThucHienTiem? TbThucHienTiem { get; set; }
}
