using Microsoft.AspNetCore.Mvc;

namespace SamIt.Controllers
{
    public class ContactUsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
