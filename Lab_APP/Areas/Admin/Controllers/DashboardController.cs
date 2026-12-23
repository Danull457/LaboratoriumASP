using Lab_APP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace Lab_APP.Areas.Admin.Controllers;


    [Area("Admin")][Authorize(Policy = "AdminOnly")]
    public class DashboardController : Controller
    {
      
        private readonly RequestCounter _counter;

        public DashboardController(RequestCounter counter)
        {
            _counter = counter;
        }

        public IActionResult Index()
        {
            var topPaths = _counter.GetTop(5);

            return View(topPaths);
        }
    }
