using Microsoft.AspNetCore.Mvc;

namespace themebabyname.Areas.Admin.Controllers
{
    public class SchoolController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
