using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using WebsiteTCMR.Data.Services.Auth;
using WebsiteTCMR.Shared.DTOs.Auth;

namespace WebsiteTCMR.Api.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _config;
    private readonly IAuthService _authService;

    public JwtTokenService(IConfiguration config, IAuthService authService)
    {
        _config = config;
        _authService = authService;
    }

    public AuthResponseDto GenerateToken(AuthUserDto user)
    {
        var claims = _authService.BuildUserClaims(user);
        var expireMinutes = _config.GetValue<int>("Jwt:ExpireMinutes", 120);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expireMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: creds);

        return new AuthResponseDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAtUtc,
            User = user
        };
    }
}
