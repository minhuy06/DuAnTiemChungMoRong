using System.Security.Claims;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Auth;

namespace WebsiteTCMR.Data.Services.Auth;

public interface IAuthService
{
    Task<ServiceResult<AuthUserDto>> ValidateLoginAsync(LoginRequestDto dto, bool staffOnly = false);
    Task<ServiceResult<object>> RegisterParentAsync(RegisterParentRequestDto dto);
    Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(string maTk);
    List<Claim> BuildUserClaims(AuthUserDto user);
}
