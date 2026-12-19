using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbNhanSuYte
{
    public string MaNhanSu { get; set; } = null!;

    public string MaTaiKhoan { get; set; } = null!;

    public string? MaPhongPhuTrach { get; set; }

    public string? HocHamChucDanh { get; set; }

    public string ChucDanhChuyenMon { get; set; } = null!;

    public string? ChuyenMon { get; set; }

    public string? SoCchn { get; set; }

    public string? SoGcnatt { get; set; }

    public DateOnly? HanGcnatt { get; set; }

    public bool ChuKySo { get; set; }

    public string? GhiChu { get; set; }

    public string? Email { get; set; }

    public string Sdt { get; set; } = null!;

    public virtual TbDanhMucPhongKham? MaPhongPhuTrachNavigation { get; set; }

    public virtual TbTaiKhoan MaTaiKhoanNavigation { get; set; } = null!;

    public virtual ICollection<TbChiTietTheoDoiSauTiem> TbChiTietTheoDoiSauTiem { get; set; } = new List<TbChiTietTheoDoiSauTiem>();

    public virtual ICollection<TbGiayChungNhanTiemChung> TbGiayChungNhanTiemChungMaBacSiKySoNavigation { get; set; } = new List<TbGiayChungNhanTiemChung>();

    public virtual ICollection<TbGiayChungNhanTiemChung> TbGiayChungNhanTiemChungMaDieuDuongInNavigation { get; set; } = new List<TbGiayChungNhanTiemChung>();

    public virtual ICollection<TbHoSoTre> TbHoSoTreXacMinh { get; set; } = new List<TbHoSoTre>();

    public virtual ICollection<TbHoSoTiemChung> TbHoSoTiemChung { get; set; } = new List<TbHoSoTiemChung>();

    public virtual ICollection<TbHoaDonThanhToan> TbHoaDonThanhToan { get; set; } = new List<TbHoaDonThanhToan>();

    public virtual ICollection<TbPhieuSangLoc> TbPhieuSangLoc { get; set; } = new List<TbPhieuSangLoc>();

    public virtual ICollection<TbThucHienTiem> TbThucHienTiem { get; set; } = new List<TbThucHienTiem>();
}
