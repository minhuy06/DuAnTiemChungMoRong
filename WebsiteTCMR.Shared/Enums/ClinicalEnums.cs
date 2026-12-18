namespace WebsiteTCMR.Shared.Enums;

/// <summary>
/// Kết luận sau khi bác sĩ khám sàng lọc đánh giá lâm sàng cho trẻ.
/// </summary>
public enum ScreeningConclusionType
{
    Eligible = 1,
    Deferred = 2,
    Contraindicated = 3
}

/// <summary>
/// Nhóm biểu mẫu in ấn dùng chung trong quy trình tiêm chủng.
/// </summary>
public enum PrintFormType
{
    InjectionReferralSlip = 1,
    DeferralAppointmentSlip = 2,
    EmergencyTransferReport = 3,
    VaccinationCertificate = 4
}

/// <summary>
/// Mức độ gợi ý rủi ro sàng lọc (phục vụ tích hợp ML.NET và quy tắc dự phòng).
/// </summary>
public enum InjectionRiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2
}
