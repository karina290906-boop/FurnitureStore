using System.Diagnostics;
using FurnitureStore.Models;
using Microsoft.AspNetCore.Mvc;
using FurnitureStore;
using FurnitureStore.Data;
using FurnitureStore.Data;

namespace FurnitureStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var items = _context.Furnitures.ToList();
            return View(items);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contacts()
{
    return View();
}

        public IActionResult FAQ()
        {
            return View();
        }
    }

}