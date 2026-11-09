using Microsoft.AspNetCore.Mvc;

namespace Lab_APP.Areas.Admin.Controllers;


    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
