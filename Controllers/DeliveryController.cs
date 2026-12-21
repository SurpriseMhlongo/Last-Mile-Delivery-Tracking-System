using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;

namespace LastMileTrackingSystem.Controllers
{
    public class DeliveryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeliveryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Delivery/Index
        public async Task<IActionResult> Index(string status = "all", string search = "")
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var userIdInt = int.Parse(userId);
            IQueryable<Delivery> query;

            // Filter by user role
            if (role == "Customer")
            {
                query = _context.Deliveries
                    .Include(d => d.AssignedCourier)
                    .Where(d => d.CustomerId == userIdInt);
            }
            else if (role == "Merchant")
            {
                query = _context.Deliveries
                    .Include(d => d.AssignedCourier)
                    .Where(d => d.MerchantId == userIdInt);
            }
            else if (role == "Courier")
            {
                query = _context.Deliveries
                    .Include(d => d.AssignedCourier)
                    .Where(d => d.AssignedCourierId == userIdInt);
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                query = query.Where(d => d.JourneyStatus == status);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(d => d.TrackingNumber.Contains(search) ||
                                         (d.RecipientNames != null && d.RecipientNames.Contains(search)));
            }

            var deliveries = await query
                .OrderByDescending(d => d.OrderPlacedDate)
                .ToListAsync();

            // Statistics for the view
            var allDeliveries = await query.IgnoreQueryFilters().ToListAsync(); // Re-query without status filter for stats
            ViewBag.TotalCount = allDeliveries.Count;
            ViewBag.ActiveCount = allDeliveries.Count(d => d.JourneyStatus != "delivered" && d.JourneyStatus != "cancelled");
            ViewBag.DeliveredCount = allDeliveries.Count(d => d.JourneyStatus == "delivered");
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentSearch = search;
            ViewBag.UserRole = role;

            return View(deliveries);
        }
        [HttpGet]
        public async Task<IActionResult> PrintReport(string status = "all", string search = "")
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var userIdInt = int.Parse(userId);
            IQueryable<Delivery> query;

            // Same filtering logic as Index
            if (role == "Customer")
                query = _context.Deliveries.Where(d => d.CustomerId == userIdInt);
            else if (role == "Merchant")
                query = _context.Deliveries.Where(d => d.MerchantId == userIdInt);
            else if (role == "Courier")
                query = _context.Deliveries.Where(d => d.AssignedCourierId == userIdInt);
            else
                return RedirectToAction("Login", "Account");

            if (!string.IsNullOrEmpty(status) && status != "all")
                query = query.Where(d => d.JourneyStatus == status);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(d => d.TrackingNumber.Contains(search) ||
                                         (d.RecipientNames != null && d.RecipientNames.Contains(search)));

            var deliveries = await query.OrderByDescending(d => d.OrderPlacedDate).ToListAsync();

            ViewBag.GeneratedAt = DateTime.Now;
            ViewBag.UserRole = role;
            ViewBag.FilterStatus = status;
            ViewBag.FilterSearch = search;

            return View(deliveries);
        }
    }
}