using Microsoft.AspNetCore.Mvc;

namespace PhoneWebsite.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Me(int? id)
        {
            return View(id);
        }
    }
}
