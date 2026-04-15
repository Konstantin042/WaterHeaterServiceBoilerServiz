using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace WaterHeaterService.Controllers
{
    /// <summary>
    /// Home controller - main entry point of the application
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Displays the home page
        /// </summary>
        public IActionResult Index()
        {
            // If user is authenticated, redirect to appropriate dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Administrator"))
                {
                    return RedirectToAction("Index", "ServiceRequest");
                }
                else if (User.IsInRole("Tech"))
                {
                    return RedirectToAction("MyRequests", "ServiceRequest");
                }
                else if (User.IsInRole("Customer"))
                {
                    return RedirectToAction("MyRequests", "ServiceRequest");
                }
            }

            return View();
        }

        /// <summary>
        /// Displays the privacy page
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Displays error page
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    /// <summary>
    /// Error view model
    /// </summary>
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
