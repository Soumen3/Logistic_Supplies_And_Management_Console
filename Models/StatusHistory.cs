using System;

namespace SwiftShip.Models
{
    public class StatusHistory
    {
        public int Id { get; set; }
        public string ShipmentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}