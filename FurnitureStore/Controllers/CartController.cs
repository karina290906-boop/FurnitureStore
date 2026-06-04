using FurnitureStore.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FurnitureStore.Services;
using FurnitureStore.Data;

namespace FurnitureStore.Controllers
{

    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(
  ApplicationDbContext context,
  EmailService emailService)
        {
            _context = context;

            _emailService = emailService;
        }

     

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (cart != null)
            {
                var items = JsonConvert.DeserializeObject<List<CartItem>>(cart);

                return View(items);
            }

            return View(new List<CartItem>());
        }

        // ADD TO CART

        public IActionResult AddToCart(int id)
        {
            var furniture = _context.Furnitures.FirstOrDefault(x => x.Id == id);

            if (furniture == null)
            {
                return NotFound();
            }

            List<CartItem> cartItems;

            var cart = HttpContext.Session.GetString("Cart");

            if (cart == null)
            {
                cartItems = new List<CartItem>();
            }
            else
            {
                cartItems =
                    JsonConvert.DeserializeObject<List<CartItem>>(cart);
            }

            var existingItem =
                cartItems.FirstOrDefault(x => x.FurnitureId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    FurnitureId = furniture.Id,
                    Name = furniture.Name,
                    Price = furniture.Price,
                    Quantity = 1,
                    ImageUrl = furniture.ImageUrl
                });
            }

            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cartItems));

            TempData["Success"] =
                "Товар додано в кошик";

            return Redirect(Request.Headers["Referer"].ToString());
        }
        
        private readonly EmailService _emailService;
        public IActionResult Increase(int id)
        {
            var cart =
                HttpContext.Session.GetString("Cart");

            var items =
                JsonConvert.DeserializeObject<List<CartItem>>(cart);

            var item =
                items.FirstOrDefault(x => x.FurnitureId == id);

            if (item != null)
            {
                item.Quantity++;
            }

            HttpContext.Session.SetString(
                "Cart",
                JsonConvert.SerializeObject(items));

            return RedirectToAction("Index");
        }

        // DECREASE

        public IActionResult Decrease(int id)
        {
            var cart =
                HttpContext.Session.GetString("Cart");

            var items =
                JsonConvert.DeserializeObject<List<CartItem>>(cart);

            var item =
                items.FirstOrDefault(x => x.FurnitureId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    items.Remove(item);
                }
            }

            HttpContext.Session.SetString(
                "Cart",
                JsonConvert.SerializeObject(items));

            return RedirectToAction("Index");
        }

        // REMOVE

        public IActionResult Remove(int id)
        {
            var cart =
                HttpContext.Session.GetString("Cart");

            var items =
                JsonConvert.DeserializeObject<List<CartItem>>(cart);

            var item =
                items.FirstOrDefault(x => x.FurnitureId == id);

            if (item != null)
            {
                items.Remove(item);
            }

            HttpContext.Session.SetString(
                "Cart",
                JsonConvert.SerializeObject(items));

            TempData["Success"] =
                "Товар видалено з кошика";

            return RedirectToAction("Index");
        }
        public IActionResult Checkout()
        {
            var cart =
                HttpContext.Session.GetString("Cart");

            if (cart != null)
            {
                var items =
                    JsonConvert.DeserializeObject<List<CartItem>>(cart);

                return View(items);
            }

            return View(new List<CartItem>());
        }

        // CHECKOUT POST

        [HttpPost]
        public IActionResult Checkout(
    string Name,
    string Phone,
    string Email,
    string Address,
    string promoCode,
    string DeliveryType,
    string PaymentType)
        {
            var cart =
                HttpContext.Session.GetString("Cart");

            if (cart == null)
            {
                return RedirectToAction("Index");
            }

            var items =
                JsonConvert.DeserializeObject<List<CartItem>>(cart);

            decimal total = 0;

            foreach (var item in items)
            {
                total += item.Price * item.Quantity;
            }

            // PROMOCODE

            if (!string.IsNullOrEmpty(promoCode))
            {
                if (promoCode == "WELCOME10")
                {
                    total = total - (total * 0.10m);
                }
                else
                {
                    TempData["Error"] =
                        "Промокод недійсний";

                    return RedirectToAction("Checkout");
                }
            }

            var order = new Order
            {
                Name = Name,
                Phone = Phone,
                Address = Address,
                OrderDate = DateTime.Now,
                TotalPrice = total,
                Email = Email,

                DeliveryType = DeliveryType,
                PaymentType = PaymentType
            };

            foreach (var item in items)
            {
                var furniture = _context.Furnitures
                    .FirstOrDefault(x => x.Id == item.FurnitureId);

                if (furniture == null)
                    continue;

                if (furniture.QuantityInStock < item.Quantity)
                {
                    TempData["Error"] =
                        $"Товар {furniture.Name} відсутній у потрібній кількості.";

                    return RedirectToAction("Index");
                }

                furniture.QuantityInStock -= item.Quantity;
            }

            _context.Orders.Add(order);

            _context.SaveChanges();

            try
            {
                _emailService.SendEmail(
                    order.Email,
                    order.Name,
                    order.TotalPrice,
                    order.DeliveryType,
                    order.PaymentType,
                    order.Address
                );
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Success");
        }

        // SUCCESS

        public IActionResult Success()
        {
            return View();
        }
        
    }

}

