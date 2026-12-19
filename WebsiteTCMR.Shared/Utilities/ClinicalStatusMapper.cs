using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.Enums;

namespace WebsiteTCMR.Shared.Utilities;

/// <summary>
/// Chuẩn hóa ánh xạ trạng thái nghiệp vụ sang Enum và CSS badge hiển thị đồng nhất.
/// </summary>
public static class ClinicalStatusMapper
{
    private static readonly Dictionary<string, string> StatusBadgeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        [VaccinationRecordStatuses.WaitingScreening] = "bg-info text-dark",
        [VaccinationRecordStatuses.WaitingPayment] = "bg-warning text-dark",
        [VaccinationRecordStatuses.WaitingInjection] = "bg-primary",
        [VaccinationRecordStatuses.Monitoring] = "bg-info text-dark",
        [VaccinationRecordStatuses.NeedHandling] = "bg-danger",
        [VaccinationRecordStatuses.MonitoringCompleted] = "bg-success",
        [VaccinationRecordStatuses.Deferred] = "bg-secondary",
        [VaccinationRecordStatuses.Contraindicated] = "bg-dark",
        [VaccinationRecordStatuses.Transferred] = "bg-danger",
        [PrescriptionItemStatuses.Injected] = "bg-success",
        [InjectionExecutionStatuses.Completed] = "bg-success",
        [InjectionExecutionStatuses.Adjusted] = "bg-warning text-dark",
        [PostReactionStatuses.Normal] = "bg-success",
        [PostReactionStatuses.Abnormal] = "bg-danger",
        [CertificateStatuses.Active] = "bg-success",
        [CertificateStatuses.Replaced] = "bg-secondary",
        [CertificateStatuses.Revoked] = "bg-danger",
        [InvoiceStatuses.Paid] = "bg-success",
        [InvoiceStatuses.Free] = "bg-success",
        [InvoiceStatuses.Unpaid] = "bg-warning text-dark",
        [InvoiceStatuses.Cancelled] = "bg-secondary"
    };

    public static string GetBadgeClass(string? status) =>
        !string.IsNullOrWhiteSpace(status) && StatusBadgeMap.TryGetValue(status.Trim(), out var css)
            ? css
            : "bg-secondary";

    public static ScreeningConclusionType? ParseConclusion(string? ketLuan) => ketLuan?.Trim() switch
    {
        ScreeningConclusions.Eligible => ScreeningConclusionType.Eligible,
        ScreeningConclusions.Deferred => ScreeningConclusionType.Deferred,
        ScreeningConclusions.Contraindicated => ScreeningConclusionType.Contraindicated,
        _ => null
    };

    public static string ToConclusionText(ScreeningConclusionType type) => type switch
    {
        ScreeningConclusionType.Eligible => ScreeningConclusions.Eligible,
        ScreeningConclusionType.Deferred => ScreeningConclusions.Deferred,
        ScreeningConclusionType.Contraindicated => ScreeningConclusions.Contraindicated,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static string FormatAgeDisplay(DateOnly birthDate, DateOnly? referenceDate = null)
    {
        var today = referenceDate ?? DateOnly.FromDateTime(DateTime.Today);
        if (birthDate > today) return "0 ngày";

        var months = ((today.Year - birthDate.Year) * 12) + today.Month - birthDate.Month;
        if (today.Day < birthDate.Day) months--;

        if (months < 1)
        {
            var days = today.DayNumber - birthDate.DayNumber;
            return $"{Math.Max(days, 0)} ngày tuổi";
        }
        if (months < 24)
            return $"{months} tháng tuổi";

        var years = months / 12;
        var remMonths = months % 12;
        return remMonths == 0 ? $"{years} tuổi" : $"{years} tuổi {remMonths} tháng";
    }
}
