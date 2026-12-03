using WebsiteTCMR.Shared.DTOs.Auth;

namespace WebsiteTCMR.Api.Services;

public interface IJwtTokenService
{
    AuthResponseDto GenerateToken(AuthUserDto user);
}
