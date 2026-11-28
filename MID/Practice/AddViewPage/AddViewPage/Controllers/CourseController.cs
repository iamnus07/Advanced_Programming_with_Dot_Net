using Microsoft.AspNetCore.Mvc;

namespace AddViewPage.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult List()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
        
    }
}
