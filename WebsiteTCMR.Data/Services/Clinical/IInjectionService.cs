using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Data.Services.Clinical;

public interface IInjectionService
{
    Task<List<InjectionQueueItemDto>> GetWaitingQueueAsync(
        string? maPhongTiem,
        string? keyword,
        string? trangThai);

    Task<ServiceResult<InjectionExecutionDetailDto>> GetExecutionDetailAsync(string maHoSoTiemChung);
    Task<ServiceResult<InjectionExecutionDetailDto>> ConfirmInjectionAsync(string maNhanSu, ConfirmInjectionRequestDto dto);
    Task<ServiceResult<InjectionExecutionDetailDto>> AdjustInjectionAsync(string maNhanSu, AdjustInjectionRequestDto dto);
    Task<List<FacilityInventoryItemDto>> GetFacilityInventoryAsync(string? maCoSo, string? keyword, string? trangThai);
}
