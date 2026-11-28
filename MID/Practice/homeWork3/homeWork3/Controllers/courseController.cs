using Microsoft.AspNetCore.Mvc;

namespace homeWork3.Controllers
{
    [Route("subjects")]
    public class courseController : Controller
    {
        [Route("list")]
        public IActionResult CourseList()
        {
            ViewBag.Title = "All Courses";
            return View();
        }
        [Route("details/{id:int}")]
        public IActionResult CourseDetail(int id)
        {
            ViewBag.Message = "This is detail Of Course" + id;
            return View();
        }

        [Route("search")]
        public IActionResult CheckKeyword(string keyword)
        {
            ViewBag.Keyword = keyword;
            return View();

        }
        [Route("GetDay/{year:int:min(2026):max(9999)}/{month:int:min(1):max(12)}/{day:int:max(31):min(1)}")]
        public IActionResult GetDayOfMonth(int year, int month, int day)
        {
            return Content("this is the get day of fuction return");
            
        }
    }
}
