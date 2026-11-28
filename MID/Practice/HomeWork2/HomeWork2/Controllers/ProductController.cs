using Microsoft.AspNetCore.Mvc;

namespace HomeWork2.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult ProductList(string category, int id)
        {
            ViewBag.Category = category;
            ViewBag.Id = id;
            return View();
        }
    }
}
