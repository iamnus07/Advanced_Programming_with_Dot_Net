using Microsoft.AspNetCore.Mvc;

namespace AllReturnFunction.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult List()
        {
            ViewBag.Title = "Course List";
            ViewData["description"] = "This is a list of courses offered by the university.";
            return View();
        }
        public IActionResult Detail(int id)
        {
            ViewBag.Message = "This is course Detail for Course " + id;
            return View();

        }

        public IActionResult Check(int id)
        {
            if (id == 1)
            {
                return Json(new { id = 1, name = "Shuvo", dept = "cse" });
            }

            else if (id == 2)
            {
                return Redirect("https://www.aiub.edu");
            }

            else if (id == 3)
            {
                return RedirectToAction("Privacy", "Home");
            }
            else if (id == 4) 
            { 
                var cssFile = System.IO.File.ReadAllBytes("wwwroot/css/site.css");
                return File(cssFile, "text/css", "site.css");
            }
            else
            {
                return NotFound();
            }
        }
    }
}
