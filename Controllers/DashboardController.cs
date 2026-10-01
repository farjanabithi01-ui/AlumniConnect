using Microsoft.AspNetCore.Mvc;

namespace AlumniNetworking.Web.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}