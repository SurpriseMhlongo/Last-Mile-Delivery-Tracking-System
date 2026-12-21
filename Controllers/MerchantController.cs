using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;
using System.Text.Json;
using System.Globalization;
using LastMileTrackingSystem.Services;

namespace LastMileTrackingSystem.Controllers
{
    public class NominatimResult
    {
        public string? lat { get; set; }
        public string? lon { get; set; }
        public string? display_name { get; set; }
    }

    public class MerchantController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly NotificationService _notificationService;

        public MerchantController(ApplicationDbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "LMDTracker/1.0");
        }

        // GET: /Merchant/Index
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Merchant")
                return RedirectToAction("Login", "Account");

            var merchantId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(merchantId))
                return RedirectToAction("Login", "Account");

            var merchantIdInt = int.Parse(merchantId);
            var deliveries = await _context.Deliveries
                .Where(d => d.MerchantId == merchantIdInt)
                .OrderByDescending(d => d.OrderPlacedDate)
                .Take(10)
                .ToListAsync();

            ViewBag.ActiveCount = deliveries.Count(d => d.JourneyStatus != "delivered" && d.JourneyStatus != "cancelled");
            ViewBag.TodayCount = deliveries.Count(d => d.OrderPlacedDate.HasValue && d.OrderPlacedDate.Value.Date == DateTime.Today);
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Merchant";

            return View(deliveries);
        }

        // GET: /Merchant/Create
        public async Task<IActionResult> Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Merchant")
                return RedirectToAction("Login", "Account");

            // Get all customers for dropdown (with full address)
            var customers = await _context.Customers
                .Select(c => new
                {
                    c.CustomerId,
                    c.FirstName,
                    c.LastName,
                    c.Phone,
                    c.Email,
                    c.DeliveryStreet,
                    c.DeliverySurburb,
                    c.DeliveryCity,
                    c.DeliveryPostalCode
                })
                .ToListAsync();
            ViewBag.Customers = customers;

            // Get all available couriers (is on duty)
            ViewBag.Couriers = await _context.Couriers.Where(c => c.IsOnDuty == true).ToListAsync();

            // DO NOT set TempData["SuccessMessage"] here – only in POST
            return View();
        }

        // POST: /Merchant/Create
        [HttpPost]
        public async Task<IActionResult> Create(int customerId, int courierId, string specialInstructions,
            DateOnly? requestedDate, string requestedWindow, string deliveryItemCategory,
            bool useDefaultAddressFlag, string dropOffStreet, string dropOffSuburb,
            string dropOffCity, string dropOffPostalCode)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Merchant")
                return RedirectToAction("Login", "Account");

            var merchantId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(merchantId))
                return RedirectToAction("Login", "Account");

            // Reload dropdowns in case of error
            var customers = await _context.Customers
                .Select(c => new
                {
                    c.CustomerId,
                    c.FirstName,
                    c.LastName,
                    c.Phone,
                    c.Email,
                    c.DeliveryStreet,
                    c.DeliverySurburb,
                    c.DeliveryCity,
                    c.DeliveryPostalCode
                })
                .ToListAsync();
            ViewBag.Customers = customers;
            ViewBag.Couriers = await _context.Couriers.Where(c => c.IsOnDuty == true).ToListAsync();

            // Validate address fields
            if (string.IsNullOrEmpty(dropOffStreet) || string.IsNullOrEmpty(dropOffCity))
            {
                ViewData["ErrorMessage"] = "Street and City are required";
                return View();
            }

            // Get customer details
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
            {
                ViewData["ErrorMessage"] = "Selected customer not found";
                return View();
            }

            // Get courier details
            var courier = await _context.Couriers.FindAsync(courierId);
            if (courier == null)
            {
                ViewData["ErrorMessage"] = "Selected courier not found";
                return View();
            }

            // Geocode the address
            var fullAddress = $"{dropOffStreet}, {dropOffCity}";
            var coordinates = await GeocodeAddress(fullAddress);

            if (coordinates == null)
            {
                ViewData["ErrorMessage"] = "Could not find the delivery address. Please be more specific.";
                return View();
            }

            // Generate tracking number
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var count = await _context.Deliveries.CountAsync() + 1;
            var trackingNumber = $"LMD-{datePart}-{count:D3}";

            // Create delivery record
            var delivery = new Delivery
            {
                TrackingNumber = trackingNumber,
                MerchantId = int.Parse(merchantId),
                CustomerId = customerId,
                AssignedCourierId = courierId,
                RecipientNames = $"{customer.FirstName} {customer.LastName}",
                RecipientPhone = customer.Phone,
                RecipientEmail = customer.Email,
                DropOffStreet = dropOffStreet,
                DropOffSurburb = dropOffSuburb,
                DropOffCity = dropOffCity,
                DropOffPostalCode = dropOffPostalCode,
                DeliveryItemCategory = deliveryItemCategory,
                DropOffLatitude = (decimal)coordinates.Value.Lat,
                DropOffLongitude = (decimal)coordinates.Value.Lng,
                SpecialInstructions = specialInstructions,
                RequestedDate = requestedDate ?? DateOnly.FromDateTime(DateTime.Now),
                RequestedWindow = requestedWindow,
                JourneyStatus = "pending",
                OrderPlacedDate = DateTime.Now
            };

            _context.Deliveries.Add(delivery);
            await _context.SaveChangesAsync();

            // Send notifications
            await _notificationService.SendDeliveryCreatedNotification(delivery.DeliveryId);
            await _notificationService.SendCourierAssignmentNotification(courierId, delivery.DeliveryId);

            // ✅ ONLY set success message HERE (after successful creation)
            TempData["SuccessMessage"] = $"Delivery created! Tracking number: {trackingNumber} | Courier: {courier.FirstName} {courier.LastName}";

            return RedirectToAction("Create");
        }

        private async Task<(double Lat, double Lng)?> GeocodeAddress(string address)
        {
            var encodedAddress = Uri.EscapeDataString(address);
            var url = $"https://nominatim.openstreetmap.org/search?q={encodedAddress}&format=json&limit=1";

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                var results = JsonSerializer.Deserialize<List<NominatimResult>>(json);

                if (results == null || results.Count == 0)
                    return null;

                if (string.IsNullOrEmpty(results[0].lat) || string.IsNullOrEmpty(results[0].lon))
                    return null;

                return (
                    double.Parse(results[0].lat, CultureInfo.InvariantCulture),
                    double.Parse(results[0].lon, CultureInfo.InvariantCulture)
                );
            }
            catch
            {
                return null;
            }
        }
    }
}