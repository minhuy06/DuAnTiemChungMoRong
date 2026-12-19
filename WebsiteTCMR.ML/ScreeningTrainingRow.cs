using Microsoft.ML.Data;

namespace WebsiteTCMR.ML;

public class ScreeningTrainingRow
{
    [LoadColumn(0)] public string Label { get; set; } = "";
    [LoadColumn(1)] public float AgeMonths { get; set; }
    [LoadColumn(2)] public float TemperatureC { get; set; }
    [LoadColumn(3)] public float PulsePerMinute { get; set; }
    [LoadColumn(4)] public float SystolicBP { get; set; }
    [LoadColumn(5)] public float DiastolicBP { get; set; }
    [LoadColumn(6)] public float HasBloodPressure { get; set; }
    [LoadColumn(7)] public float RespiratoryRate { get; set; }
    [LoadColumn(8)] public float WeightKg { get; set; }
    [LoadColumn(9)] public float HasSevereReaction { get; set; }
    [LoadColumn(10)] public float HasAllergy { get; set; }
    [LoadColumn(11)] public float HasAcuteSymptoms { get; set; }
}

public class ScreeningPrediction
{
    [ColumnName("PredictedLabel")]
    public string Label { get; set; } = "";

    [ColumnName("Score")]
    public float[] Scores { get; set; } = [];
}
