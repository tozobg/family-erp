using Microsoft.AspNetCore.Mvc;

namespace FERP.Areas.Admin.Controllers
{
    public class DashboardController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}