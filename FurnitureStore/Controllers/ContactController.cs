using Microsoft.AspNetCore.Mvc;
using FurnitureStore.Models;
using FurnitureStore.Services;

namespace FurnitureStore.Controllers
{
    public class ContactController : Controller
    {
        private readonly EmailService _emailService;

        public ContactController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Index(ContactForm model)
        {
            if (ModelState.IsValid)
            {
                Console.WriteLine("Починаємо відправку листа");

                _emailService.SendEmail(
                    "meblivmagazin37@gmail.com",
                    model.Name,
                    0,
                    "Контактна форма",
                    "Повідомлення",
                    model.Message);

                Console.WriteLine("Лист відправлено");

                ViewBag.Success = true;
            }

            return View();
        }
    }
}