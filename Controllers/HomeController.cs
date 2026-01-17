using System.Diagnostics;
using DanaosProjectTest.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DanaosProjectTest.MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Students()
        {
            return View();
        }

        public IActionResult CoursesChart()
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
