using Core.AuthorService;
using Microsoft.AspNetCore.Mvc;

namespace AdminBookStore.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AuthorService _authorService;
        public AuthorController(AuthorService authorService)
        {
            _authorService = authorService;
        }






        public async Task<IActionResult> Index()
        {
            return View(await _authorService.GetAllAuthor());
        }
    }
}
