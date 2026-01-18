using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProniaSimulation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
