using Microsoft.AspNetCore.Mvc;

namespace CMCSPrototype.Controllers
{
    public class CoordinatorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
