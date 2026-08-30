using Microsoft.AspNetCore.Mvc;

namespace Lab03.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
