using CodeFirst.Student;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirst.Controllers
{
    public class DepartmentController(cfaDBContext _context) : Controller
    {
        public IActionResult Index()
        {
            var Departments = _context.Departments.ToList();
            return View(Departments);
        }
    }
}
