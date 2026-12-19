using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Enums;
using System.Text.RegularExpressions;

namespace WebsiteTCMR.Data.Services.Clinical;

/// <summary>
/// Đánh giá gợi ý nguy cơ trước tiêm theo quy tắc lâm sàng (dự phòng khi chưa có model ML.NET huấn luyện).
/// </summary>
public class ScreeningSuggestionService : IScreeningSuggestionService
{
    private static readonly string[] SevereHistoryKeywords = ["phản vệ", "sốc phản vệ", "co giật"];
    private static readonly string[] AcuteSymptomKeywords = ["sốt", "ho ", "ho có", "khó thở", "tiêu chảy", "viêm", "nôn", "phát ban"];

    public Task<ScreeningRiskSuggestionDto> SuggestAsync(
        ChildClinicalHistoryDto history,
        decimal? nhietDo,
        int? mach,
        string? huyetAp,
        int? nhipTho,
        decimal? canNang,
        string? tinhTrangHienTai,
        string? khaiBaoSucKhoe)
    {
        var warnings = new List<string>();
        var risk = InjectionRiskLevel.Low;
        var suggested = ScreeningConclusions.Eligible;

        var allergy = history.TienSuDiUng?.Trim() ?? string.Empty;
        var combinedNotes = $"{allergy} {tinhTrangHienTai} {khaiBaoSucKhoe}".ToLowerInvariant();

        var hasSevereReactionHistory = history.PhanUngSauTiem.Any(r =>
            r.MucDoPhanUng is ReactionSeverityLevels.Severe or ReactionSeverityLevels.Anaphylaxis);

        if (hasSevereReactionHistory || SevereHistoryKeywords.Any(k => combinedNotes.Contains(k, StringComparison.OrdinalIgnoreCase)))
        {
            risk = InjectionRiskLevel.High;
            suggested = ScreeningConclusions.Contraindicated;
            warnings.Add("Ghi nhận tiền sử phản vệ nặng hoặc co giật — cần cân nhắc chống chỉ định và chuyển tuyến trên.");
        }

        if (nhietDo.HasValue && (nhietDo.Value >= 37.5m || nhietDo.Value < 35.5m))
        {
            if (risk < InjectionRiskLevel.Medium) risk = InjectionRiskLevel.Medium;
            if (suggested == ScreeningConclusions.Eligible) suggested = ScreeningConclusions.Deferred;
            warnings.Add($"Thân nhiệt {nhietDo.Value:0.0} °C nằm ngoài ngưỡng bình thường (35.5 - 37.4 °C).");
        }

        if (ContainsAcuteSymptoms($"{tinhTrangHienTai} {khaiBaoSucKhoe}"))
        {
            if (risk < InjectionRiskLevel.Medium) risk = InjectionRiskLevel.Medium;
            if (suggested == ScreeningConclusions.Eligible) suggested = ScreeningConclusions.Deferred;
            warnings.Add("Ghi nhận triệu chứng cấp tính (sốt, ho, viêm đường hô hấp...) cần cân nhắc hoãn tiêm.");
        }

        if (!string.IsNullOrWhiteSpace(allergy) && risk == InjectionRiskLevel.Low)
        {
            risk = InjectionRiskLevel.Medium;
            warnings.Add($"Trẻ có tiền sử dị ứng ({allergy}) — cần theo dõi kỹ sau tiêm ít nhất 30 phút.");
        }

        if (nhipTho.HasValue && nhipTho.Value > 60)
        {
            if (risk < InjectionRiskLevel.Medium) risk = InjectionRiskLevel.Medium;
            warnings.Add($"Nhịp thở ghi nhận cao ({nhipTho.Value} lần/phút), bác sĩ cần đánh giá thêm hô hấp.");
        }

        var (label, summary) = risk switch
        {
            InjectionRiskLevel.High => ("Nguy cơ cao", "Hệ thống khuyến nghị Chống chỉ định / chuyển cơ sở tuyến trên."),
            InjectionRiskLevel.Medium => suggested == ScreeningConclusions.Deferred
                ? ("Cần thận trọng (Nên hoãn tiêm)", "Có dấu hiệu bất thường hoặc sốt; khuyến nghị tạm hoãn và hẹn tiêm lại.")
                : ("Cần thận trọng", "Có yếu tố lưu ý dị ứng; vẫn có thể tiêm nếu khám lâm sàng ổn định."),
            _ => ("Nguy cơ thấp", "Các chỉ số sinh hiệu và tiền sử hiện tại phù hợp để tiêm chủng.")
        };

        return Task.FromResult(new ScreeningRiskSuggestionDto
        {
            RiskLevel = risk,
            RiskLabel = label,
            SuggestedConclusion = suggested,
            Summary = summary,
            Warnings = warnings,
            IsFromMlModel = false
        });
    }

    public static bool ContainsAcuteSymptoms(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return false;

        // Remove explicitly negated symptoms first (for example, "không sốt").
        var positiveNotes = Regex.Replace(
            notes,
            @"\b(?:không\s+(?:có\s+)?|chưa\s+)(?:sốt|ho|khó\s+thở|tiêu\s+chảy|viêm|nôn|phát\s+ban)\b",
            string.Empty,
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        return AcuteSymptomKeywords.Any(keyword =>
            positiveNotes.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }
}
