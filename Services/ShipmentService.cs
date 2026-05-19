using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.Models;
using SwiftShip.Utilities;

namespace SwiftShip.Services
{
    public static class ShipmentService
    {
        public static Shipment CreateShipment(
            string senderName,
            string senderPhone,
            string senderAddress,
            string sourceCity,
            string receiverName,
            string receiverPhone,
            string receiverAddress,
            string destinationCity,
            double weightKg,
            string deliveryType,
            string createdBy
        )
        {
            int distance = DistanceService.CalculateDistance(
                sourceCity,
                destinationCity
            );

            ShippingEstimate estimate =
                ShippingCalculator.Calculate(distance, Convert.ToSingle(weightKg), deliveryType);


            Shipment shipment = new Shipment
            {
                Id = Guid.NewGuid().ToString(),

                ShipmentCode =
                    ShipmentCodeGenerator.GenerateCode(),

                SenderName = senderName,

                SenderPhone = senderPhone,

                SenderAddress = senderAddress,

                SourceCity = sourceCity,

                ReceiverName = receiverName,

                ReceiverPhone = receiverPhone,

                ReceiverAddress = receiverAddress,

                DestinationCity = destinationCity,

                WeightKg = (float)weightKg,

                DistanceKm = distance,

                DeliveryType = deliveryType,

                EstimatedCost = (float)estimate.Cost,

                EstimatedDaysMin = Math.Max(1, estimate.EstimatedDaysMin - (deliveryType.Equals("express", StringComparison.OrdinalIgnoreCase) ? 1 : 2)),

                EstimatedDaysMax = estimate.EstimatedDaysMax,

                Status = ShipmentStatus.Pending,

                CreatedBy = createdBy,

                CreatedAt = DateTime.Now,

                UpdatedAt = DateTime.Now
            };

            InMemoryDatabase.Shipments.Add(shipment);
            JsonStorageService.SaveShipments();

            StatusUpdateService.UpdateShipmentStatus(shipment.ShipmentCode, ShipmentStatus.Pending, createdBy, "Shipment created successfully.");

            return shipment;
        }

        public static Shipment? TrackShipment(
            string shipmentCode
        )
        {
            return InMemoryDatabase.Shipments
                .FirstOrDefault(s =>
                    s.ShipmentCode == shipmentCode
                );
        }

        public static List<Shipment> GetAllShipments()
        {
            return InMemoryDatabase.Shipments;
        }

        public static List<Shipment> GetShipmentsByUser(
            string userId
        )
        {
            return InMemoryDatabase.Shipments
                .Where(s => s.CreatedBy == userId)
                .ToList();
        }
    }
}