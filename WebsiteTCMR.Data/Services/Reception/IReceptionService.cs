using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public interface IReceptionService
{
    Task<List<ReceptionQueueItemDto>> GetWaitingQueueAsync(DateOnly? ngayHen, string? keyword);
    Task<List<ReceptionRecordDto>> GetTodayRecordsAsync(DateOnly? ngayHen);
    Task<ServiceResult<ReceptionRecordDto>> CheckInAsync(string maLichHen, string maNhanSuLeTan);
}
