using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Reception;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class HoSoPhuHuynhController : Controller
{
    private readonly IGuardianService _service;

    public HoSoPhuHuynhController(IGuardianService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index(string? keyword)
    {
        ViewData["Title"] = "Hồ sơ phụ huynh";
        ViewBag.Keyword = keyword;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string keyword)
    {
        var result = await _service.SearchAsync(keyword ?? string.Empty);
        if (!result.IsSuccess)
            return BadRequest(new { message = result.Response.Message });

        return Json(result.Response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var result = await _service.GetByMaKhachHangAsync(id);
        if (!result.IsSuccess || result.Response.Data == null)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        ViewData["Title"] = "Cập nhật hồ sơ phụ huynh";
        return View(result.Response.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ReceptionGuardianDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Cập nhật hồ sơ phụ huynh";
            return View(dto);
        }

        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess || result.Response.Data == null)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            ViewData["Title"] = "Cập nhật hồ sơ phụ huynh";
            return View(dto);
        }

        TempData["SuccessMessage"] = "Cập nhật hồ sơ phụ huynh thành công.";
        return RedirectToAction(nameof(Edit), new { id = dto.MaKhachHang });
    }
}
