using Microsoft.ML;
using WebsiteTCMR.ML;

var repoRoot = FindRepositoryRoot();
var csvPath = Path.Combine(repoRoot, "WebsiteTCMR.ML", "TrainingData", "screening-demo.csv");
var modelPath = Path.Combine(repoRoot, "WebsiteTCMR.ML", "Models", "screening-model.zip");

if (!File.Exists(csvPath))
{
    Console.Error.WriteLine($"Không tìm thấy dữ liệu huấn luyện: {csvPath}");
    return 1;
}

Directory.CreateDirectory(Path.GetDirectoryName(modelPath)!);

var ml = new MLContext(seed: 42);
var data = ml.Data.LoadFromTextFile<ScreeningTrainingRow>(
    path: csvPath,
    hasHeader: true,
    separatorChar: ',',
    allowQuoting: true);

var split = ml.Data.TrainTestSplit(data, testFraction: 0.2, seed: 42);

var pipeline = ml.Transforms.Conversion
    .MapValueToKey(
        outputColumnName: "LabelKey",
        inputColumnName: nameof(ScreeningTrainingRow.Label))
    .Append(ml.Transforms.Concatenate("Features",
        nameof(ScreeningTrainingRow.AgeMonths),
        nameof(ScreeningTrainingRow.TemperatureC),
        nameof(ScreeningTrainingRow.PulsePerMinute),
        nameof(ScreeningTrainingRow.SystolicBP),
        nameof(ScreeningTrainingRow.DiastolicBP),
        nameof(ScreeningTrainingRow.HasBloodPressure),
        nameof(ScreeningTrainingRow.RespiratoryRate),
        nameof(ScreeningTrainingRow.WeightKg),
        nameof(ScreeningTrainingRow.HasSevereReaction),
        nameof(ScreeningTrainingRow.HasAllergy),
        nameof(ScreeningTrainingRow.HasAcuteSymptoms)))
    .Append(ml.Transforms.NormalizeMeanVariance("Features"))
    .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy(
        labelColumnName: "LabelKey",
        featureColumnName: "Features"))
    .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

var model = pipeline.Fit(split.TrainSet);
var scored = model.Transform(split.TestSet);
var metrics = ml.MulticlassClassification.Evaluate(
    scored,
    labelColumnName: "LabelKey",
    predictedLabelColumnName: "PredictedLabel");

ml.Model.Save(model, split.TrainSet.Schema, modelPath);

var loadedModel = ml.Model.Load(modelPath, out _);
var predictionEngine = ml.Model.CreatePredictionEngine<ScreeningTrainingRow, ScreeningPrediction>(loadedModel);
var samplePrediction = predictionEngine.Predict(new ScreeningTrainingRow
{
    Label = "Đủ điều kiện tiêm",
    AgeMonths = 24,
    TemperatureC = 36.7f,
    PulsePerMinute = 105,
    SystolicBP = 100,
    DiastolicBP = 60,
    HasBloodPressure = 1,
    RespiratoryRate = 28,
    WeightKg = 12,
    HasSevereReaction = 0,
    HasAllergy = 0,
    HasAcuteSymptoms = 0
});

Console.WriteLine($"CSV: {csvPath}");
Console.WriteLine($"Model đã lưu: {modelPath}");
Console.WriteLine($"Micro accuracy: {metrics.MicroAccuracy:P2}");
Console.WriteLine($"Macro accuracy: {metrics.MacroAccuracy:P2}");
Console.WriteLine($"Log loss: {metrics.LogLoss:F4}");
Console.WriteLine($"Dự đoán thử: {samplePrediction.Label}");
Console.WriteLine("Ghi chú: dữ liệu là giả lập, chỉ dùng minh họa pipeline ML.NET.");

return 0;

static string FindRepositoryRoot()
{
    for (var directory = new DirectoryInfo(AppContext.BaseDirectory);
         directory is not null;
         directory = directory.Parent)
    {
        if (File.Exists(Path.Combine(directory.FullName, "WebsiteTCMR.slnx")))
            return directory.FullName;
    }

    return Directory.GetCurrentDirectory();
}
