using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Appointments;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public interface IReceptionAppointmentService
{
    Task<List<ReceptionAppointmentListItemDto>> GetAppointmentsAsync(DateOnly? ngayHen, string? trangThai, string? keyword);
    Task<ServiceResult<List<ParentLookupDto>>> SearchParentsAsync(string keyword);
    Task<ServiceResult<ReceptionAppointmentListItemDto>> GetByIdAsync(string maLichHen);
    Task<ServiceResult<ReceptionAppointmentListItemDto>> CreateAtCounterAsync(CreateCounterAppointmentDto dto);
    Task<ServiceResult<ReceptionAppointmentListItemDto>> UpdateAtCounterAsync(UpdateCounterAppointmentDto dto);
    Task<ServiceResult<ReceptionAppointmentListItemDto>> ConfirmAsync(string maLichHen);
    Task<ServiceResult<ReceptionAppointmentListItemDto>> CancelAsync(string maLichHen, CancelCounterAppointmentDto dto);
    Task<ServiceResult<List<VaccineOptionDto>>> GetVaccinesAsync();
    Task<ServiceResult<List<SlotOptionDto>>> GetSlotsAsync(DateTime ngayHen, bool relaxLockDays = true);
    Task<ServiceResult<List<FacilityOptionDto>>> GetFacilitiesAsync(DateTime ngayHen, string maKhungGio);
}
