using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Data.Services.Clinical;

public interface IImmunizationBookService
{
    Task<ServiceResult<List<ParentChildSummaryDto>>> GetMyChildrenAsync(string maTk);
    Task<List<VaccineOptionDto>> GetVaccinesForFilterAsync();
    Task<ServiceResult<List<ImmunizationHistoryItemDto>>> GetHistoryAsync(string maTk, ImmunizationHistoryFilterDto filter);
    Task<ServiceResult<ImmunizationHistoryDetailDto>> GetHistoryDetailAsync(string maTk, string maThucHienTiem);
    Task<ServiceResult<QrCertificateVerifyDto>> VerifyCertificateByQrAsync(string code);
}
