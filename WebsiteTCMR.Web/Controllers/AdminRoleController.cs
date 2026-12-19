using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Web.Models;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminRoleController : Controller
{
    private readonly AppDbContext _db;
    public AdminRoleController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var roles = await _db.TbVaiTro.AsNoTracking().OrderBy(r => r.MaVaiTro)
            .Select(r => new RoleEditViewModel { MaVaiTro = r.MaVaiTro, TenVaiTro = r.TenVaiTro, MoTa = r.MoTa, TrangThai = r.TrangThai, SoTaiKhoan = r.TbTaiKhoan.Count })
            .ToListAsync();
        return View("~/Views/AdminUser/Roles.cshtml", roles);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await _db.TbVaiTro.AsNoTracking().Where(r => r.MaVaiTro == id)
            .Select(r => new RoleEditViewModel { MaVaiTro = r.MaVaiTro, TenVaiTro = r.TenVaiTro, MoTa = r.MoTa, TrangThai = r.TrangThai, SoTaiKhoan = r.TbTaiKhoan.Count })
            .FirstOrDefaultAsync();
        return role == null ? NotFound() : View("~/Views/AdminUser/EditRole.cshtml", role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RoleEditViewModel model)
    {
        var role = await _db.TbVaiTro.FirstOrDefaultAsync(r => r.MaVaiTro == model.MaVaiTro);
        if (role == null) return NotFound();
        model.SoTaiKhoan = await _db.TbTaiKhoan.CountAsync(a => a.MaVaiTro == role.MaVaiTro);
        if (!ModelState.IsValid) return View("~/Views/AdminUser/EditRole.cshtml", model);
        var name = model.TenVaiTro.Trim();
        if (await _db.TbVaiTro.AnyAsync(r => r.MaVaiTro != role.MaVaiTro && r.TenVaiTro == name))
        {
            ModelState.AddModelError(nameof(model.TenVaiTro), "Tên vai trò đã được sử dụng.");
            return View("~/Views/AdminUser/EditRole.cshtml", model);
        }
        role.TenVaiTro = name;
        role.MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim();
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật thông tin vai trò.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var role = await _db.TbVaiTro.FirstOrDefaultAsync(r => r.MaVaiTro == id);
        if (role == null) return NotFound();
        if (role.MaVaiTro == Roles.Admin)
        {
            TempData["ErrorMessage"] = "Không thể ngừng vai trò Quản trị viên.";
            return RedirectToAction(nameof(Index));
        }
        if (role.TrangThai == "Hoạt động" && await _db.TbTaiKhoan.AnyAsync(a => a.MaVaiTro == id))
        {
            TempData["ErrorMessage"] = "Không thể ngừng vai trò đang được gán cho tài khoản. Hãy chuyển các tài khoản sang vai trò khác trước.";
            return RedirectToAction(nameof(Index));
        }
        role.TrangThai = role.TrangThai == "Hoạt động" ? "Ngừng hoạt động" : "Hoạt động";
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã chuyển trạng thái vai trò {role.TenVaiTro} thành {role.TrangThai}.";
        return RedirectToAction(nameof(Index));
    }
}
