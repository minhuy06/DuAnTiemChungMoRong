using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbDanhMucPhongKham
{
    public string MaPhong { get; set; } = null!;

    public string MaCoSo { get; set; } = null!;

    public string TenPhong { get; set; } = null!;

    public string PhanLoaiPhong { get; set; } = null!;

    public int SucChuaMoiCa { get; set; }

    public string? ViTriTang { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual TbCoSoYte MaCoSoNavigation { get; set; } = null!;

    public virtual ICollection<TbHoSoTheoDoiSauTiem> TbHoSoTheoDoiSauTiem { get; set; } = new List<TbHoSoTheoDoiSauTiem>();

    public virtual ICollection<TbHoSoTiemChung> TbHoSoTiemChung { get; set; } = new List<TbHoSoTiemChung>();

    public virtual ICollection<TbLichHen> TbLichHen { get; set; } = new List<TbLichHen>();

    public virtual ICollection<TbNhanSuYte> TbNhanSuYte { get; set; } = new List<TbNhanSuYte>();

    public virtual ICollection<TbPhieuSangLoc> TbPhieuSangLoc { get; set; } = new List<TbPhieuSangLoc>();
}
