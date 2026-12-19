using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

/// <summary>
/// Lớp nền dùng chung cho các Controller phân hệ lâm sàng để đọc thông tin nhân sự từ phiên đăng nhập.
/// </summary>
public abstract class ClinicalControllerBase : Controller
{
    protected string CurrentMaNhanSu => User.FindFirstValue(CurrentUserClaims.MaNhanSu) ?? string.Empty;
    protected string CurrentHoTen => User.FindFirstValue(CurrentUserClaims.HoTen) ?? User.Identity?.Name ?? string.Empty;
}
