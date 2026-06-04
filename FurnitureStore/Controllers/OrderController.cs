using FurnitureStore.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;

namespace FurnitureStore.Controllers
{
    public class OrderController : Controller
    {
        private readonly OldApplicationDbContext _context;

        public OrderController(OldApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Checkout()
        {
            return View();

        }

       
        [HttpPost]
        public IActionResult Checkout(Order order, string? promoCode)
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (cart != null)
            {
                var items = JsonConvert.DeserializeObject<List<CartItem>>(cart);

                decimal total = items.Sum(x => x.Price * x.Quantity);

                // ПРОМОКОД

                if (!string.IsNullOrEmpty(promoCode))
                {
                    if (promoCode == "WELCOME10")
                    {
                        total = total - (total * 0.10m);

                        TempData["Success"] = "Промокод успішно застосовано!";
                    }
                    else
                    {
                        TempData["Error"] = "Промокод недійсний";

                        return View(order);
                    }
                }

                order.TotalPrice = total;

                order.OrderDate = DateTime.Now;

                foreach (var item in items)
                {
                    var furniture = _context.Furnitures
                        .FirstOrDefault(x => x.Id == item.FurnitureId);

                    if (furniture == null)
                    {
                        Console.WriteLine("Товар не знайдено");
                        continue;
                    }

                    Console.WriteLine(
                        $"Було на складі: {furniture.QuantityInStock}");

                    furniture.QuantityInStock -= item.Quantity;

                    Console.WriteLine(
                        $"Стало на складі: {furniture.QuantityInStock}");
                }

                _context.Orders.Add(order);

                _context.SaveChanges();

                HttpContext.Session.Remove("Cart");
            }

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }

        [Authorize]
        public IActionResult MyOrders()
        {
            var email = User.Identity?.Name;

            var orders = _context.Orders
                .Where(x => x.Email == email)
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(orders);
        }

        [Authorize]
        public IActionResult ReturnOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id);

            if (order != null)
            {
                order.Status = "Повернення оформлено";

                _context.SaveChanges();
            }

            return RedirectToAction(nameof(MyOrders));
        }
    }
}