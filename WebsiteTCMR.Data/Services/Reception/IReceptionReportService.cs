using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public interface IReceptionReportService
{
    Task<RevenueReportDto> GetRevenueReportAsync(DateOnly tuNgay, DateOnly denNgay);
    Task<AppointmentStatsReportDto> GetAppointmentStatsAsync(DateOnly tuNgay, DateOnly denNgay);
}
