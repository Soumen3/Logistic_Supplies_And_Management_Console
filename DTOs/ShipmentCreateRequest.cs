namespace SwiftShip.DTOs
{
    public class ShipmentCreateRequest
    {
        public string SenderName { get; set; }

        public string SenderPhone { get; set; }

        public string SenderAddress { get; set; }

        public string SourceCity { get; set; }

        public string ReceiverName { get; set; }

        public string ReceiverPhone { get; set; }

        public string ReceiverAddress { get; set; }

        public string DestinationCity { get; set; }

        public double WeightKg { get; set; }

        public string DeliveryType { get; set; }

        public string CreatedBy { get; set; }
    }
}