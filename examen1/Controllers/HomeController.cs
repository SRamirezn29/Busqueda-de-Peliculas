using examen1.Filters;
using examen1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace examen1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [ClaimRequirement("principal")]
        public IActionResult Index(string Codigo)
        {
            if (!string.IsNullOrWhiteSpace(Codigo) && Codigo == "1")
            {
                ViewBag.Error = "Su sesion ha experidado";
            }
            return View();
        }
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Usuario"); //para que se redirija al contralor usuario
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
