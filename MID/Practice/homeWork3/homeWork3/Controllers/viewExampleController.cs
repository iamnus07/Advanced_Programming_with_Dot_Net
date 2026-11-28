using Microsoft.AspNetCore.Mvc;

namespace homeWork3.Controllers
{
    public class viewExampleController : Controller
    {
        public IActionResult Index(int p1,int p2)
        {
            ViewBag.Start=p1;
            ViewBag.End=p2;
            return View(5);
        }

        //zeneric type view/ strongly type view
        public IActionResult CheckData(int id)
        {
            switch(id)
            {
                case 1:
                    return View(5);

                case 2:
                    return View(5.5);
                
                case 3:
                    return View("CheckData","shuvo");
                    
                case 4:
                    return View(new {Name= "shuvo",id=5});
            }
            return View();
        }
    }
}
