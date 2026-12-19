namespace WebsiteTCMR.Shared.Constants;

public static class VaccinationRecordStatuses
{
    public const string WaitingScreening = "Chờ khám sàng lọc";
    public const string WaitingPayment = "Chờ thanh toán";
    public const string WaitingInjection = "Chờ tiêm";
    public const string Monitoring = "Đang theo dõi sau tiêm";
    public const string NeedHandling = "Cần xử trí";
    public const string MonitoringCompleted = "Hoàn tất theo dõi";
    public const string Deferred = "Hoãn tiêm";
    public const string Contraindicated = "Chống chỉ định";
    public const string Transferred = "Chuyển viện";
}

public static class ScreeningConclusions
{
    public const string Eligible = "Đủ điều kiện tiêm";
    public const string Deferred = "Hoãn tiêm";
    public const string Contraindicated = "Chống chỉ định";
}

public static class ScreeningSlipStatuses
{
    public const string Confirmed = "Đã xác nhận";
    public const string WaitingPayment = "Chờ thanh toán";
    public const string WaitingInjection = "Chờ tiêm";
    public const string Injected = "Đã tiêm";
}

public static class PrescriptionItemStatuses
{
    public const string WaitingInjection = "Chờ tiêm";
    public const string Injected = "Đã tiêm";
}

public static class InjectionExecutionStatuses
{
    public const string Completed = "Đã hoàn tất";
    public const string Adjusted = "Đã điều chỉnh";
}

public static class PostReactionStatuses
{
    public const string Normal = "Bình thường";
    public const string Abnormal = "Bất thường";
}

public static class ReactionSeverityLevels
{
    public const string Mild = "Nhẹ";
    public const string Moderate = "Trung bình";
    public const string Severe = "Nặng";
    public const string Anaphylaxis = "Phản vệ";

    public static readonly string[] All = [Mild, Moderate, Severe, Anaphylaxis];
}

public static class CertificateStatuses
{
    public const string Active = "Đang hiệu lực";
    public const string Replaced = "Đã bị thay thế";
    public const string Revoked = "Đã thu hồi";
}

public static class FacilityBatchStatuses
{
    public const string InUse = "Đang sử dụng";
    public const string OutOfStock = "Hết hàng";
    public const string Sealed = "Đã niêm phong";
    public const string Expired = "Hết hạn";
}

public static class BatchStatuses
{
    public const string Active = "Đang lưu hành";
    public const string Paused = "Tạm dừng";
    public const string Expired = "Hết hạn";
}

public static class RoomTypes
{
    public const string Screening = "Khám sàng lọc";
    public const string Injection = "Phòng tiêm";
    public const string Monitoring = "Theo dõi sau tiêm";
}

public static class InvoiceStatuses
{
    public const string Unpaid = "Chưa thanh toán";
    public const string Paid = "Đã thanh toán";
    public const string Free = "Miễn phí";
    public const string Cancelled = "Đã hủy";
}

public static class AppointmentStatuses
{
    public const string Booked = "Đã đặt";
    public const string Confirmed = "Đã xác nhận";
    public const string Received = "Đã tiếp nhận";
    public const string Cancelled = "Đã hủy";
    public const string Absent = "Vắng mặt";
}

public static class AppointmentChannels
{
    public const string Online = "Trực tuyến";
    public const string WalkIn = "Tại quầy";
    public const string ReAppointment = "Hẹn tiêm lại";
}

public static class ClinicalDefaults
{
    public const int MinimumMonitoringMinutes = 30;
    public const int NearExpiryWarningDays = 30;
    public const int LowStockWarningThreshold = 10;
    public const string NotUpdatedText = "Chưa cập nhật";
}
