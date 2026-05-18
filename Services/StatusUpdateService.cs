using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class StatusUpdateService
    {
        public static void UpdateShipmentStatus(
            string shipmentCode,
            string newStatus,
            string updatedBy,
            string notes
        )
        {
            Shipment? shipment =
                InMemoryDatabase.Shipments
                .FirstOrDefault(s =>
                    s.ShipmentCode == shipmentCode
                );

            if (shipment == null)
            {
                throw new Exception(
                    "Shipment not found."
                );
            }

            shipment.Status = newStatus;

            shipment.UpdatedAt = DateTime.Now;

            StatusHistory history = new StatusHistory
            {
                Id =
                    InMemoryDatabase.StatusHistories.Count + 1,

                ShipmentId = shipment.Id,

                Status = newStatus,

                UpdatedBy = updatedBy,

                Notes = notes,

                Timestamp = DateTime.Now
            };

            InMemoryDatabase.StatusHistories
                .Add(history);
        }

        public static List<StatusHistory>
            GetShipmentHistory(string shipmentId)
        {
            return InMemoryDatabase.StatusHistories
                .Where(h => h.ShipmentId == shipmentId)
                .OrderBy(h => h.Timestamp)
                .ToList();
        }
    }
}