using Microsoft.AspNetCore.Mvc;
using FurnitureStore.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace FurnitureStore.Controllers
{

    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            ViewBag.ProductsCount = _context.Furnitures.Count();

            ViewBag.OrdersCount = _context.Orders.Count();

            ViewBag.UsersCount = _userManager.Users.Count();

            return View();
        }

        public IActionResult Users()
        {
            var users = _userManager.Users.ToList();

            return View(users);
        }

        public IActionResult Orders()
        {
            var orders = _context.Orders
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(orders);
        }

        public IActionResult Products()
        {
            var products = _context.Furnitures.ToList();
            return View(products);
        }

        [HttpPost]
        public IActionResult ApproveReturn(int id)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id);

            if (order != null)
            {
                order.Status = "Повернення підтверджено";

                _context.SaveChanges();
            }

            return RedirectToAction("Orders");
        }
        [HttpPost]
        public IActionResult ChangeStatus(int id, string status)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id);

            if (order != null)
            {
                order.Status = status;

                _context.SaveChanges();
            }

            return RedirectToAction("Orders");
        }
    }


}