using Microsoft.AspNetCore.Mvc;
using LastMileTrackingSystem.Models.Context;

namespace LastMileTrackingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult TestDb()
        {
            try
            {
                var canConnect = _context.Database.CanConnect();

                if (!canConnect)
                    return Content("Cannot connect to database");

                var customerCount = _context.Customers.Count();

                return Content($"Success! Connected to database.\nCustomer count: {customerCount}");
            }
            catch (Exception ex)
            {
                return Content($"Error: {ex.Message}");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}