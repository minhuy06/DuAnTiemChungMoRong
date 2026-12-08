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
public class TiepNhanController : Controller
{
    private const int PageSize = 10;
    private readonly IReceptionService _receptionService;

    public TiepNhanController(IReceptionService receptionService)
    {
        _receptionService = receptionService;
    }

    private string CurrentMaNhanSu =>
        User.FindFirstValue(CurrentUserClaims.MaNhanSu) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? ngayHen, string? keyword, int pageQueue = 1, int pageRecords = 1)
    {
        var date = ngayHen.HasValue ? DateOnly.FromDateTime(ngayHen.Value) : DateOnly.FromDateTime(DateTime.Today);
        var queueAll = await _receptionService.GetWaitingQueueAsync(date, keyword);
        var recordsAll = await _receptionService.GetTodayRecordsAsync(date);

        var queue = PagedResult<ReceptionQueueItemDto>.From(queueAll, pageQueue, PageSize);
        var records = PagedResult<ReceptionRecordDto>.From(recordsAll, pageRecords, PageSize);

        ViewData["Title"] = "Tiếp nhận";
        ViewBag.NgayHen = date.ToString("yyyy-MM-dd");
        ViewBag.Keyword = keyword;
        ViewBag.Records = records.Items.ToList();
        ViewBag.QueuePager = PagerViewModel.From(queue.Page, queue.PageSize, queue.TotalItems, "pageQueue");
        ViewBag.RecordsPager = PagerViewModel.From(records.Page, records.PageSize, records.TotalItems, "pageRecords");
        ViewBag.QueueTotal = queue.TotalItems;
        ViewBag.RecordsTotal = records.TotalItems;
        return View(queue.Items.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(string id, DateTime? ngayHen)
    {
        var result = await _receptionService.CheckInAsync(id, CurrentMaNhanSu);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index), new { ngayHen = ngayHen?.ToString("yyyy-MM-dd") });
    }
}
