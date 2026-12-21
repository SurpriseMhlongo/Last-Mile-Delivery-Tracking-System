using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;
using LastMileTrackingSystem.Services;
using System.Text.Json;
using System.Globalization;

namespace LastMileTrackingSystem.Controllers
{
    public class TrackingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;

        public TrackingController(ApplicationDbContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // GET: /Tracking/Track?number=XXX
        public async Task<IActionResult> Track(string number)
        {
            if (string.IsNullOrEmpty(number))
            {
                return RedirectToAction("Index", "Home");
            }

            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .Include(d => d.Merchant)
                .FirstOrDefaultAsync(d => d.TrackingNumber == number);

            if (delivery == null)
            {
                TempData["ErrorMessage"] = "Tracking number not found. Please check and try again.";
                return RedirectToAction("Index", "Home");
            }

            // Get courier location if assigned
            double courierLat = 0;
            double courierLng = 0;
            string courierName = "Not assigned";
            string courierPhone = "";

            if (delivery.AssignedCourier != null)
            {
                courierLat = delivery.AssignedCourier.CurrentLatitude.HasValue
                    ? (double)delivery.AssignedCourier.CurrentLatitude.Value : 0;
                courierLng = delivery.AssignedCourier.CurrentLongitude.HasValue
                    ? (double)delivery.AssignedCourier.CurrentLongitude.Value : 0;
                courierName = $"{delivery.AssignedCourier.FirstName ?? ""} {delivery.AssignedCourier.LastName ?? ""}".Trim();
                courierPhone = delivery.AssignedCourier.Phone ?? "";
            }

            double deliveryLat = delivery.DropOffLatitude.HasValue
                ? (double)delivery.DropOffLatitude.Value : -26.2041;
            double deliveryLng = delivery.DropOffLongitude.HasValue
                ? (double)delivery.DropOffLongitude.Value : 28.0473;

            ViewBag.TrackingNumber = delivery.TrackingNumber;
            ViewBag.Status = delivery.JourneyStatus ?? "pending";
            ViewBag.RecipientName = delivery.RecipientNames;
            ViewBag.DropOffAddress = $"{delivery.DropOffStreet}, {delivery.DropOffCity}".TrimStart(',');
            ViewBag.DropOffLat = deliveryLat;
            ViewBag.DropOffLng = deliveryLng;
            ViewBag.CourierName = courierName;
            ViewBag.CourierPhone = courierPhone;
            ViewBag.CustomerId = delivery.CustomerId;
            ViewBag.CourierLat = courierLat;
            ViewBag.CourierLng = courierLng;
            ViewBag.ETA = delivery.Eta?.ToString("hh:mm tt") ?? "Calculating...";
            ViewBag.OrderPlacedAt = delivery.OrderPlacedDate?.ToString("dd MMM yyyy, hh:mm tt") ?? "--";
            ViewBag.CollectedAt = delivery.CollectedDate?.ToString("dd MMM yyyy, hh:mm tt") ?? "--";
            ViewBag.DepartedAt = delivery.DepartedDate?.ToString("dd MMM yyyy, hh:mm tt") ?? "--";
            ViewBag.CompletedDate = delivery.CompletedDate?.ToString("dd MMM yyyy") ?? "--";
            ViewBag.CompletedTime = delivery.CompletedDate?.ToString("hh:mm tt") ?? "--";
            ViewBag.RequestedDate = delivery.RequestedDate?.ToString("dd MMM yyyy") ?? "Not specified";
            ViewBag.RequestedWindow = delivery.RequestedWindow ?? "Not specified";
            ViewBag.MerchantName = delivery.Merchant?.BusinessName ?? "your retailer";
            ViewBag.MerchantPhone = delivery.Merchant?.Phone ?? "";
            ViewBag.CanModify = CanModifyDelivery(delivery);
            ViewBag.EtaRaw = delivery.Eta; // For cutoff calculation

            // Check if user is authorised to modify
            bool isAuthorisedToModify = false;
            string authorisationMessage = "Only the customer or merchant who owns this delivery can modify it.";

            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(userRole))
            {
                int userIdInt = int.Parse(userId);
                if (userRole == "Customer" && delivery.CustomerId == userIdInt)
                    isAuthorisedToModify = true;
                else if (userRole == "Merchant" && delivery.MerchantId == userIdInt)
                    isAuthorisedToModify = true;

                if (userRole == "Courier")
                    authorisationMessage = "Couriers cannot modify delivery details. Please update status instead.";
            }
            else
            {
                authorisationMessage = "Log in to modify address, time slot, and receive notifications.";
            }

            ViewBag.IsAuthorisedToModify = isAuthorisedToModify;
            ViewBag.AuthorisationMessage = authorisationMessage;

            ViewBag.StatusDisplay = delivery.JourneyStatus switch
            {
                "pending" => "Pending",
                "picked_up" => "Picked Up",
                "on_route" => "Out for Delivery",
                "delivered" => "Delivered",
                _ => delivery.JourneyStatus ?? "Unknown"
            };
            return View();
        }

        // GET: /Tracking/GetLocation?number=XXX
        [HttpGet]
        public async Task<IActionResult> GetLocation(string number)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .FirstOrDefaultAsync(d => d.TrackingNumber == number);

            if (delivery?.AssignedCourier == null)
            {
                return Json(new { success = false });
            }

            return Json(new
            {
                success = true,
                latitude = delivery.AssignedCourier.CurrentLatitude.HasValue
                    ? delivery.AssignedCourier.CurrentLatitude.Value : 0,
                longitude = delivery.AssignedCourier.CurrentLongitude.HasValue
                    ? delivery.AssignedCourier.CurrentLongitude.Value : 0,
                status = delivery.JourneyStatus,
                eta = delivery.Eta?.ToString("hh:mm tt")
            });
        }

        // GET: /Tracking/Modify?number=XXX
        public async Task<IActionResult> Modify(string number)
        {
            if (string.IsNullOrEmpty(number))
            {
                return RedirectToAction("Index", "Home");
            }

            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["ErrorMessage"] = "You must be logged in to modify a delivery.";
                return RedirectToAction("Track", new { number });
            }

            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .Include(d => d.Customer)
                .FirstOrDefaultAsync(d => d.TrackingNumber == number);

            if (delivery == null)
            {
                TempData["ErrorMessage"] = "Delivery not found.";
                return RedirectToAction("Index", "Home");
            }

            if (userRole == "Customer" && delivery.CustomerId != int.Parse(userId))
            {
                TempData["ErrorMessage"] = "You are not authorised to modify this delivery.";
                return RedirectToAction("Track", new { number });
            }

            if (userRole == "Merchant" && delivery.MerchantId != int.Parse(userId))
            {
                TempData["ErrorMessage"] = "You are not authorised to modify this delivery.";
                return RedirectToAction("Track", new { number });
            }

            if (userRole == "Courier")
            {
                TempData["ErrorMessage"] = "Couriers cannot modify delivery details. Please update status instead.";
                return RedirectToAction("Track", new { number });
            }

            if (!CanModifyDelivery(delivery))
            {
                TempData["ErrorMessage"] = "Changes are no longer allowed. Delivery is in progress or past the cutoff time.";
                return RedirectToAction("Track", new { number });
            }

            ViewBag.TrackingNumber = delivery.TrackingNumber;
            ViewBag.Status = delivery.JourneyStatus;
            ViewBag.CutoffTime = delivery.Eta?.AddHours(-2).ToString("hh:mm tt") ?? "Not available";

            return View(delivery);
        }

        // POST: /Tracking/Modify
        [HttpPost]
        public async Task<IActionResult> Modify(string trackingNumber,
            string dropOffStreet, string dropOffSuburb, string dropOffCity, string dropOffPostalCode,
            string recipientPhone, string specialInstructions, DateOnly? requestedDate, string requestedWindow)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["ErrorMessage"] = "You must be logged in to modify a delivery.";
                return RedirectToAction("Track", new { number = trackingNumber });
            }

            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .Include(d => d.Merchant)
                .FirstOrDefaultAsync(d => d.TrackingNumber == trackingNumber);

            if (delivery == null)
            {
                TempData["ErrorMessage"] = "Delivery not found.";
                return RedirectToAction("Index", "Home");
            }

            if (userRole == "Customer" && delivery.CustomerId != int.Parse(userId))
            {
                TempData["ErrorMessage"] = "You are not authorised to modify this delivery.";
                return RedirectToAction("Track", new { number = trackingNumber });
            }

            if (userRole == "Merchant" && delivery.MerchantId != int.Parse(userId))
            {
                TempData["ErrorMessage"] = "You are not authorised to modify this delivery.";
                return RedirectToAction("Track", new { number = trackingNumber });
            }

            if (userRole == "Courier")
            {
                TempData["ErrorMessage"] = "Couriers cannot modify delivery details. Please update status instead.";
                return RedirectToAction("Track", new { number = trackingNumber });
            }

            if (!CanModifyDelivery(delivery))
            {
                TempData["ErrorMessage"] = "Changes are no longer allowed.";
                return RedirectToAction("Track", new { number = trackingNumber });
            }

            bool changesMade = false;
            bool addressChanged = false;

            if (!string.IsNullOrEmpty(dropOffStreet) && dropOffStreet != delivery.DropOffStreet)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.DropOffStreet,
                    NewValue = dropOffStreet,
                    RequestedDate = DateTime.Now
                });
                delivery.DropOffStreet = dropOffStreet;
                changesMade = true;
                addressChanged = true;
            }

            if (dropOffSuburb != delivery.DropOffSurburb)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.DropOffSurburb,
                    NewValue = dropOffSuburb,
                    RequestedDate = DateTime.Now
                });
                delivery.DropOffSurburb = dropOffSuburb;
                changesMade = true;
                addressChanged = true;
            }

            if (dropOffCity != delivery.DropOffCity)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.DropOffCity,
                    NewValue = dropOffCity,
                    RequestedDate = DateTime.Now
                });
                delivery.DropOffCity = dropOffCity;
                changesMade = true;
                addressChanged = true;
            }

            if (dropOffPostalCode != delivery.DropOffPostalCode)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.DropOffPostalCode,
                    NewValue = dropOffPostalCode,
                    RequestedDate = DateTime.Now
                });
                delivery.DropOffPostalCode = dropOffPostalCode;
                changesMade = true;
                addressChanged = true;
            }

            if (!string.IsNullOrEmpty(recipientPhone) && recipientPhone != delivery.RecipientPhone)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.RecipientPhone,
                    NewValue = recipientPhone,
                    RequestedDate = DateTime.Now
                });
                delivery.RecipientPhone = recipientPhone;
                changesMade = true;
            }

            if (specialInstructions != delivery.SpecialInstructions)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.SpecialInstructions,
                    NewValue = specialInstructions,
                    RequestedDate = DateTime.Now
                });
                delivery.SpecialInstructions = specialInstructions;
                changesMade = true;
            }

            if (requestedDate.HasValue && requestedDate != delivery.RequestedDate)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.RequestedDate?.ToString(),
                    NewValue = requestedDate.Value.ToString(),
                    RequestedDate = DateTime.Now
                });
                delivery.RequestedDate = requestedDate;
                changesMade = true;
            }

            if (requestedWindow != delivery.RequestedWindow)
            {
                _context.ChangeRequests.Add(new ChangeRequest
                {
                    DeliveryId = delivery.DeliveryId,
                    OldValue = delivery.RequestedWindow,
                    NewValue = requestedWindow,
                    RequestedDate = DateTime.Now
                });
                delivery.RequestedWindow = requestedWindow;
                changesMade = true;
            }

            if (addressChanged && (!string.IsNullOrEmpty(dropOffStreet) || !string.IsNullOrEmpty(dropOffCity)))
            {
                var fullAddress = $"{dropOffStreet}, {dropOffCity}";
                var coordinates = await GeocodeAddress(fullAddress);

                if (coordinates != null)
                {
                    delivery.DropOffLatitude = (decimal)coordinates.Value.Lat;
                    delivery.DropOffLongitude = (decimal)coordinates.Value.Lng;

                    if (delivery.AssignedCourierId.HasValue)
                    {
                        var courier = await _context.Couriers.FindAsync(delivery.AssignedCourierId);
                        if (courier != null && courier.CurrentLatitude.HasValue && courier.CurrentLongitude.HasValue)
                        {
                            var distance = CalculateDistance(
                                (double)courier.CurrentLatitude.Value,
                                (double)courier.CurrentLongitude.Value,
                                (double)delivery.DropOffLatitude.Value,
                                (double)delivery.DropOffLongitude.Value
                            );
                            const double averageSpeedKmh = 15.0;
                            var stopBufferMinutes = 5.0;
                            var minutesToDestination = (distance / averageSpeedKmh) * 60 + stopBufferMinutes;
                            delivery.Eta = DateTime.Now.AddMinutes(minutesToDestination);
                        }
                        else
                        {
                            delivery.Eta = DateTime.Now.AddMinutes(30);
                        }
                    }
                }
                else
                {
                    TempData["WarningMessage"] = "The address could not be mapped to coordinates. The delivery address text has been updated, but the map location may be inaccurate. You can try again with a more specific address.";
                }
            }

            if (changesMade)
            {
                await _context.SaveChangesAsync();

                var newChanges = _context.ChangeRequests
                    .Where(cr => cr.DeliveryId == delivery.DeliveryId && cr.RequestedDate >= DateTime.Now.AddMinutes(-1))
                    .ToList();
                await _notificationService.SendDeliveryModifiedNotification(delivery.DeliveryId, newChanges);

                TempData["SuccessMessage"] = "Your delivery details have been updated successfully.";
            }
            else
            {
                TempData["InfoMessage"] = "No changes were made.";
            }

            return RedirectToAction("Track", new { number = trackingNumber });
        }

        // POST: /Tracking/RecordApproaching
        [HttpPost]
        public async Task<IActionResult> RecordApproaching([FromBody] ApproachingRequest request)
        {
            if (string.IsNullOrEmpty(request?.TrackingNumber))
                return Json(new { success = false });

            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != "Customer")
                return Json(new { success = false, message = "Unauthorised" });

            var delivery = await _context.Deliveries
                .FirstOrDefaultAsync(d => d.TrackingNumber == request.TrackingNumber);

            if (delivery == null)
                return Json(new { success = false });

            if (delivery.CustomerId != int.Parse(userId))
                return Json(new { success = false, message = "Not your delivery" });

            if (delivery.ApproachingNotified == true)
                return Json(new { success = false, alreadyNotified = true });

            var alert = new Alert
            {
                DeliveryId = delivery.DeliveryId,
                RecipientEmail = delivery.RecipientEmail,
                RecipientPhone = delivery.RecipientPhone,
                AlertType = "approaching",
                Message = $"Your delivery {delivery.TrackingNumber} is approaching! The courier is within 5 km of your address.",
                Channel = !string.IsNullOrEmpty(delivery.RecipientEmail) ? "email" : "sms",
                Status = "pending",
                SentDate = DateTime.Now
            };

            _context.Alerts.Add(alert);
            delivery.ApproachingNotified = true;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        private bool CanModifyDelivery(Delivery delivery)
        {
            if (delivery.JourneyStatus == "delivered" || delivery.JourneyStatus == "cancelled")
                return false;

            if (delivery.Eta.HasValue)
            {
                var cutoffTime = delivery.Eta.Value.AddHours(-2);
                if (DateTime.Now > cutoffTime)
                    return false;
            }
            return true;
        }

        private async Task<(double Lat, double Lng)?> GeocodeAddress(string address)
        {
            var encodedAddress = Uri.EscapeDataString(address);
            var url = $"https://nominatim.openstreetmap.org/search?q={encodedAddress}&format=json&limit=1";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "LMDTracker/1.0");

            try
            {
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                var results = JsonSerializer.Deserialize<List<NominatimResult>>(json);

                if (results == null || results.Count == 0)
                    return null;

                if (string.IsNullOrEmpty(results[0].lat) || string.IsNullOrEmpty(results[0].lon))
                    return null;

                return (double.Parse(results[0].lat, CultureInfo.InvariantCulture),
                        double.Parse(results[0].lon, CultureInfo.InvariantCulture));
            }
            catch (Exception)
            {
                return null;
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

        public class NominatimResult
        {
            public string? lat { get; set; }
            public string? lon { get; set; }
            public string? display_name { get; set; }
        }

        public class ApproachingRequest
        {
            public string? TrackingNumber { get; set; }
        }
    }
}