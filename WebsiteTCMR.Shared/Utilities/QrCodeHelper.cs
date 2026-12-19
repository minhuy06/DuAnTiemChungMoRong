using QRCoder;

namespace WebsiteTCMR.Shared.Utilities;

/// <summary>
/// Tiện ích tạo mã định danh ngắn (<= 30 ký tự) và render mã QR cho chứng nhận tiêm chủng.
/// </summary>
public static class QrCodeHelper
{
    /// <summary>
    /// Sinh mã khóa chính ngắn gọn theo tiền tố, đảm bảo không vượt giới hạn VARCHAR(30).
    /// </summary>
    public static string GenerateShortCode(string prefix, int sequenceSuffix = -1)
    {
        var stamp = DateTime.Now.ToString("yyMMddHHmmssfff");
        var rand = sequenceSuffix >= 0
            ? (sequenceSuffix % 100).ToString("00")
            : Random.Shared.Next(10, 99).ToString();
        var code = $"{prefix}{stamp}{rand}";
        return code.Length <= 30 ? code : code[..30];
    }

    /// <summary>
    /// Sinh số giấy chứng nhận chuẩn theo ngày (ví dụ: GCN-261219-123456).
    /// </summary>
    public static string GenerateCertificateNumber()
    {
        var datePart = DateTime.Now.ToString("yyMMdd");
        var suffix = $"{DateTime.Now:HHmmss}{Random.Shared.Next(10, 99)}";
        return $"GCN-{datePart}-{suffix}";
    }

    /// <summary>
    /// Sinh mã QR định danh tương ứng số giấy chứng nhận.
    /// </summary>
    public static string BuildQrIdentifier(string soGcn) => $"QR-{soGcn}";

    /// <summary>
    /// Tạo nội dung chuỗi để nhúng vào mã QR (hỗ trợ URL xác thực nếu có baseUrl).
    /// </summary>
    public static string BuildQrPayload(string qrDinhDanh, string? verificationBaseUrl = null)
    {
        if (string.IsNullOrWhiteSpace(verificationBaseUrl))
            return qrDinhDanh;

        var trimmed = verificationBaseUrl.TrimEnd('/');
        return $"{trimmed}?code={Uri.EscapeDataString(qrDinhDanh)}";
    }

    /// <summary>
    /// Sinh ảnh QR dạng Data URI PNG (Base64) để nhúng trực tiếp vào thẻ &lt;img&gt; hoặc bản in.
    /// </summary>
    public static string GeneratePngDataUri(string payload, int pixelsPerModule = 6)
    {
        if (string.IsNullOrWhiteSpace(payload))
            return string.Empty;

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        var pngQr = new PngByteQRCode(data);
        var bytes = pngQr.GetGraphic(pixelsPerModule);
        return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
    }

    /// <summary>
    /// Sinh mã QR dạng SVG gọn nhẹ phục vụ hiển thị sắc nét khi in ấn hoặc phóng to.
    /// </summary>
    public static string GenerateSvgMarkup(string payload, int pixelsPerModule = 4)
    {
        if (string.IsNullOrWhiteSpace(payload))
            return string.Empty;

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        var svgQr = new SvgQRCode(data);
        return svgQr.GetGraphic(pixelsPerModule);
    }
}
