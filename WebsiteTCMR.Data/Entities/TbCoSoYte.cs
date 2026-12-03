using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbCoSoYte
{
    public string MaCoSo { get; set; } = null!;

    public string TenCoSo { get; set; } = null!;

    public string LoaiCoSo { get; set; } = null!;

    public string? DiaChi { get; set; }

    public string? Sdt { get; set; }

    public string? GioLamViec { get; set; }

    public virtual ICollection<TbChiTietTheoDoiSauTiem> TbChiTietTheoDoiSauTiem { get; set; } = new List<TbChiTietTheoDoiSauTiem>();

    public virtual ICollection<TbCoSoLoVacXin> TbCoSoLoVacXin { get; set; } = new List<TbCoSoLoVacXin>();

    public virtual ICollection<TbDanhMucPhongKham> TbDanhMucPhongKham { get; set; } = new List<TbDanhMucPhongKham>();

    public virtual ICollection<TbPhieuSangLoc> TbPhieuSangLoc { get; set; } = new List<TbPhieuSangLoc>();
}
