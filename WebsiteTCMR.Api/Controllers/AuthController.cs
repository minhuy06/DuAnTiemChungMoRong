using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Api.Services;
using WebsiteTCMR.Data.Services.Auth;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Auth;
using WebsiteTCMR.Shared.DTOs.Common;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IAuthService authService, IJwtTokenService jwtTokenService)
    {
        _authService = authService;
        _jwtTokenService = jwtTokenService;
    }

    /// Đăng nhập cổng Khách hàng / Phụ huynh và nhận JWT Access Token.
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.ValidateLoginAsync(dto, staffOnly: false);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.Response);

        var tokenData = _jwtTokenService.GenerateToken(result.Response.Data!);
        return Ok(ApiResponse<AuthResponseDto>.Ok(tokenData, result.Response.Message));
    }

    /// Đăng ký tài khoản mới cho Phụ huynh / Người giám hộ.
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterParentRequestDto dto)
    {
        var result = await _authService.RegisterParentAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.Response);

        return StatusCode(StatusCodes.Status201Created, result.Response);
    }

    /// Lấy thông tin người dùng hiện tại từ JWT Token.
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var maTk = User.FindFirstValue(CurrentUserClaims.MaTK)
                   ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(maTk))
            return Unauthorized(ApiResponse<AuthUserDto>.Fail("Không xác định được tài khoản từ token."));

        var result = await _authService.GetCurrentUserAsync(maTk);
        return StatusCode(result.StatusCode, result.Response);
    }
}
