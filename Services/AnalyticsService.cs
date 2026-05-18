using SwiftShip.Data;

namespace SwiftShip.Services
{
    public static class AnalyticsService
    {
        public static void ShowTopDestinationCities(
            int top = 5
        )
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Top Destination Cities ====="
            );

            var cities =
                InMemoryDatabase.Shipments
                .GroupBy(s => s.DestinationCity)
                .Select(g => new
                {
                    City = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(top);

            foreach (var city in cities)
            {
                Console.WriteLine(
                    $"{city.City} : {city.Count}"
                );
            }
        }

        public static void ShowRevenueAnalytics()
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Revenue Analytics ====="
            );

            double totalRevenue =
                InMemoryDatabase.Shipments
                .Sum(s => s.EstimatedCost);

            double averageRevenue =
                InMemoryDatabase.Shipments.Any()
                ?
                InMemoryDatabase.Shipments
                    .Average(s => s.EstimatedCost)
                :
                0;

            Console.WriteLine(
                $"Total Revenue : ₹{totalRevenue}"
            );

            Console.WriteLine(
                $"Average Shipment Revenue : " +
                $"₹{Math.Round(averageRevenue, 2)}"
            );
        }

        public static void ShowShipmentTrend()
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Shipment Trends ====="
            );

            var trends =
                InMemoryDatabase.Shipments
                .GroupBy(s => s.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date);

            foreach (var trend in trends)
            {
                Console.WriteLine(
                    $"{trend.Date:dd-MM-yyyy} : " +
                    $"{trend.Count} shipments"
                );
            }
        }

        public static void ShowDeliveryTypeAnalytics()
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Delivery Type Analytics ====="
            );

            var deliveryTypes =
                InMemoryDatabase.Shipments
                .GroupBy(s => s.DeliveryType)
                .Select(g => new
                {
                    Type = g.Key,
                    Count = g.Count()
                });

            foreach (var item in deliveryTypes)
            {
                Console.WriteLine(
                    $"{item.Type} : {item.Count}"
                );
            }
        }

        public static void ShowWeightAnalytics()
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Weight Analytics ====="
            );

            if (!InMemoryDatabase.Shipments.Any())
            {
                Console.WriteLine(
                    "No shipment data available."
                );

                return;
            }

            double totalWeight =
                InMemoryDatabase.Shipments
                .Sum(s => s.WeightKg);

            double averageWeight =
                InMemoryDatabase.Shipments
                .Average(s => s.WeightKg);

            double maxWeight =
                InMemoryDatabase.Shipments
                .Max(s => s.WeightKg);

            Console.WriteLine(
                $"Total Weight : {totalWeight} kg"
            );

            Console.WriteLine(
                $"Average Weight : " +
                $"{Math.Round(averageWeight, 2)} kg"
            );

            Console.WriteLine(
                $"Maximum Weight : {maxWeight} kg"
            );
        }
    }
}