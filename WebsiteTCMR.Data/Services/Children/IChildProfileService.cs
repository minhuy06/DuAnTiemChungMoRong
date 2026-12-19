using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Data.Services.Children;

public interface IChildProfileService
{
    Task<ServiceResult<List<ChildProfileDto>>> GetMyChildrenAsync(string maTk);
    Task<ServiceResult<ChildProfileDto>> GetByIdAsync(string maTk, string maHoSoTre);
    Task<ServiceResult<ChildProfileDto>> CreateAsync(string maTk, CreateChildProfileDto dto);
    Task<ServiceResult<ChildProfileDto>> UpdateAsync(string maTk, string maHoSoTre, UpdateChildProfileDto dto);
}
