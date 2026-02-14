using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class JobsController : Controller
    {
        // Adayların tüm ilanları gördüğü ana sayfa (Landing Page)
        public IActionResult Index()
        {
            return View();
        }

        // Başvuru Formu Sayfası
        [HttpGet]
        public IActionResult Apply(int id)
        {
            ViewBag.JobId = id; // Hangi ilana başvurulduğunu anlamak için
            return View();
        }

        [HttpPost]
        public IActionResult Apply(string fullName, string email, string phone, string message)
        {
            // Başvuru alındıktan sonra teşekkür sayfasına yönlendir
            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}