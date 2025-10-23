using Microsoft.AspNetCore.Mvc;

namespace btaplab4
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.Title = "Dashboard";
            return View();
        }

        public IActionResult Product()
        {
            ViewBag.Title = "Quản lý sản phẩm";
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
