using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Repositories
{
    public static class ShipmentRepository
    {
        public static void Add(Shipment shipment)
        {
            InMemoryDatabase.Shipments.Add(shipment);
        }

        public static List<Shipment> GetAll()
        {
            return InMemoryDatabase.Shipments;
        }

        public static Shipment? GetById(string id)
        {
            return InMemoryDatabase.Shipments
                .FirstOrDefault(s => s.Id == id);
        }

        public static Shipment? GetByCode(
            string shipmentCode
        )
        {
            return InMemoryDatabase.Shipments
                .FirstOrDefault(s =>
                    s.ShipmentCode == shipmentCode
                );
        }

        public static List<Shipment> GetByUserId(
            string userId
        )
        {
            return InMemoryDatabase.Shipments
                .Where(s => s.CreatedBy == userId)
                .ToList();
        }

        public static List<Shipment> GetByStatus(
            string status
        )
        {
            return InMemoryDatabase.Shipments
                .Where(s => s.Status == status)
                .ToList();
        }

        public static List<Shipment> GetByCity(
            string city
        )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.SourceCity == city ||
                    s.DestinationCity == city
                )
                .ToList();
        }

        public static void Remove(string id)
        {
            Shipment? shipment = GetById(id);

            if (shipment != null)
            {
                InMemoryDatabase.Shipments
                    .Remove(shipment);
            }
        }
    }
}