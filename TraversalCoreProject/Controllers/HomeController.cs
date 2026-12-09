using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TraversalCoreProject.Models;

namespace TraversalCoreProject.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // logger sayesinde örneðin /Home/Index sayfasý çaðýrýldýðýnda output kýsmýnda aþaðýdaki bilgi yer alacak
           _logger.LogInformation("Index sayfasý çaðrýldý");
           _logger.LogError("Error log çaðrýldý");
            return View();
        }

        public IActionResult Privacy()
        {
            DateTime date = Convert.ToDateTime(DateTime.Now.ToLongDateString());
            _logger.LogInformation(date + "Privacy sayfasý çaðrýldý.");  // output ekranýnda date bilgisiyle birlikte mesaj gelecek
            return View();
        }
        public IActionResult Test()
        {
            _logger.LogInformation("Test sayfasý çaðrýldý.");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
