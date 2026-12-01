using DepartmentMangement.Data;
using DepartmentMangement.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentMangement.Controllers
{
    public class MajorController(FinalDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var majors = _context.Majors.Where(e => e.TotalTuitionFee / e.TotalCredit >= 8500).ToList();
            //tolist function er kaj hocche query ta ke list e convert kora.
            //mane jodi kono query result thake tahole setake list e convert kore return korbe. 

            //where function er kaj hocche query ta ke filter kora.
            //mane jodi kono condition thake tahole setake filter kore return korbe.


            return View(majors);
        }

        public IActionResult Details(int Mid)
        {
            var major = _context.Majors.Find(Mid);
            //find function er kaj hocche kono specific id er major ke ber kora.
            //maane jodi kono specific id er major thake tahole setake return korbe.
            //jodi na thake tahole null return korbe.
            if (major == null)
            {
                return NotFound();
            }
            return View(major);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Major());

        }
        [HttpPost]
        public IActionResult Create(Major major)
        {
            if (ModelState.IsValid == false)
            {
                return View(major);
            }
            _context.Majors.Add(major);
            //add function er kaj hocche kono specific major ke database e add kora.
            _context.SaveChanges();
            //savechanges function er kaj hocche database e changes save kora.
            //mane jodi kono changes thake tahole setake database e save kore.
            TempData["Success"] = "Successfully Added";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int Mid)
        {
            var major = _context.Majors.Find(Mid);
            if (major == null)
            {
                return NotFound();
            }
            return View(major);
        }
        [HttpPost]
        public IActionResult Edit(Major major)
        {
            if (ModelState.IsValid == false)
            {
                return View(major);
            }
            _context.Majors.Update(major);
            //update function er kaj hocche kono specific major er information ke update kora.
            _context.SaveChanges();
            TempData["Success"] = "Successfully Updated";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Mid)
        {
            var major = _context.Majors.Find(Mid);
            if (major == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.Majors.Remove(major);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");
        }
    }
}
