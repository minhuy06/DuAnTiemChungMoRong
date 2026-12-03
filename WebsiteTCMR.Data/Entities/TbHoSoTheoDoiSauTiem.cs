using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbHoSoTheoDoiSauTiem
{
    public string MaHoSoTheoDoi { get; set; } = null!;

    public string MaHoSoTiemChung { get; set; } = null!;

    public string MaPhongTheoDoi { get; set; } = null!;

    public DateTime ThoiDiemBatDau { get; set; }

    public DateTime? ThoiDiemKetThuc { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual TbHoSoTiemChung MaHoSoTiemChungNavigation { get; set; } = null!;

    public virtual TbDanhMucPhongKham MaPhongTheoDoiNavigation { get; set; } = null!;

    public virtual ICollection<TbChiTietTheoDoiSauTiem> TbChiTietTheoDoiSauTiem { get; set; } = new List<TbChiTietTheoDoiSauTiem>();
}
