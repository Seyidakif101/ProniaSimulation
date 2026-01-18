using Microsoft.AspNetCore.Mvc;

namespace ProniaSimulation.Controllers
{
    public class ShopController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
