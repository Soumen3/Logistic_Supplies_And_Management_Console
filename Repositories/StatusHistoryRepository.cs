using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Repositories
{
    public static class StatusHistoryRepository
    {
        public static void Add(
            StatusHistory history
        )
        {
            InMemoryDatabase.StatusHistories
                .Add(history);
        }

        public static List<StatusHistory> GetAll()
        {
            return InMemoryDatabase.StatusHistories;
        }

        public static StatusHistory? GetById(int id)
        {
            return InMemoryDatabase.StatusHistories
                .FirstOrDefault(h => h.Id == id);
        }

        public static List<StatusHistory>
            GetByShipmentId(string shipmentId)
        {
            return InMemoryDatabase.StatusHistories
                .Where(h =>
                    h.ShipmentId == shipmentId
                )
                .OrderBy(h => h.Timestamp)
                .ToList();
        }

        public static List<StatusHistory>
            GetByUserId(string userId)
        {
            return InMemoryDatabase.StatusHistories
                .Where(h =>
                    h.UpdatedBy == userId
                )
                .OrderByDescending(h =>
                    h.Timestamp
                )
                .ToList();
        }

        public static void Remove(int id)
        {
            StatusHistory? history =
                GetById(id);

            if (history != null)
            {
                InMemoryDatabase.StatusHistories
                    .Remove(history);
            }
        }
    }
}