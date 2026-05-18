using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class DashboardService
    {
        public static void ShowAdminDashboard()
        {
            Console.WriteLine();
            Console.WriteLine("===== Admin Dashboard =====");
            Console.WriteLine();

            Console.WriteLine(
                $"Total Shipments : " +
                $"{InMemoryDatabase.Shipments.Count}"
            );

            Console.WriteLine(
                $"Active Users : " +
                $"{InMemoryDatabase.Users.Count}"
            );

            Console.WriteLine(
                $"In Transit : " +
                $"{GetShipmentCountByStatus(
                    ShipmentStatus.InTransit
                )}"
            );

            Console.WriteLine(
                $"Delivered : " +
                $"{GetShipmentCountByStatus(
                    ShipmentStatus.Delivered
                )}"
            );
        }

        public static void ShowStaffDashboard()
        {
            Console.WriteLine();
            Console.WriteLine("===== Staff Dashboard =====");
            Console.WriteLine();

            Console.WriteLine(
                $"Total Shipments : " +
                $"{InMemoryDatabase.Shipments.Count}"
            );

            Console.WriteLine(
                $"Pending : " +
                $"{GetShipmentCountByStatus(
                    ShipmentStatus.Pending
                )}"
            );

            Console.WriteLine(
                $"In Transit : " +
                $"{GetShipmentCountByStatus(
                    ShipmentStatus.InTransit
                )}"
            );

            Console.WriteLine(
                $"Delivered : " +
                $"{GetShipmentCountByStatus(
                    ShipmentStatus.Delivered
                )}"
            );
        }

        public static void ShowCustomerDashboard(
            User user
        )
        {
            var myShipments =
                InMemoryDatabase.Shipments
                .Where(s => s.CreatedBy == user.Id)
                .ToList();

            Console.WriteLine();
            Console.WriteLine(
                "===== Customer Dashboard ====="
            );

            Console.WriteLine();

            Console.WriteLine(
                $"My Shipments : " +
                $"{myShipments.Count}"
            );

            Console.WriteLine(
                $"Pending : " +
                $"{myShipments.Count(s =>
                    s.Status ==
                    ShipmentStatus.Pending
                )}"
            );

            Console.WriteLine(
                $"In Transit : " +
                $"{myShipments.Count(s =>
                    s.Status ==
                    ShipmentStatus.InTransit
                )}"
            );

            Console.WriteLine(
                $"Delivered : " +
                $"{myShipments.Count(s =>
                    s.Status ==
                    ShipmentStatus.Delivered
                )}"
            );
        }

        private static int GetShipmentCountByStatus(
            string status
        )
        {
            return InMemoryDatabase.Shipments
                .Count(s => s.Status == status);
        }
    }
}