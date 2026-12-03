using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbChiTietTheoDoiSauTiem
{
    public string MaDanhGia { get; set; } = null!;

    public string MaHoSoTheoDoi { get; set; } = null!;

    public string MaDieuDuong { get; set; } = null!;

    public string? MaCoSoChuyenVien { get; set; }

    public DateTime ThoiDiemDanhGia { get; set; }

    public decimal NhietDoSauTiem { get; set; }

    public string TinhTrang { get; set; } = null!;

    public string? DauHieuViTriTiem { get; set; }

    public string? DauHieuToanThan { get; set; }

    public string? MucDoPhanUng { get; set; }

    public string? BienPhapXuTri { get; set; }

    public DateTime? ThoiDiemChuyenVien { get; set; }

    public string? GhiChu { get; set; }

    public virtual TbCoSoYte? MaCoSoChuyenVienNavigation { get; set; }

    public virtual TbNhanSuYte MaDieuDuongNavigation { get; set; } = null!;

    public virtual TbHoSoTheoDoiSauTiem MaHoSoTheoDoiNavigation { get; set; } = null!;
}
