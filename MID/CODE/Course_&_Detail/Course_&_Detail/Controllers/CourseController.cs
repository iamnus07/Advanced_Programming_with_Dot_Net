using Microsoft.AspNetCore.Mvc;

namespace Course___Detail.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult List()
        {
            return Content("This is your Course page");
        }

        public IActionResult Detail()
        {
            return Content("This course detail page");
        }
    }
}
