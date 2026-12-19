using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Data.Services.Clinical;

public interface IScreeningService
{
    Task<List<ScreeningQueueItemDto>> GetWaitingQueueAsync(
        string? maNhanSu,
        DateOnly? ngayTiepNhan,
        string? maPhong,
        string? keyword,
        string? trangThai);

    Task<List<ChildClinicalHistoryDto>> SearchChildrenAsync(string? keyword);
    Task<ServiceResult<ChildClinicalHistoryDto>> GetChildHistoryAsync(string maHoSoTre);
    Task<ServiceResult<ScreeningDetailDto>> GetScreeningDetailAsync(string maHoSoTiemChung);
    Task<ServiceResult<ScreeningDetailDto>> SaveScreeningAsync(string maNhanSu, SaveScreeningRequestDto dto);
    Task<ServiceResult<ScreeningDetailDto>> TransferToInjectionRoomAsync(string maNhanSu, TransferToInjectionRoomDto dto);
    Task<ServiceResult<ScreeningDetailDto>> CreateDeferralAppointmentAsync(string maNhanSu, CreateDeferralAppointmentDto dto);
    Task<ServiceResult<ScreeningPrintSlipDto>> GetPrintSlipAsync(string maHoSoTiemChung);

    Task<List<RoomOptionDto>> GetRoomsByTypeAsync(string phanLoaiPhong, string? maCoSo = null);
    Task<List<VaccineOptionDto>> GetActiveVaccinesAsync();
    Task<List<FacilityOptionDto>> GetFacilitiesAsync();
    Task<List<TimeSlotOptionDto>> GetActiveTimeSlotsAsync();
}
