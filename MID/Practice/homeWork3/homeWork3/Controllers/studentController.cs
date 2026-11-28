using Microsoft.AspNetCore.Mvc;

namespace homeWork3.Controllers
{
    public class studentController : Controller
    {
        public IActionResult studentList()
        {
            ViewBag.Title = "Student List";
            ViewData["description"] = "This is the student list page.";
            return View();
        }

        public IActionResult studentDetail(int id)
        {
            ViewBag.Title = "Student Detail";
            ViewData["Message"] = "This is the student detail page."+
                "The student ID is: " + id;
            return View();
        }

        //public IActionResult RouteCheck(int p1, int p2)
        //{
        //    return Content(p1.ToString() + " " + p2.ToString());
        //    //this is work only if the route consist 4 parametter

        //}

        //public IActionResult RouteCheck(int id)
        //{
        //    return Content(id.ToString());

        //}
    }
}
