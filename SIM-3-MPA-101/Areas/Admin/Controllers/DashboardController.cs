using Microsoft.AspNetCore.Mvc;

namespace SIM_3_MPA_101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }



    }
}
