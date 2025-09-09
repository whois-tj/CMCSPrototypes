using Microsoft.AspNetCore.Mvc;

namespace CMCSPrototype.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
