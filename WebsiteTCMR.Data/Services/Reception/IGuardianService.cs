using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public interface IGuardianService
{
    Task<ServiceResult<List<ParentLookupDto>>> SearchAsync(string keyword);
    Task<ServiceResult<ReceptionGuardianDto>> GetByMaKhachHangAsync(string maKhachHang);
    Task<ServiceResult<ReceptionGuardianDto>> UpdateAsync(ReceptionGuardianDto dto);
}
