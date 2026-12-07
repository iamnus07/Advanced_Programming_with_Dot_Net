using DepartmentMangement.Data;
using DepartmentMangement.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace DepartmentMangement.Controllers
{
    public class DepartmentController(FinalDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var departments = _context.Departments.Include(d => d.Majors).ToList();
            return View(departments);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View(new Department());

        }
        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid == false)
            {
                return View(department);
            }
            _context.Departments.Add(department );
            _context.SaveChanges();

            TempData["Success"] = "Successfully Added";


            return RedirectToAction("Index");

        }

        public IActionResult Delete(int Did)
        {
            var department = _context.Departments.Find(Did);
            if (department == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int Did)
        {
            var department = _context.Departments.Find(Did);
            return View(department);

        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid == false)
            {
                return View(department);
            }
            _context.Departments.Update(department);
            _context.SaveChanges();
            TempData["Success"] = "Update";

            return RedirectToAction("Index");


        }
    }
}
