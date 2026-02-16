using Microsoft.AspNetCore.Mvc;
using Ass4.Services;

namespace Ass4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IGreetingService _greetingService;

        // Inject BOTH configuration & service
        public HomeController(
            IConfiguration configuration,
            IGreetingService greetingService)
        {
            _configuration = configuration;
            _greetingService = greetingService;
        }

        public IActionResult Index()
        {
            // Read config values
            ViewBag.AppName = _configuration["AppSettings:AppName"];
            ViewBag.Environment = _configuration["AppSettings:Environment"];

            // Service message
            ViewBag.Greeting = _greetingService.GetGreeting();

            return View();
        }
    }
}
