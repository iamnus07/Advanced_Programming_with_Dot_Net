using Microsoft.AspNetCore.Mvc;
using ProductManagement.Data;
using ProductManagement.Data.Entities;
using static System.Net.Mime.MediaTypeNames;

namespace ProductManagement.Controllers
{
    public class ProductController(StoreDbContext  _context) : Controller
    {
        public IActionResult Index()
        {
            var employees = _context.Products.ToList();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View(new Product());

        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid == false)
            {
                return View(product);
            }
            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["Success"] = "Successfully Added";


            return RedirectToAction("Index");

        }

        public IActionResult Delete(int Pid)
        {
            var product = _context.Products.Find(Pid);
            if (product == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int Pid)
        {
            var product = _context.Products.Find(Pid);
            return View(product);

        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid == false)
            {
                return View(product);
            }
            _context.Products.Update(product);
            _context.SaveChanges();
            TempData["Success"] = "Update";

            return RedirectToAction("Index");


        }
    }
}
