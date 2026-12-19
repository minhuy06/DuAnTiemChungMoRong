using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Data.Services.Clinical;

/// <summary>
/// Giao diện gợi ý nguy cơ sàng lọc trước tiêm (sẵn sàng cắm mô hình ML.NET từ WebsiteTCMR.ML).
/// </summary>
public interface IScreeningSuggestionService
{
    Task<ScreeningRiskSuggestionDto> SuggestAsync(
        ChildClinicalHistoryDto history,
        decimal? nhietDo,
        int? mach,
        string? huyetAp,
        int? nhipTho,
        decimal? canNang,
        string? tinhTrangHienTai,
        string? khaiBaoSucKhoe);
}
