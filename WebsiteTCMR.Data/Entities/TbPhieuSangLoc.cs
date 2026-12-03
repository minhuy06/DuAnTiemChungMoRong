using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbPhieuSangLoc
{
    public string MaPhieuSangLoc { get; set; } = null!;

    public string MaHoSoTiemChung { get; set; } = null!;

    public string MaBacSi { get; set; } = null!;

    public string? MaPhongTiemTiepNhan { get; set; }

    public string? MaCoSoChuyenTuyen { get; set; }

    public DateTime ThoiGianKham { get; set; }

    public decimal NhietDo { get; set; }

    public int Mach { get; set; }

    public string? HuyetAp { get; set; }

    public int NhipTho { get; set; }

    public decimal CanNang { get; set; }

    public string TinhTrangHienTai { get; set; } = null!;

    public string KetLuan { get; set; } = null!;

    public DateOnly? NgayHenTiemLai { get; set; }

    public string? LyDoKetLuan { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual TbNhanSuYte MaBacSiNavigation { get; set; } = null!;

    public virtual TbCoSoYte? MaCoSoChuyenTuyenNavigation { get; set; }

    public virtual TbHoSoTiemChung MaHoSoTiemChungNavigation { get; set; } = null!;

    public virtual TbDanhMucPhongKham? MaPhongTiemTiepNhanNavigation { get; set; }

    public virtual ICollection<TbChiTietChiDinh> TbChiTietChiDinh { get; set; } = new List<TbChiTietChiDinh>();
}
