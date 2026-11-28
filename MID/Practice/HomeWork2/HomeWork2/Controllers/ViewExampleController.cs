using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace HomeWork2.Controllers
{
    public class ViewExampleController : Controller
    {
        public IActionResult Index(int p1, int p2)
        {
            ViewBag.Start = p1;
            ViewBag.End = p2;

            return View(5);
        }

        public IActionResult CheckData(int id)
        {
            switch (id)
            {
                case 1:
                    return View(5);
                case 2:
                    return View(5.5);
                case 3:
                    return View("checkdata","jahid");
                
            }
            return View();

            

        }


    }
}