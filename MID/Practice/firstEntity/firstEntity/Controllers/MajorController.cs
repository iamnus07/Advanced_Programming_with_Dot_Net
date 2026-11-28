using firstEntity.Data;
using Microsoft.AspNetCore.Mvc;

namespace firstEntity.Controllers
{
    public class MajorController (Fall2627dbContext _context ) : Controller
    {
        public IActionResult Index()
        {
            var majors = _context.Majors.ToList();

            return View(majors);
        }
    }
}
