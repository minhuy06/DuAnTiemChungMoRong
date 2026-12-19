using System.ComponentModel.DataAnnotations;

namespace WebsiteTCMR.Shared.DTOs.Reception;

public class ReceptionAppointmentListItemDto
{
    public string MaLichHen { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string? SdtPhuHuynh { get; set; }
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string MaPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public DateOnly NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string TenKhungGio { get; set; } = string.Empty;
    public string KenhDat { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? LyDoHuy { get; set; }
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
    public bool CoTheXacNhan { get; set; }
    public bool CoTheHuy { get; set; }
    public bool CoTheSua { get; set; }
    public bool CoTheTiepNhan { get; set; }
}

public class CreateCounterAppointmentDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public DateTime NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
}

public class UpdateCounterAppointmentDto
{
    public string MaLichHen { get; set; } = string.Empty;
    public string MaHoSoTre { get; set; } = string.Empty;
    public string MaVacXin { get; set; } = string.Empty;
    public DateTime NgayHen { get; set; }
    public string MaKhungGio { get; set; } = string.Empty;
    public string MaCoSo { get; set; } = string.Empty;
    public string? NoiDungKhaiBaoSucKhoe { get; set; }
}

public class CancelCounterAppointmentDto
{
    public string LyDoHuy { get; set; } = string.Empty;
}

public class ParentLookupDto
{
    public string MaKhachHang { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Sdt { get; set; } = string.Empty;
    public string SoCCCD { get; set; } = string.Empty;
    public List<ChildLookupDto> Children { get; set; } = new();
}

public class ChildLookupDto
{
    public string MaHoSoTre { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateOnly NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
}

public class ReceptionQueueItemDto
{
    public string MaLichHen { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string? SdtPhuHuynh { get; set; }
    public string TenVacXin { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public DateOnly NgayHen { get; set; }
    public string TenKhungGio { get; set; } = string.Empty;
    public string TrangThaiLichHen { get; set; } = string.Empty;
}

public class ReceptionRecordDto
{
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string MaLichHen { get; set; } = string.Empty;
    public int SoThuTu { get; set; }
    public string TenTre { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenCoSo { get; set; } = string.Empty;
    public DateTime ThoiDiemTiepNhan { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? MaHoaDon { get; set; }
    public string? TrangThaiHoaDon { get; set; }
}

public class InvoiceListItemDto
{
    public string MaHoaDon { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string? SdtPhuHuynh { get; set; }
    public string TenVacXin { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? PhuongThuc { get; set; }
    public string? SoBienLai { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? ThoiDiemXacNhan { get; set; }
    public bool CoTheThanhToan { get; set; }
}

public class InvoiceDetailDto
{
    public string MaHoaDon { get; set; } = string.Empty;
    public string MaHoSoTiemChung { get; set; } = string.Empty;
    public string TenTre { get; set; } = string.Empty;
    public string TenPhuHuynh { get; set; } = string.Empty;
    public string? SdtPhuHuynh { get; set; }
    public string TenCoSo { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? PhuongThuc { get; set; }
    public string? SoBienLai { get; set; }
    public decimal SoThucNhan { get; set; }
    public decimal TongTien { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? ThoiDiemXacNhan { get; set; }
    public List<InvoiceLineDto> ChiTiet { get; set; } = new();
}

public class InvoiceLineDto
{
    public string MaVacXin { get; set; } = string.Empty;
    public string TenVacXin { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public decimal ThanhTien => DonGia * SoLuong;
    public string? GhiChu { get; set; }
}

public class ConfirmPaymentDto
{
    public string PhuongThuc { get; set; } = "Tiền mặt";
    public string? MaThamChieu { get; set; }
}

/// <summary>Hồ sơ phụ huynh / người giám hộ — Lễ tân cập nhật tại quầy.</summary>
public class ReceptionGuardianDto
{
    public string MaTK { get; set; } = string.Empty;
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150)]
    public string HoTen { get; set; } = string.Empty;

    public DateOnly? NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "Khác";

    [Required(ErrorMessage = "Vui lòng nhập số CCCD.")]
    [StringLength(20)]
    public string SoCCCD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại 10 chữ số.")]
    [StringLength(10)]
    public string SDT { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn trạng thái VNeID.")]
    public string TrangThaiVNeID { get; set; } = "Chưa xác thực";

    public string TrangThaiTaiKhoan { get; set; } = string.Empty;
}

