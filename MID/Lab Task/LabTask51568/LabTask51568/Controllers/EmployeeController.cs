using LabTask51568.Models;
using Microsoft.AspNetCore.Mvc;


namespace LabTask51568.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult EmployeeRegister()
        {
            return View(new EmployeeModel());
        }

        [HttpPost]
        public IActionResult EmployeeRegister(EmployeeModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.SuccessMessage = "Employee registered successfully!";
            }

            return View(model);
        }
    }

}
