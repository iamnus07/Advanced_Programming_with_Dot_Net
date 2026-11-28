using Microsoft.AspNetCore.Mvc;

namespace HomeWork2.Controllers
{
    public class StudentRegister : Controller
    {
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(string name, int age)
        {
            return View();
        }
    }
}
