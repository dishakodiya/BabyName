using Microsoft.AspNetCore.Mvc;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AjxUserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
