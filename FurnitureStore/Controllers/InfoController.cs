using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Controllers
{
    public class InfoController : Controller
    {
        public IActionResult FAQ()
        {
            return View();
        }
    }
}