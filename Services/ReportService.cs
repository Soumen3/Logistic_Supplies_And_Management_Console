using SwiftShip.Data;

namespace SwiftShip.Services
{
    public static class ReportService
    {
        public static void DisplayShipmentStatusReport()
        {
            var groupedData =
                InMemoryDatabase.Shipments
                .GroupBy(s => s.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                });

            Console.WriteLine();
            Console.WriteLine("Shipment Status Report");
            Console.WriteLine("======================");

            foreach (var item in groupedData)
            {
                Console.WriteLine(
                    $"{item.Status} : {item.Count}"
                );
            }
        }

        public static void DisplayCityReport()
        {
            var groupedData =
                InMemoryDatabase.Shipments
                .GroupBy(s => s.DestinationCity)
                .Select(g => new
                {
                    City = g.Key,
                    Count = g.Count()
                });

            Console.WriteLine();
            Console.WriteLine("City Shipment Report");
            Console.WriteLine("====================");

            foreach (var item in groupedData)
            {
                Console.WriteLine(
                    $"{item.City} : {item.Count}"
                );
            }
        }
    }
}