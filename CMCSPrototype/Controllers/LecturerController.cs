using Microsoft.AspNetCore.Mvc;

namespace CMCSPrototype.Controllers
{
    public class LecturerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
