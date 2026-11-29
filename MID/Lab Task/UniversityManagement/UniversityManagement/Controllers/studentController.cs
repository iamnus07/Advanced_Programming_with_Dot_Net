using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Data;
using UniversityManagement.Data.Entities;

namespace UniversityManagement.Controllers
{
    public class studentController (UniversityDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            
            return View(new Student());

        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid == false)
            {
                return View(student);
            }
            _context.Students.Add(student);
            _context.SaveChanges();

            TempData["Success"] = "Successfully Added";


            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int Sid)
        {
            var student = _context.Students.Find(Sid);
            if (student == null)
            {
                TempData["Error"] = "Invalid Id";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid == false)
            {
                return View(student);
            }
            _context.Students.Update(student);
            _context.SaveChanges();
            TempData["Success"] = "Successfully Updated";
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int Sid)
        {
            var student = _context.Students.Find(Sid);
            if (student == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");
        }


    }
}
