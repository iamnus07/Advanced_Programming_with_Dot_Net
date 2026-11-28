using Microsoft.AspNetCore.Mvc;

namespace HomeWork2.Controllers
{
    [Route("courses")]
    public class CourseController : Controller
    {
        [Route("")]
        public IActionResult CourseList()
        {
            ViewBag.Title = "Course List";
            return View();
        }

        [Route("details/{id:int}")]
        public IActionResult CourseDetails(int id)
        {
            ViewBag.Message = "Details for course with ID: " + id;
            return View();
        }
        [Route("search")]
        public IActionResult Search(string keyword)
        {
            ViewBag.Keyword = keyword;
            return View();
        }
    }
}
