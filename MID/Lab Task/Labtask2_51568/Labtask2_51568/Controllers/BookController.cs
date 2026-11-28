using Labtask2_51568.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labtask2_51568.Controllers
{
    public class BookController : Controller
    {
        private readonly LibraryDbContext _context;

        public BookController(LibraryDbContext context)
        {
            _context = context;
        }

        
        public  IActionResult Index()
        {
            var books = _context.Books.ToList();
            return View(books);
        }
    }
}
