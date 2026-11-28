using companyManagement.Data;
using companyManagement.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace companyManagement.Controllers
{
    public class empController(CompanyDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View(new Employee());

        }
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid == false)
            {
                return View(employee);
            }
            _context.Employees.Add(employee);
            _context.SaveChanges();

            TempData["Success"] = "Successfully Added";


            return RedirectToAction("Index");

        }

        public IActionResult Delete(int Eid)
        {
            var employee = _context.Employees.Find(Eid);
            if (employee == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int Eid)
        {
            var employee = _context.Employees.Find(Eid);
            return View(employee);

        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid == false)
            {
                return View(employee);  
            }
            _context.Employees.Update(employee);
            _context.SaveChanges();
            TempData["Success"] = "Update";

            return RedirectToAction("Index");


        }
    }
}
