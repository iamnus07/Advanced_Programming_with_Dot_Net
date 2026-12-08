using FinalLabManual1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace FinalLabManual1.Controllers
{
    public class EmployeeController (LabManualDBContext _context): Controller
    {
        public IActionResult Index()
        {
            var emp = _context.Employees.Include(e => e.Department).ToList();
            return View(emp);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DepartmentsList = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            ModelState.Remove("Department");
            if(!ModelState.IsValid)
            {
                ViewBag.DepartmentsList = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
                return View(employee);
            }
            else
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
        }

    }
}
