using FERP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FERP.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        [Route("Home/Error")]
        [Route("Home/Error/{statusCode:int}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int statusCode = 500)
        {
            Response.StatusCode = statusCode;

            if (statusCode == StatusCodes.Status404NotFound)
            {
                return View("NotFound");
            }

            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        public IActionResult TestError()
        {
            throw new Exception("Test exception");
        }
    }
}
