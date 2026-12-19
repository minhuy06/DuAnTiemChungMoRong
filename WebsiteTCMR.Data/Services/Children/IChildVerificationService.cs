using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Data.Services.Children;

public interface IChildVerificationService
{
    Task<ServiceResult<List<ChildVerificationQueueItemDto>>> GetPendingAsync();
    Task<ServiceResult<ChildVerificationQueueItemDto>> VerifyAsync(string maNhanSu, string maHoSoTre);
}
