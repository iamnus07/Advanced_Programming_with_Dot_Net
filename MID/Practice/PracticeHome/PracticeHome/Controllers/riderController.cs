using Microsoft.AspNetCore.Mvc;
using PracticeHome.Models;

namespace PracticeHome.Controllers
{
    [Route("steadFast")]
    public class riderController : Controller
    {
        [HttpGet("riders")]
        public IActionResult Riders(riderModel model)
        {
            return View(model);
        }
    }
}
