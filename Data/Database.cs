using SwiftShip.Models;

namespace SwiftShip.Data
{
    public static class InMemoryDatabase
    {
        public static List<User> Users = new();

        public static List<Shipment> Shipments = new();

        public static List<Session> Sessions = new();

        public static List<StatusHistory> StatusHistories = new();

        public static void ClearAll()
        {
            Users.Clear();
            Shipments.Clear();
            Sessions.Clear();
            StatusHistories.Clear();
        }
    }
}