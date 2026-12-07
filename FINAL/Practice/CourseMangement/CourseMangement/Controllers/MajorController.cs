using DepartmentMangement.Data;
using DepartmentMangement.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Numerics;

namespace DepartmentMangement.Controllers
{
    public class MajorController(FinalDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var majors = _context.Majors.Include(m => m.Department).ToList();
            
            //var majors = _context.Majors.ToList().Where(e => e.PerCreditFee >= 8500).ToList();
            

            //var majors = _context.Majors.Where(e => e.TotalTuitionFee / e.TotalCredit >= 8500).ToList();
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

        /*https://localhost:7174/Major/DifferentResult?type=3*/

        public IActionResult DifferentResult(int type)
        {
            switch (type)
            {
                case 1:
                    var m1 = _context.Majors.ToList();
                    var c1 = m1.Where(e => e.TotalCredit > 140).ToList();
                    return Json(c1);
                case 2:
                    var m2 = _context.Majors;
                    var c2 = m2.Where(e => e.TotalCredit > 140).ToList();
                    return Json(c2);
                case 3:
                    //var m3 = _context.Majors.FirstOrDefault();
                    //var m3 = _context.Majors.FirstOrDefault(e => e.MajorId ==2)
                    var m3 = _context.Majors.FirstOrDefault(e => e.MajorName == "IPE");
                    //First or default null ebong first element return kore 
                    return Json(m3);
                case 4:
                    var m4 = _context.Majors.First();
                    //only first element return kore, jodi kono element na thake tahole exception throw kore.
                    return Json(m4);
                case 5:
                    var m5 = _context.Majors.SingleOrDefault(e => e.MajorId == 2);
                    //Single or default null ebong single element return kore . always implement in primary column
                    return Json(m5);
                case 6:
                    var m6 = _context.Majors.Single(e => e.MajorId == 2);
                    //Single only single element return kore, jodi kono element na thake tahole exception throw kore.
                    return Json(m6);
                case 7:
                    var m7 = _context.Majors.Count(e => e.TotalCredit > 140);
                    return Json(m7);

                case 8:
                    var m8 = _context.Majors.Max(e => e.TotalTuitionFee);
                    return Json(m8);
                case 9:
                    var m9 = _context.Majors.Min(e => e.TotalTuitionFee);
                    return Json(m9);
                case 10:
                    var m10 = _context.Majors.Average(e => e.TotalTuitionFee);
                    return Json(m10);
                case 11:
                    var m11 = _context.Majors.Sum(e => e.TotalTuitionFee);
                    return Json(m11);
                case 12:
                    var m12 = _context.Majors.Where(e => e.TotalCredit > 140).Sum(e => e.TotalTuitionFee);
                    return Json(m12);
                case 13:

                    //var m13 = _context.Majors.Where(e => e.TotalCredit > 140).Average(e => e.TotalTuitionFee);
                    var m13 = _context.Majors.Where(e => e.TotalCredit > 140).Select(e => new { e.MajorId, e.MajorName });

                    return Json(m13);


                default:
                    return NotFound();

            }


        }
        public IActionResult Different()
        {
            var majors = _context.Majors.AsNoTracking().FirstOrDefault(e => e.MajorId == 12);
            //daatabase change korbe na only update in user interface 
            if (majors != null)
            {
                majors.TotalCredit = majors.TotalCredit + 5;
            }

            var dept = _context.Departments.FirstOrDefault(e => e.DepartmentId == 1);
            //Change the Database
            if (dept != null)
            {
                dept.DepartmentName = "Updated  Name";
            }

            _context.SaveChanges();
            return Json("Success");


        }
    }
}
