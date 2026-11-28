using homeWork3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace homeWork3.Controllers
{
    public class StudentRegisterController : Controller
    {
        public IActionResult Registration()
        {
            this.LoadSupportingData();

            return View(new StudentModel());

        }

        [HttpPost]
        public IActionResult Registration(StudentModel model)
        {
            this.LoadSupportingData();
            
            if (model.name == "shuvo") 
            {
                ModelState.AddModelError("", "shuvo");
            }

            if (ModelState.IsValid == false) 
            {
                return View(model);

            }
            else
            {
                return View("Success",model);
            }
            
        }

        public void LoadSupportingData() 
        {
            var genderList = new List<SelectListItem>();

            genderList.Add(new SelectListItem
            {
                Value = "Male",
                Text = "Male"

            });

            genderList.Add(new SelectListItem
            {
                Value = "Female",
                Text = "Female"

            });

            genderList.Add(new SelectListItem
            {
                Value = "Other",
                Text = "Other"

            });

            ViewBag.GenderList = genderList;

        }
    }

}
