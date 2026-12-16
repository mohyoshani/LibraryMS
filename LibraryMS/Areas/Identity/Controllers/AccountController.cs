using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Areas.Identity.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
