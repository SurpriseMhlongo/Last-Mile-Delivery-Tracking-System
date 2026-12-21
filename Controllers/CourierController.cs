using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;
using LastMileTrackingSystem.Services;

namespace LastMileTrackingSystem.Controllers
{
    public class CourierController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;

        public CourierController(ApplicationDbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Courier")
                return RedirectToAction("Login", "Account");

            var courierId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(courierId)) return RedirectToAction("Login", "Account");
            var courierIdInt = int.Parse(courierId);

            var courier = await _context.Couriers.FindAsync(courierIdInt);
            ViewBag.CourierName = courier?.FirstName + " " + courier?.LastName;
            ViewBag.CourierId = courierIdInt;

            var deliveries = await _context.Deliveries
                .Where(d => d.AssignedCourierId == courierIdInt && d.JourneyStatus != "delivered" && d.JourneyStatus != "cancelled")
                .OrderBy(d => d.OrderPlacedDate)
                .ToListAsync();

            return View(deliveries);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] StatusUpdateRequest request)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Courier")
                return Json(new { success = false, message = "Unauthorized" });

            var courierId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(courierId))
                return Json(new { success = false, message = "Not logged in" });

            if (string.IsNullOrEmpty(request.NewStatus))
                return Json(new { success = false, message = "Invalid status" });

            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .FirstOrDefaultAsync(d => d.DeliveryId == request.DeliveryId);

            if (delivery == null)
                return Json(new { success = false, message = "Delivery not found" });

            if (delivery.AssignedCourierId != int.Parse(courierId))
                return Json(new { success = false, message = "You are not assigned to this delivery" });

            if (!IsValidTransition(delivery.JourneyStatus, request.NewStatus))
                return Json(new { success = false, message = "Invalid status transition" });

            var oldStatus = delivery.JourneyStatus;
            delivery.JourneyStatus = request.NewStatus;

            switch (request.NewStatus)
            {
                case "picked_up":
                    delivery.CollectedDate = DateTime.Now;
                    break;
                case "on_route":
                    delivery.DepartedDate = DateTime.Now;
                    await CalculateAndSetETA(delivery);
                    break;
                case "delivered":
                    delivery.CompletedDate = DateTime.Now;
                    break;
            }

            var statusLog = new StatusLog
            {
                DeliveryId = delivery.DeliveryId,
                PreviousStatus = oldStatus,
                NewStatus = request.NewStatus,
                ChangedBy = "courier",
                ChangedDate = DateTime.Now
            };
            _context.StatusLogs.Add(statusLog);

            await _context.SaveChangesAsync();

            await _notificationService.SendStatusUpdateNotification(delivery.DeliveryId, request.NewStatus);

            return Json(new { success = true, message = $"Status updated to {request.NewStatus}" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLocation([FromBody] LocationUpdate request)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Courier")
                return Json(new { success = false });

            var courierId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(courierId))
                return Json(new { success = false });

            var courier = await _context.Couriers.FindAsync(int.Parse(courierId));
            if (courier == null)
                return Json(new { success = false });

            courier.CurrentLatitude = (decimal)request.Latitude;
            courier.CurrentLongitude = (decimal)request.Longitude;
            courier.LastLocationUpdatedAt = DateTime.Now;

            var activeDelivery = await _context.Deliveries
                .FirstOrDefaultAsync(d => d.AssignedCourierId == courier.CourierId && d.JourneyStatus == "on_route");

            if (activeDelivery != null)
            {
                await RecalculateETA(activeDelivery, courier);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetDeliveries()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Courier")
                return Json(new { deliveries = new List<object>() });

            var courierId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(courierId))
                return Json(new { deliveries = new List<object>() });

            var deliveries = await _context.Deliveries
                .Where(d => d.AssignedCourierId == int.Parse(courierId) && d.JourneyStatus != "delivered")
                .Select(d => new
                {
                    d.DeliveryId,
                    d.TrackingNumber,
                    d.RecipientNames,
                    d.DropOffStreet,
                    d.DropOffCity,
                    d.JourneyStatus,
                    d.OrderPlacedDate,
                    d.RequestedWindow
                })
                .ToListAsync();

            return Json(new { deliveries });
        }

        private bool IsValidTransition(string? currentStatus, string? newStatus)
        {
            return (currentStatus == "pending" && newStatus == "picked_up") ||
                   (currentStatus == "picked_up" && newStatus == "on_route") ||
                   (currentStatus == "on_route" && newStatus == "delivered");
        }

        private async Task CalculateAndSetETA(Delivery delivery)
        {
            var courier = await _context.Couriers.FindAsync(delivery.AssignedCourierId);
            if (courier == null || !courier.CurrentLatitude.HasValue || !courier.CurrentLongitude.HasValue)
            {
                delivery.Eta = DateTime.Now.AddMinutes(30);
                return;
            }

            var distance = CalculateDistance(
                (double)courier.CurrentLatitude.Value,
                (double)courier.CurrentLongitude.Value,
                (double)delivery.DropOffLatitude.Value,
                (double)delivery.DropOffLongitude.Value
            );

            var averageSpeedKmh = 15.0; //Realistic urban speed considering traffic and stops
            var stopBufferMinutes = 5.0; //parking, handover, walking to door, etc.
            var minutesToDestination = (distance / averageSpeedKmh) * 60 + stopBufferMinutes;
            delivery.Eta = DateTime.Now.AddMinutes(minutesToDestination);
        }

        private async Task RecalculateETA(Delivery delivery, Courier courier)
        {
            if (delivery.DropOffLatitude == null || delivery.DropOffLongitude == null)
                return;

            if (!courier.CurrentLatitude.HasValue || !courier.CurrentLongitude.HasValue)
                return;

            var distance = CalculateDistance(
                (double)courier.CurrentLatitude.Value,
                (double)courier.CurrentLongitude.Value,
                (double)delivery.DropOffLatitude.Value,
                (double)delivery.DropOffLongitude.Value
            );

            var averageSpeedKmh = 15.0; //Realistic urban speed considering traffic and stops
            var stopBufferMinutes = 5.0; //parking, handover, walking to door, etc.
            var minutesToDestination = (distance / averageSpeedKmh) * 60 + stopBufferMinutes;
            var newEta = DateTime.Now.AddMinutes(minutesToDestination);

            if (delivery.Eta == null || Math.Abs((newEta - delivery.Eta.Value).TotalMinutes) > 1)
            {
                delivery.Eta = newEta;
                _context.Entry(delivery).Property(x => x.Eta).IsModified = true;
            }
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }

    public class StatusUpdateRequest
    {
        public int DeliveryId { get; set; }
        public string? NewStatus { get; set; }
    }

    public class LocationUpdate
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}