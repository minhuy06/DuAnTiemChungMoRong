using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Appointments;

namespace WebsiteTCMR.Data.Services.Appointments;

public interface IAppointmentService
{
    Task<ServiceResult<List<AppointmentDto>>> GetMyAppointmentsAsync(string maTk);
    Task<ServiceResult<AppointmentDto>> CreateAsync(string maTk, CreateAppointmentDto dto);
    Task<ServiceResult<AppointmentDto>> UpdateAsync(string maTk, string maLichHen, UpdateAppointmentDto dto);
    Task<ServiceResult<AppointmentDto>> CancelAsync(string maTk, string maLichHen, CancelAppointmentDto dto);
    Task<ServiceResult<List<VaccineOptionDto>>> GetVaccinesAsync();
    Task<ServiceResult<List<SlotOptionDto>>> GetSlotsAsync(DateTime ngayHen);
    Task<ServiceResult<List<FacilityOptionDto>>> GetFacilitiesAsync(DateTime ngayHen, string maKhungGio);
}
