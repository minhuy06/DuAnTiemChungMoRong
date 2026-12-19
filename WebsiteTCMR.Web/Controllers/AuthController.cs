using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Auth;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Auth;
using WebsiteTCMR.Web.Models.Auth;

namespace WebsiteTCMR.Web.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectByRole(User.FindFirstValue(ClaimTypes.Role));
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _authService.ValidateLoginAsync(new LoginRequestDto
        {
            TenDangNhap = model.TenDangNhap,
            MatKhau = model.MatKhau
        }, staffOnly: true);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Response.Message);
            return View(model);
        }

        var user = result.Response.Data!;
        var claims = _authService.BuildUserClaims(user);
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = model.RememberMe
                ? DateTimeOffset.UtcNow.AddDays(7)
                : DateTimeOffset.UtcNow.AddHours(8),
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        return RedirectByRole(user.MaVaiTro);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    /// Điều hướng về trang làm việc mặc định theo vai trò nhân sự nội bộ.
    /// Các thành viên có thể cập nhật tên Controller/Action tương ứng khi hoàn thiện phân hệ.
    private IActionResult RedirectByRole(string? maVaiTro)
    {
        return maVaiTro switch
        {
            Roles.Admin => RedirectToAction("Index", "AdminUser"),
            Roles.LeTan => RedirectToAction("Index", "LichHen"),
            Roles.BacSiSangLoc => RedirectToAction("Index", "Screening"),
            Roles.BacSiTiem => RedirectToAction("Index", "Injection"),
            Roles.DieuDuong => RedirectToAction("Index", "PostVaccination"),
            Roles.CatalogManager => RedirectToAction("Index", "AdminCatalog"),
            _ => RedirectToAction("Index", "Home")
        };
    }
}
