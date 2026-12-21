using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;

namespace LastMileTrackingSystem.Controllers
{
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Notification/Index
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var userIdInt = int.Parse(userId);
            List<Alert> notifications = new List<Alert>();

            try
            {
                if (role == "Customer")
                {
                    var customer = await _context.Customers.FindAsync(userIdInt);
                    if (customer != null)
                    {
                        notifications = await _context.Alerts
                            .Where(a => a.RecipientEmail == customer.Email || a.RecipientPhone == customer.Phone)
                            .OrderByDescending(a => a.SentDate)
                            .ToListAsync();
                    }
                }
                else if (role == "Merchant")
                {
                    var deliveryIds = await _context.Deliveries
                        .Where(d => d.MerchantId == userIdInt)
                        .Select(d => d.DeliveryId)
                        .ToListAsync();

                    notifications = await _context.Alerts
                        .Where(a => deliveryIds.Contains(a.DeliveryId ?? 0))
                        .OrderByDescending(a => a.SentDate)
                        .ToListAsync();
                }
                else if (role == "Courier")
                {
                    var courier = await _context.Couriers.FindAsync(userIdInt);
                    if (courier != null && !string.IsNullOrEmpty(courier.Phone))
                    {
                        notifications = await _context.Alerts
                            .Where(a => a.RecipientPhone == courier.Phone)
                            .OrderByDescending(a => a.SentDate)
                            .ToListAsync();
                    }
                }
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Could not load notifications.";
            }

            ViewBag.UserRole = role;
            return View(notifications);
        }

        // GET: /Notification/GetUnreadCount
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userId))
                return Json(0);

            var userIdInt = int.Parse(userId);
            int count = 0;

            try
            {
                if (role == "Customer")
                {
                    var customer = await _context.Customers.FindAsync(userIdInt);
                    if (customer != null)
                        count = await _context.Alerts.CountAsync(a =>
                            (a.RecipientEmail == customer.Email || a.RecipientPhone == customer.Phone) &&
                            a.Status == "pending");
                }
                else if (role == "Merchant")
                {
                    var deliveryIds = await _context.Deliveries
                        .Where(d => d.MerchantId == userIdInt)
                        .Select(d => d.DeliveryId)
                        .ToListAsync();
                    count = await _context.Alerts.CountAsync(a =>
                        deliveryIds.Contains(a.DeliveryId ?? 0) && a.Status == "pending");
                }
                else if (role == "Courier")
                {
                    var courier = await _context.Couriers.FindAsync(userIdInt);
                    if (courier != null && !string.IsNullOrEmpty(courier.Phone))
                        count = await _context.Alerts.CountAsync(a =>
                            a.RecipientPhone == courier.Phone && a.Status == "pending");
                }
            }
            catch (Exception)
            {
                return Json(0);
            }

            return Json(count);
        }

        // POST: /Notification/MarkAsRead
        [HttpPost]
        public async Task<IActionResult> MarkAsRead([FromBody] int id)
        {
            var alert = await _context.Alerts.FindAsync(id);
            if (alert != null)
            {
                alert.Status = "read";
                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }
            return Ok(new { success = false });
        }

        // NEW: POST /Notification/MarkAllAsRead
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userId))
                return Json(new { success = false });

            var userIdInt = int.Parse(userId);
            List<Alert> unreadAlerts = new List<Alert>();

            try
            {
                if (role == "Customer")
                {
                    var customer = await _context.Customers.FindAsync(userIdInt);
                    if (customer != null)
                    {
                        unreadAlerts = await _context.Alerts
                            .Where(a => (a.RecipientEmail == customer.Email || a.RecipientPhone == customer.Phone) && a.Status == "pending")
                            .ToListAsync();
                    }
                }
                else if (role == "Merchant")
                {
                    var deliveryIds = await _context.Deliveries
                        .Where(d => d.MerchantId == userIdInt)
                        .Select(d => d.DeliveryId)
                        .ToListAsync();
                    unreadAlerts = await _context.Alerts
                        .Where(a => deliveryIds.Contains(a.DeliveryId ?? 0) && a.Status == "pending")
                        .ToListAsync();
                }
                else if (role == "Courier")
                {
                    var courier = await _context.Couriers.FindAsync(userIdInt);
                    if (courier != null && !string.IsNullOrEmpty(courier.Phone))
                    {
                        unreadAlerts = await _context.Alerts
                            .Where(a => a.RecipientPhone == courier.Phone && a.Status == "pending")
                            .ToListAsync();
                    }
                }

                foreach (var alert in unreadAlerts)
                {
                    alert.Status = "read";
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, count = unreadAlerts.Count });
            }
            catch (Exception)
            {
                return Json(new { success = false });
            }
        }

        // POST: /Notification/DeleteAll
        [HttpPost]
        public async Task<IActionResult> DeleteAll()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var userIdInt = int.Parse(userId);
            List<Alert> notifications = new List<Alert>();

            try
            {
                if (role == "Customer")
                {
                    var customer = await _context.Customers.FindAsync(userIdInt);
                    if (customer != null)
                    {
                        notifications = await _context.Alerts
                            .Where(a => a.RecipientEmail == customer.Email || a.RecipientPhone == customer.Phone)
                            .ToListAsync();
                    }
                }
                else if (role == "Merchant")
                {
                    var deliveryIds = await _context.Deliveries
                        .Where(d => d.MerchantId == userIdInt)
                        .Select(d => d.DeliveryId)
                        .ToListAsync();

                    notifications = await _context.Alerts
                        .Where(a => deliveryIds.Contains(a.DeliveryId ?? 0))
                        .ToListAsync();
                }
                else if (role == "Courier")
                {
                    var courier = await _context.Couriers.FindAsync(userIdInt);
                    if (courier != null && !string.IsNullOrEmpty(courier.Phone))
                    {
                        notifications = await _context.Alerts
                            .Where(a => a.RecipientPhone == courier.Phone)
                            .ToListAsync();
                    }
                }

                if (notifications.Any())
                {
                    _context.Alerts.RemoveRange(notifications);
                    await _context.SaveChangesAsync();
                    //TempData["SuccessMessage"] = "All notifications cleared.";
                }
            }
            catch (Exception)
            {
                //TempData["ErrorMessage"] = "Could not clear notifications.";
            }

            return RedirectToAction("Index");
        }
    }
}