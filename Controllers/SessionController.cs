using Microsoft.AspNetCore.Mvc;
namespace Car_Rental_System.Controllers
{
    public class SessionController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.CustomerName = HttpContext.Session.GetString("CustomerName");
            return View();
        }

        [HttpPost]
        public IActionResult Save(string customerName)
        {
            HttpContext.Session.SetString("CustomerName", customerName);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("CustomerName");

            return RedirectToAction("Index");
        }
    }
}