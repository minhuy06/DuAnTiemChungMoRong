using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public interface IBillingService
{
    Task<List<InvoiceListItemDto>> GetInvoicesAsync(string? trangThai, string? keyword);
    Task<ServiceResult<InvoiceDetailDto>> GetInvoiceAsync(string maHoaDon);
    Task<ServiceResult<InvoiceDetailDto>> ConfirmPaymentAsync(string maHoaDon, string maNhanSu, ConfirmPaymentDto dto);
}
