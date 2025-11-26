using Microsoft.AspNetCore.Mvc;

namespace SYS_App.Areas.Addmin.Controllers
{
    [Area("Admin")]
    public class AccountsController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
