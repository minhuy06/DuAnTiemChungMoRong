namespace WebsiteTCMR.Shared.DTOs.Appointments;

public class AppointmentDto
{
    public string MaLichHen { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string MaPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public DateOnly NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string TenKhungGio { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
    public string KenhDat { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? LyDoHuy { get; set; }
    public DateTime NgayTao { get; set; }
    public bool CoTheHuy { get; set; }
    public bool CoTheSua { get; set; }
}

public class CreateAppointmentDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public DateTime NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
}

public class UpdateAppointmentDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public DateTime NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
}

public class CancelAppointmentDto
{
    public string LyDoHuy { get; set; } = string.Empty;
}

public class VaccineOptionDto
{
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string NhomChuongTrinh { get; set; } = string.Empty;
    public string DoTuoiChiDinh { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
}

public class SlotOptionDto
{
    public string MaKhungGio { get; set; } = string.Empty;
    public string CaLam { get; set; } = string.Empty;
    public string GioBatDau { get; set; } = string.Empty;
    public string GioKetThuc { get; set; } = string.Empty;
    public string TenHienThi { get; set; } = string.Empty;
    public int SoCaToiDa { get; set; }
    public int KhoaDatLich { get; set; }
}

public class FacilityOptionDto
{
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string? DiaChi { get; set; }
    public string? SDT { get; set; }
    public bool ConPhongTrong { get; set; }
}
