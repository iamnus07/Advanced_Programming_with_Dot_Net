using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Data;

namespace UniversityManagement.Controllers
{
    public class studentController (UniversityDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }
    }
}
