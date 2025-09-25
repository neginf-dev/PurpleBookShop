using Microsoft.AspNetCore.Mvc;

namespace PurpleBookStore.Controllers
{
    public class AuthorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
