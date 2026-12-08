using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class LichHenController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Lịch hẹn";
        return View();
    }
}
