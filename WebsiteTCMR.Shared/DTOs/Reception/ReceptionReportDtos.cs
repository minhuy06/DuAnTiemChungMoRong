namespace WebsiteTCMR.Shared.DTOs.Reception;

public class ReportDateFilterDto
{
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
}

public class RevenueReportDto
{
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }

    public int TongHoaDon { get; set; }
    public int SoDaThanhToan { get; set; }
    public int SoChuaThanhToan { get; set; }
    public int SoMienPhi { get; set; }
    public int SoDaHuy { get; set; }

    public decimal TongPhaiThu { get; set; }
    public decimal TongThucThu { get; set; }
    public decimal TongChuaThu { get; set; }
    public decimal ChenhLechDoiChieu { get; set; }
    public int SoHoaDonChenhLech { get; set; }
    public int SoChuaDoiChieu { get; set; }

    public List<RevenueByMethodDto> TheoPhuongThuc { get; set; } = new();
    public List<RevenueDailyDto> TheoNgay { get; set; } = new();
    public List<RevenueInvoiceRowDto> ChiTietCanDoiChieu { get; set; } = new();
}

public class RevenueByMethodDto
{
    public string PhuongThuc { get; set; } = string.Empty;
    public int SoHoaDon { get; set; }
    public decimal TongThucThu { get; set; }
}

public class RevenueDailyDto
{
    public DateOnly Ngay { get; set; }
    public int SoHoaDon { get; set; }
    public decimal TongPhaiThu { get; set; }
    public decimal TongThucThu { get; set; }
    public decimal TongChuaThu { get; set; }
}

public class RevenueInvoiceRowDto
{
    public string MaHoaDon { get; set; } = string.Empty;
    public string? SoBienLai { get; set; }
    public string TenTre { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? PhuongThuc { get; set; }
    public decimal TongTien { get; set; }
    public decimal SoThucNhan { get; set; }
    public decimal ChenhLech { get; set; }
    public bool DaDoiChieu { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? ThoiDiemXacNhan { get; set; }
}

public class AppointmentStatsReportDto
{
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }

    public int TongLich { get; set; }
    public int SoDaDat { get; set; }
    public int SoDaXacNhan { get; set; }
    public int SoDaTiepNhan { get; set; }
    public int SoDaHuy { get; set; }
    public int SoVangMat { get; set; }

    public decimal TyLeDenKham { get; set; }
    public decimal TyLeHuy { get; set; }
    public decimal TyLeVangMat { get; set; }

    public List<AppointmentChannelStatDto> TheoKenh { get; set; } = new();
    public List<AppointmentSlotStatDto> TheoCa { get; set; } = new();
}

public class AppointmentChannelStatDto
{
    public string KenhDat { get; set; } = string.Empty;
    public int TongLich { get; set; }
    public int SoDaTiepNhan { get; set; }
    public int SoDaHuy { get; set; }
    public decimal TyLeDenKham { get; set; }
    public decimal TyLeHuy { get; set; }
}

public class AppointmentSlotStatDto
{
    public string MaKhungGio { get; set; } = string.Empty;
    public string CaLam { get; set; } = string.Empty;
    public string TenKhungGio { get; set; } = string.Empty;
    public int TongLich { get; set; }
    public int SoDaDat { get; set; }
    public int SoDaXacNhan { get; set; }
    public int SoDaTiepNhan { get; set; }
    public int SoDaHuy { get; set; }
    public int SoVangMat { get; set; }
    public decimal TyLeDenKham { get; set; }
    public decimal TyLeHuy { get; set; }
    public decimal TyLeVangMat { get; set; }
}
