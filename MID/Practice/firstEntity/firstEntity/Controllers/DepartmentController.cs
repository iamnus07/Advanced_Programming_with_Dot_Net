using firstEntity.Data;
using firstEntity.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace firstEntity.Controllers
{
    public class DepartmentController(Fall2627dbContext _context) : Controller
    {
        //private Fall2627dbContext _context;
        //public DepartmentController(Fall2627dbContext context)
        //{
        //    _context = context;
        //}
        public IActionResult Index()
        {
            var testData = _context.TestTables.ToList();
            return View(testData);
        }

        public IActionResult Delete(int Did)
        {
            var test = _context.TestTables.Find(Did);
            if (test == null)
            {
                TempData["Error"] = "Invalid Id";
            }
            else
            {
                _context.TestTables.Remove(test);
                _context.SaveChanges();
                TempData["Success"] = "Successfully Deleted";
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TestTable());


        }

        [HttpPost]
        public IActionResult Create(TestTable test)
        {
            if (ModelState.IsValid == false)
            { 
                return View(test);
            }
            _context.TestTables.Add(test);
            _context.SaveChanges();

            TempData["Success"] = "Successfully Added";


            return RedirectToAction ( "Index");

        }
        [HttpGet]
        public IActionResult Edit(int Did)
        {
            var test = _context.TestTables.Find(Did);
            return View(test);

        }
        [HttpPost]
        public IActionResult Edit(TestTable test)
        {
            if (ModelState.IsValid == false)
            {
                return View(test);

            }
            _context.TestTables.Update(test);
            _context.SaveChanges();
            TempData["Success"] = "Update";

            return RedirectToAction("Index");


        }
    }
}