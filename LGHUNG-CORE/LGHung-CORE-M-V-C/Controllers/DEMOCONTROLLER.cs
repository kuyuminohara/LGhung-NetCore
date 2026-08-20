using Microsoft.AspNetCore.Mvc;

namespace LGHung_CORE_M_V_C.Controllers
{
    public class DEMOCONTROLLER : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
