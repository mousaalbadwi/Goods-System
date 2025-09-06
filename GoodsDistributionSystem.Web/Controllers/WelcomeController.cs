using Microsoft.AspNetCore.Mvc;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class WelcomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
