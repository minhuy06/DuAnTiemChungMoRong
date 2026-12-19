using System.Globalization;
using Microsoft.Extensions.ML;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.ML;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Enums;

namespace WebsiteTCMR.Web.Services.Clinical;

/// <summary>
/// Combines the ML.NET demo model with the existing rule-based screening checks.
/// The result is advisory only; the clinician still records the final conclusion.
/// </summary>
public sealed class MlScreeningSuggestionService : IScreeningSuggestionService
{
    // Upper bounds present in screening-demo.csv. These are model support limits,
    // not clinical reference ranges.
    private const float DemoTrainingMaxSystolicBp = 115f;
    private const float DemoTrainingMaxDiastolicBp = 65f;

    private readonly PredictionEnginePool<ScreeningTrainingRow, ScreeningPrediction> _predictionPool;
    private readonly ScreeningSuggestionService _ruleService;
    private readonly ILogger<MlScreeningSuggestionService> _logger;

    public MlScreeningSuggestionService(
        PredictionEnginePool<ScreeningTrainingRow, ScreeningPrediction> predictionPool,
        ScreeningSuggestionService ruleService,
        ILogger<MlScreeningSuggestionService> logger)
    {
        _predictionPool = predictionPool;
        _ruleService = ruleService;
        _logger = logger;
    }

    public async Task<ScreeningRiskSuggestionDto> SuggestAsync(
        ChildClinicalHistoryDto history,
        decimal? nhietDo,
        int? mach,
        string? huyetAp,
        int? nhipTho,
        decimal? canNang,
        string? tinhTrangHienTai,
        string? khaiBaoSucKhoe)
    {
        var ruleSuggestion = await _ruleService.SuggestAsync(
            history,
            nhietDo,
            mach,
            huyetAp,
            nhipTho,
            canNang,
            tinhTrangHienTai,
            khaiBaoSucKhoe);

        // On a new screening form, don't run the model against untouched default values.
        if (!nhietDo.HasValue && !mach.HasValue && string.IsNullOrWhiteSpace(huyetAp) &&
            !nhipTho.HasValue && !canNang.HasValue)
        {
            return ruleSuggestion;
        }

        try
        {
            var hasBloodPressure = TryParseBloodPressure(huyetAp, out var systolic, out var diastolic);

            // The demo model has never seen higher BP values. Do not let it
            // extrapolate and return "eligible" for an out-of-range reading.
            if (hasBloodPressure &&
                (systolic > DemoTrainingMaxSystolicBp || diastolic > DemoTrainingMaxDiastolicBp))
            {
                return new ScreeningRiskSuggestionDto
                {
                    RiskLevel = InjectionRiskLevel.Medium,
                    RiskLabel = "Cần đo lại và đánh giá",
                    SuggestedConclusion = ScreeningConclusions.Deferred,
                    Summary = "Huyết áp vượt ngoài phạm vi có trong dữ liệu huấn luyện demo; chưa thể kết luận đủ điều kiện tiêm từ mô hình.",
                    Warnings =
                    [
                        $"Huyết áp ghi nhận {huyetAp}. Hãy đo lại đúng kỹ thuật và để bác sĩ đánh giá trước khi quyết định tiêm. Đây là giới hạn của mô hình demo, không phải ngưỡng chẩn đoán."
                    ],
                    IsFromMlModel = false
                };
            }

            var hasSevereReaction = history.PhanUngSauTiem.Any(reaction =>
                reaction.MucDoPhanUng is ReactionSeverityLevels.Severe or ReactionSeverityLevels.Anaphylaxis);
            var notes = $"{tinhTrangHienTai} {khaiBaoSucKhoe}";
            var hasAcuteSymptoms = ScreeningSuggestionService.ContainsAcuteSymptoms(notes);

            var input = new ScreeningTrainingRow
            {
                // Label is part of the training schema and is not included in Features.
                Label = ScreeningConclusions.Eligible,
                AgeMonths = GetAgeMonths(history.NgaySinh),
                TemperatureC = (float)(nhietDo ?? 36.6m),
                PulsePerMinute = mach ?? 110,
                SystolicBP = systolic,
                DiastolicBP = diastolic,
                HasBloodPressure = hasBloodPressure ? 1f : 0f,
                RespiratoryRate = nhipTho ?? 28,
                WeightKg = (float)(canNang ?? 10m),
                HasSevereReaction = hasSevereReaction ? 1f : 0f,
                HasAllergy = string.IsNullOrWhiteSpace(history.TienSuDiUng) ? 0f : 1f,
                HasAcuteSymptoms = hasAcuteSymptoms ? 1f : 0f
            };

            var prediction = _predictionPool.Predict("ScreeningModel", input);
            if (!TryMapPrediction(prediction.Label, out var modelConclusion, out var modelRisk))
                return ruleSuggestion;

            // Do not let the demo model downgrade an alert already raised by the rules.
            var useRuleConclusion = ruleSuggestion.RiskLevel > modelRisk;
            var finalRisk = useRuleConclusion ? ruleSuggestion.RiskLevel : modelRisk;
            var finalConclusion = useRuleConclusion
                ? ruleSuggestion.SuggestedConclusion
                : modelConclusion;

            var warnings = ruleSuggestion.Warnings.ToList();
            if (!hasBloodPressure && !string.IsNullOrWhiteSpace(huyetAp))
                warnings.Add("Không đọc được huyết áp; mô hình đã xử lý như trường chưa đo.");

            if (useRuleConclusion && ruleSuggestion.SuggestedConclusion != modelConclusion)
                warnings.Add($"Mô hình demo dự đoán “{modelConclusion}”, nhưng cảnh báo từ bộ quy tắc được ưu tiên.");

            var summary = useRuleConclusion
                ? $"Mô hình demo dự đoán “{modelConclusion}”. {ruleSuggestion.Summary}"
                : $"Mô hình demo gợi ý “{modelConclusion}”. Bác sĩ cần đối chiếu với đánh giá lâm sàng và các cảnh báo bên dưới.";

            return new ScreeningRiskSuggestionDto
            {
                RiskLevel = finalRisk,
                RiskLabel = finalRisk switch
                {
                    InjectionRiskLevel.High => "Nguy cơ cao — cần đánh giá kỹ",
                    InjectionRiskLevel.Medium => "Cần thận trọng",
                    _ => "Nguy cơ thấp theo mô hình demo"
                },
                SuggestedConclusion = finalConclusion,
                Summary = summary,
                Warnings = warnings,
                IsFromMlModel = true
            };
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "ML screening prediction failed; using rule-based suggestion.");
            return ruleSuggestion;
        }
    }

    private static float GetAgeMonths(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var months = (today.Year - dateOfBirth.Year) * 12 + today.Month - dateOfBirth.Month;
        if (today.Day < dateOfBirth.Day)
            months--;
        return Math.Max(0, months);
    }

    private static bool TryParseBloodPressure(string? value, out float systolic, out float diastolic)
    {
        systolic = 0;
        diastolic = 0;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var parts = value.Replace("mmHg", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 ||
            !float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out systolic) ||
            !float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out diastolic))
        {
            systolic = 0;
            diastolic = 0;
            return false;
        }

        return true;
    }

    private static bool TryMapPrediction(
        string? label,
        out string conclusion,
        out InjectionRiskLevel risk)
    {
        conclusion = label?.Trim() ?? string.Empty;
        switch (conclusion)
        {
            case ScreeningConclusions.Eligible:
                risk = InjectionRiskLevel.Low;
                return true;
            case ScreeningConclusions.Deferred:
                risk = InjectionRiskLevel.Medium;
                return true;
            case ScreeningConclusions.Contraindicated:
                risk = InjectionRiskLevel.High;
                return true;
            default:
                risk = InjectionRiskLevel.Low;
                return false;
        }
    }
}
