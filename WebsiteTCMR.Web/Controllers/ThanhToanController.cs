using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Reception;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Common;
using WebsiteTCMR.Shared.DTOs.Reception;
using WebsiteTCMR.Web.Models;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class ThanhToanController : Controller
{
    private const int PageSize = 10;
    private readonly IBillingService _billingService;

    public ThanhToanController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    private string CurrentMaNhanSu =>
        User.FindFirstValue(CurrentUserClaims.MaNhanSu) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(string? trangThai, string? keyword, int page = 1)
    {
        var all = await _billingService.GetInvoicesAsync(trangThai, keyword);
        var paged = PagedResult<InvoiceListItemDto>.From(all, page, PageSize);
        ViewData["Title"] = "Thanh toán hóa đơn";
        ViewBag.TrangThai = trangThai;
        ViewBag.Keyword = keyword;
        ViewBag.Pager = PagerViewModel.From(paged.Page, paged.PageSize, paged.TotalItems);
        return View(paged.Items.ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var result = await _billingService.GetInvoiceAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = $"Hóa đơn {id}";
        return View(result.Response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Print(string id)
    {
        var result = await _billingService.GetInvoiceAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = $"In biên lai {id}";
        return View(result.Response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(string id, ConfirmPaymentDto dto)
    {
        var result = await _billingService.ConfirmPaymentAsync(id, CurrentMaNhanSu, dto);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        if (result.IsSuccess)
            return RedirectToAction(nameof(Print), new { id });
        return RedirectToAction(nameof(Details), new { id });
    }
}
