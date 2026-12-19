using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebsiteTCMR.Data.Services.AdminUser;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.AdminUser;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminUserController : Controller
{
    private readonly IAdminUserService _adminUserService;

    public AdminUserController(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    private string CurrentMaTk =>
        User.FindFirstValue(CurrentUserClaims.MaTK) ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword, string? maVaiTro, string? trangThai)
    {
        var users = await _adminUserService.GetUsersAsync(keyword, maVaiTro, trangThai);
        var allRoles = await _adminUserService.GetRolesAsync(staffRolesOnly: false);

        ViewBag.Keyword = keyword;
        ViewBag.SelectedRole = maVaiTro;
        ViewBag.SelectedStatus = trangThai;
        ViewBag.Roles = new SelectList(allRoles, "MaVaiTro", "TenVaiTro", maVaiTro);

        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> CreateStaff()
    {
        await LoadStaffDropdownsAsync();
        return View(new CreateStaffUserDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStaff(CreateStaffUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadStaffDropdownsAsync(dto.MaVaiTro, dto.MaPhongPhuTrach);
            return View(dto);
        }

        var result = await _adminUserService.CreateStaffAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Response.Message);
            await LoadStaffDropdownsAsync(dto.MaVaiTro, dto.MaPhongPhuTrach);
            return View(dto);
        }

        TempData["SuccessMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditStaff(string id)
    {
        var result = await _adminUserService.GetStaffForEditAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        var dto = result.Response.Data!;
        await LoadStaffDropdownsAsync(dto.MaVaiTro, dto.MaPhongPhuTrach);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStaff(UpdateStaffUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadStaffDropdownsAsync(dto.MaVaiTro, dto.MaPhongPhuTrach);
            return View(dto);
        }

        var result = await _adminUserService.UpdateStaffAsync(dto, CurrentMaTk);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Response.Message);
            await LoadStaffDropdownsAsync(dto.MaVaiTro, dto.MaPhongPhuTrach);
            return View(dto);
        }

        TempData["SuccessMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditParent(string id)
    {
        var result = await _adminUserService.GetParentForEditAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Response.Message;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Response.Data!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditParent(UpdateParentUserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result = await _adminUserService.UpdateParentAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Response.Message);
            return View(dto);
        }

        TempData["SuccessMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string maTk)
    {
        var result = await _adminUserService.ToggleLockAsync(maTk, CurrentMaTk);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string maTk, string matKhauMoi, string returnAction = "EditStaff")
    {
        var result = await _adminUserService.ResetPasswordAsync(maTk, matKhauMoi);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] = result.Response.Message;

        var safeAction = returnAction == nameof(EditParent) ? nameof(EditParent) : nameof(EditStaff);
        return RedirectToAction(safeAction, new { id = maTk });
    }

    private async Task LoadStaffDropdownsAsync(string? selectedRole = null, string? selectedRoom = null)
    {
        var staffRoles = await _adminUserService.GetRolesAsync(staffRolesOnly: true);
        var rooms = await _adminUserService.GetActiveRoomsAsync();

        ViewBag.StaffRoles = new SelectList(staffRoles, "MaVaiTro", "TenVaiTro", selectedRole);
        ViewBag.Rooms = new SelectList(rooms, "MaPhong", "DisplayName", selectedRoom);
    }
}
