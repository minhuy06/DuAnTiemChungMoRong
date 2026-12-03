using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbHoSoTiemChung
{
    public string MaHoSoTiemChung { get; set; } = null!;

    public string MaLichHen { get; set; } = null!;

    public string MaPhongKham { get; set; } = null!;

    public int SoThuTu { get; set; }

    public DateTime ThoiDiemTiepNhan { get; set; }

    public string MaLeTanTiepNhan { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public virtual TbNhanSuYte MaLeTanTiepNhanNavigation { get; set; } = null!;

    public virtual TbLichHen MaLichHenNavigation { get; set; } = null!;

    public virtual TbDanhMucPhongKham MaPhongKhamNavigation { get; set; } = null!;

    public virtual TbHoSoTheoDoiSauTiem? TbHoSoTheoDoiSauTiem { get; set; }

    public virtual ICollection<TbHoaDonThanhToan> TbHoaDonThanhToan { get; set; } = new List<TbHoaDonThanhToan>();

    public virtual TbPhieuSangLoc? TbPhieuSangLoc { get; set; }
}
