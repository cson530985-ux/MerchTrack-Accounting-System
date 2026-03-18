using System.Diagnostics;
using MerchTrack.Models;
using Microsoft.AspNetCore.Mvc;

namespace MerchTrack.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirect authenticated users to their dashboard
            if (User.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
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