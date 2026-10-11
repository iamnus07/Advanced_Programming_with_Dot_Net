using Microsoft.AspNetCore.Mvc;

namespace HomeWork.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Student_List()

        {
            ViewBag.Title = "Student List";
            ViewData["description"] = "This is the student list page.";
            
            return View();
        }

        public IActionResult Student_Details(int id)
        {
            ViewData["Title"]= "Student Details";
            ViewBag.Message="This is the student details page for student " + id;
            return View();
        }

    }
}
