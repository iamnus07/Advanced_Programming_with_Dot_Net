using Microsoft.AspNetCore.Mvc;

namespace HomeWork2.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult List()
        {
            ViewBag.Title = "Student List";
            ViewData["Message"] = "Welcome to the Student List page!";
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewBag.Message = "Details for student with ID:"+ id;
            return View();
        }
    }
}
