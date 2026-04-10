using Microsoft.AspNetCore.Mvc;

namespace SmartFITBackend.Controllers
{
    public class ActivePlansController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
