using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbHoaDonThanhToan
{
    public string MaHoaDon { get; set; } = null!;

    public string MaHoSoTiemChung { get; set; } = null!;

    public string? MaNguoiXacNhan { get; set; }

    public string? SoBienLai { get; set; }

    public string? PhuongThuc { get; set; }

    public decimal SoThucNhan { get; set; }

    public string? MaThamChieu { get; set; }

    public string? NoiDungDoiChieu { get; set; }

    public bool DaDoiChieu { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime? ThoiDiemXacNhan { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual TbHoSoTiemChung MaHoSoTiemChungNavigation { get; set; } = null!;

    public virtual TbNhanSuYte? MaNguoiXacNhanNavigation { get; set; }

    public virtual ICollection<TbChiTietHoaDon> TbChiTietHoaDon { get; set; } = new List<TbChiTietHoaDon>();
}
