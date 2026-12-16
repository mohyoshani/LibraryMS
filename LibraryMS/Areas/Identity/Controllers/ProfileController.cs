using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Areas.Identity.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
