using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.LeTan)]
public class ThanhToanController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Thanh toán hóa đơn";
        return View();
    }
}
