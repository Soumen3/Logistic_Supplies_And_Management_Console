namespace SwiftShip.DTOs
{
    public class ShipmentSummaryDto
    {
        public string ShipmentCode { get; set; }

        public string Status { get; set; }

        public string SourceCity { get; set; }

        public string DestinationCity { get; set; }

        public double EstimatedCost { get; set; }

        public int EstimatedDays { get; set; }
    }
}