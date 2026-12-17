using Microsoft.AspNetCore.Mvc;

namespace CSWMS.Controllers
{
    public class SparePartsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
