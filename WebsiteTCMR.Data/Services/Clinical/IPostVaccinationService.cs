using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Clinical;

namespace WebsiteTCMR.Data.Services.Clinical;

public interface IPostVaccinationService
{
    Task<List<MonitoringQueueItemDto>> GetMonitoringQueueAsync(
        string? maPhongTheoDoi,
        string? keyword,
        string? trangThai);

    Task<ServiceResult<MonitoringDetailDto>> GetMonitoringDetailAsync(string maHoSoTheoDoi);
    Task<ServiceResult<MonitoringDetailDto>> SaveEvaluationAsync(string maNhanSu, SaveMonitoringEvaluationDto dto);
    Task<ServiceResult<string>> CreateEmergencyTransferReportAsync(string maNhanSu, CreateEmergencyTransferReportDto dto);
    Task<ServiceResult<EmergencyReportPrintDto>> GetEmergencyReportPrintAsync(string maDanhGia);
    Task<ServiceResult<CertificatePrintDto>> GetOrIssueCertificatePrintAsync(
        string maNhanSu,
        IssueCertificateRequestDto dto,
        string? verificationBaseUrl = null);
    Task<ClinicalReportDto> GetClinicalReportAsync(ClinicalReportFilterDto filter);
}
