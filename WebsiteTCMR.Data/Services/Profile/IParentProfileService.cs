using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Profile;

namespace WebsiteTCMR.Data.Services.Profile;

public interface IParentProfileService
{
    Task<ServiceResult<ParentProfileDto>> GetProfileAsync(string maTk);
    Task<ServiceResult<ParentProfileDto>> UpdateProfileAsync(string maTk, UpdateParentProfileDto dto);
    Task<ServiceResult<object>> ChangePasswordAsync(string maTk, ChangePasswordDto dto);
}