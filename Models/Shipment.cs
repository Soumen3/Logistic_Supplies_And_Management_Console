using System;

namespace SwiftShip.Models
{
    public class Shipment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ShipmentCode { get; set; } = string.Empty;

        // Sender
        public string SenderName { get; set; } = string.Empty;
        public string SenderPhone { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string SourceCity { get; set; } = string.Empty;

        // Receiver
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ReceiverAddress { get; set; } = string.Empty;
        public string DestinationCity { get; set; } = string.Empty;

        // Package
        public float WeightKg { get; set; }
        public int DistanceKm { get; set; }
        public string DeliveryType { get; set; } = string.Empty; // standard, express

        // Pricing
        public float EstimatedCost { get; set; }
        public int EstimatedDaysMin { get; set; }
        public int EstimatedDaysMax { get; set; }

        // Meta
        public string Status { get; set; } = "pending"; // pending, processing, in_transit, delivered, cancelled
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}