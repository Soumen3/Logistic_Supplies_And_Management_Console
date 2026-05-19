using SwiftShip.Data;
using SwiftShip.Utilities;

namespace SwiftShip.Services
{
    public static class ReportService
    {
        public static void DisplayShipmentStatusReport()
        {
            var statusCounts = InMemoryDatabase.Shipments
                .GroupBy(s => s.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            var totalShipments = InMemoryDatabase.Shipments.Count;
            var totalRevenue = InMemoryDatabase.Shipments.Sum(s => s.EstimatedCost);

            Console.WriteLine("Shipment Status Report");
            TablePrinter.PrintHeader("Metric", "Value");
            TablePrinter.PrintRow("Total Shipments", totalShipments.ToString());
            TablePrinter.PrintRow("Total Revenue", $"${totalRevenue:F2}");
            foreach (var status in statusCounts)
            {
                TablePrinter.PrintRow($"Shipments {status.Key}", status.Value.ToString());
            }
            TablePrinter.PrintFooter();
        }

        public static void DisplayCityReport()
        {
            var cityCounts = InMemoryDatabase.Shipments
                .GroupBy(s => s.DestinationCity)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);

            Console.WriteLine("\nCity Shipment Report (Top 5)");
            TablePrinter.PrintHeader("Destination City", "Shipment Count");
            foreach (var item in cityCounts.Take(5))
            {
                TablePrinter.PrintRow(item.City, item.Count.ToString());
            }
            TablePrinter.PrintFooter();
        }

        public static void DisplayUserActivityReport()
        {
            var userActivity = InMemoryDatabase.Shipments
                .GroupBy(s => s.CreatedBy)
                .Select(g => new
                {
                    UserId = g.Key,
                    ShipmentCount = g.Count(),
                    TotalValue = g.Sum(s => s.EstimatedCost)
                })
                .OrderByDescending(x => x.ShipmentCount);

            Console.WriteLine("\nUser Activity Report");
            TablePrinter.PrintHeader("User ID", "Shipments Created", "Total Value");
            foreach (var user in userActivity)
            {
                var userName = InMemoryDatabase.Users.FirstOrDefault(u => u.Id == user.UserId)?.FullName ?? "Unknown User";
                TablePrinter.PrintRow(userName, user.ShipmentCount.ToString(), $"${user.TotalValue:F2}");
            }
            TablePrinter.PrintFooter();
        }
    }
}