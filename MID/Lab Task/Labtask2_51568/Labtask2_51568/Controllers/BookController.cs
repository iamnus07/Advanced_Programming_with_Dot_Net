using Labtask2_51568.Data;
using Labtask2_51568.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labtask2_51568.Controllers
{
    public class BookController (LibraryDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var books = _context.Books.ToList();
            return View(books);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Book());
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if(ModelState.IsValid == false)
            {
                return View(book);
            }
            else 
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                TempData["Success"]="Book created successfully!";
                return RedirectToAction("Index");
            }

             
        }

        public IActionResult Delete(int Bid)
        {
            var book = _context.Books.Find(Bid);
            if (book == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int Bid)
        {
            var books = _context.Books.Find(Bid);
            return View(books);

        }
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (ModelState.IsValid == false)
            {
                return View(book);
            }
            _context.Books.Update(book);
            _context.SaveChanges();
            TempData["Success"] = "Update";

            return RedirectToAction("Index");


        }

    }
}
