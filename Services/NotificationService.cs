using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Delivery Created → Customer only
        public async Task SendDeliveryCreatedNotification(int deliveryId)
        {
            var delivery = await _context.Deliveries.FindAsync(deliveryId);
            if (delivery == null) return;

            var message = $"Your delivery {delivery.TrackingNumber} has been created and will be delivered on {delivery.RequestedDate?.ToString("dd MMM yyyy")} between {delivery.RequestedWindow}.";

            var alert = new Alert
            {
                DeliveryId = deliveryId,
                RecipientEmail = delivery.RecipientEmail,
                RecipientPhone = delivery.RecipientPhone,
                AlertType = "order_confirmed",
                Message = message,
                Channel = "inapp",
                Status = "pending"
            };

            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();
        }

        // 2. Status Update → Customer + Merchant
        public async Task SendStatusUpdateNotification(int deliveryId, string newStatus)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .Include(d => d.Merchant)
                .FirstOrDefaultAsync(d => d.DeliveryId == deliveryId);

            if (delivery == null) return;

            string message = "";
            string alertType = "";

            switch (newStatus)
            {
                case "picked_up":
                    message = $"Your delivery {delivery.TrackingNumber} has been picked up by {delivery.AssignedCourier?.FirstName} and is on its way.";
                    alertType = "picked_up";
                    break;
                case "on_route":
                    var eta = delivery.Eta?.ToString("hh:mm tt") ?? "soon";
                    message = $"Your delivery {delivery.TrackingNumber} is out for delivery! Estimated arrival: {eta}.";
                    alertType = "on_route";
                    break;
                case "delivered":
                    message = $"Your delivery {delivery.TrackingNumber} has been delivered. Thank you for using LMD Tracker!";
                    alertType = "delivered";
                    break;
                default:
                    return;
            }

            // 2a. Customer
            var customerAlert = new Alert
            {
                DeliveryId = deliveryId,
                RecipientEmail = delivery.RecipientEmail,
                RecipientPhone = delivery.RecipientPhone,
                AlertType = alertType,
                Message = message,
                Channel = "inapp",
                Status = "pending"
            };
            _context.Alerts.Add(customerAlert);

            // 2b. Merchant
            if (delivery.Merchant != null && !string.IsNullOrEmpty(delivery.Merchant.Email))
            {
                var merchantMessage = $"Delivery {delivery.TrackingNumber} is now {newStatus}.";
                var merchantAlert = new Alert
                {
                    DeliveryId = deliveryId,
                    RecipientEmail = delivery.Merchant.Email,
                    AlertType = alertType,
                    Message = merchantMessage,
                    Channel = "inapp",
                    Status = "pending"
                };
                _context.Alerts.Add(merchantAlert);
            }

            await _context.SaveChangesAsync();
        }

        // 3. Courier Assignment → Courier only
        public async Task SendCourierAssignmentNotification(int courierId, int deliveryId)
        {
            var courier = await _context.Couriers.FindAsync(courierId);
            var delivery = await _context.Deliveries.FindAsync(deliveryId);

            if (courier == null || delivery == null) return;

            var alert = new Alert
            {
                DeliveryId = deliveryId,
                RecipientPhone = courier.Phone,
                AlertType = "new_assignment",
                Message = $"New delivery: {delivery.TrackingNumber} to {delivery.DropOffStreet}, {delivery.DropOffCity}",
                Channel = "inapp",
                Status = "pending"
            };

            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();
        }

        // 4. Delivery Modified → Customer + Merchant + Courier
        public async Task SendDeliveryModifiedNotification(int deliveryId, List<ChangeRequest> changes)
        {
            var delivery = await _context.Deliveries
                .Include(d => d.AssignedCourier)
                .Include(d => d.Merchant)
                .FirstOrDefaultAsync(d => d.DeliveryId == deliveryId);

            if (delivery == null) return;

            var changeSummary = string.Join("; ", changes.Select(c => $"{c.OldValue} → {c.NewValue}"));

            // 4a. Customer
            if (!string.IsNullOrEmpty(delivery.RecipientEmail))
            {
                var customerAlert = new Alert
                {
                    DeliveryId = deliveryId,
                    RecipientEmail = delivery.RecipientEmail,
                    RecipientPhone = delivery.RecipientPhone,
                    AlertType = "delivery_modified",
                    Message = $"Your delivery {delivery.TrackingNumber} has been updated successfully.",
                    Channel = "inapp",
                    Status = "pending"
                };
                _context.Alerts.Add(customerAlert);
            }

            // 4b. Merchant
            if (delivery.Merchant != null && !string.IsNullOrEmpty(delivery.Merchant.Email))
            {
                var merchantAlert = new Alert
                {
                    DeliveryId = deliveryId,
                    RecipientEmail = delivery.Merchant.Email,
                    AlertType = "delivery_modified",
                    Message = $"Delivery {delivery.TrackingNumber} was modified by the customer. Changes: {changeSummary}",
                    Channel = "inapp",
                    Status = "pending"
                };
                _context.Alerts.Add(merchantAlert);
            }

            // 4c. Courier
            if (delivery.AssignedCourier != null && !string.IsNullOrEmpty(delivery.AssignedCourier.Phone))
            {
                var courierAlert = new Alert
                {
                    DeliveryId = deliveryId,
                    RecipientPhone = delivery.AssignedCourier.Phone,
                    AlertType = "delivery_modified",
                    Message = $"Delivery {delivery.TrackingNumber} was modified. Changes: {changeSummary}",
                    Channel = "inapp",
                    Status = "pending"
                };
                _context.Alerts.Add(courierAlert);
            }

            await _context.SaveChangesAsync();
        }

        // 5. Approaching → Customer only
        public async Task SendApproachingNotification(int deliveryId)
        {
            var delivery = await _context.Deliveries.FindAsync(deliveryId);
            if (delivery == null) return;

            var alert = new Alert
            {
                DeliveryId = deliveryId,
                RecipientEmail = delivery.RecipientEmail,
                RecipientPhone = delivery.RecipientPhone,
                AlertType = "approaching",
                Message = $"Your delivery {delivery.TrackingNumber} is approaching! The courier is within 1 km of your address.",
                Channel = "inapp",
                Status = "pending"
            };

            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();
        }
    }
}