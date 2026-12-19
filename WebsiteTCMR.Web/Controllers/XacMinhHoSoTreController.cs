using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Children;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Children;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public sealed class XacMinhHoSoTreController : Controller
{
    private readonly IChildVerificationService _verificationService;

    public XacMinhHoSoTreController(IChildVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    private string CurrentMaNhanSu =>
        User.FindFirstValue(CurrentUserClaims.MaNhanSu) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _verificationService.GetPendingAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return View(new List<ChildVerificationQueueItemDto>());
        }

        ViewData["Title"] = "Xác minh hồ sơ trẻ";
        return View(result.Response.Data ?? new List<ChildVerificationQueueItemDto>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(string id)
    {
        var result = await _verificationService.VerifyAsync(CurrentMaNhanSu, id);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index));
    }
}
