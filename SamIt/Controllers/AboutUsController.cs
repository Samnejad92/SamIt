using Microsoft.AspNetCore.Mvc;

namespace SamIt.Controllers
{
    public class AboutUsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
