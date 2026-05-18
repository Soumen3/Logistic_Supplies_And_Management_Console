using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class SearchService
    {
        public static List<Shipment>
            SearchByShipmentCode(string code)
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.ShipmentCode
                    .Contains(
                        code,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByStatus(string status)
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.Status.Equals(
                        status,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        public static List<Shipment>
            SearchBySourceCity(string city)
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.SourceCity.Equals(
                        city,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByDestinationCity(
                string city
            )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.DestinationCity.Equals(
                        city,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByCustomerPhone(
                string phone
            )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.SenderPhone == phone
                    ||
                    s.ReceiverPhone == phone
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByDeliveryType(
                string deliveryType
            )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.DeliveryType.Equals(
                        deliveryType,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByDateRange(
                DateTime startDate,
                DateTime endDate
            )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.CreatedAt >= startDate
                    &&
                    s.CreatedAt <= endDate
                )
                .ToList();
        }

        public static List<Shipment>
            SearchByWeightRange(
                double minWeight,
                double maxWeight
            )
        {
            return InMemoryDatabase.Shipments
                .Where(s =>
                    s.WeightKg >= minWeight
                    &&
                    s.WeightKg <= maxWeight
                )
                .ToList();
        }

        public static List<Shipment>
            AdvancedSearch(
                string? status = null,
                string? city = null,
                string? deliveryType = null
            )
        {
            IEnumerable<Shipment> query =
                InMemoryDatabase.Shipments;

            if (!string.IsNullOrWhiteSpace(
                status
            ))
            {
                query = query.Where(s =>
                    s.Status.Equals(
                        status,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                );
            }

            if (!string.IsNullOrWhiteSpace(
                city
            ))
            {
                query = query.Where(s =>
                    s.SourceCity.Equals(
                        city,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                    ||
                    s.DestinationCity.Equals(
                        city,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                );
            }

            if (!string.IsNullOrWhiteSpace(
                deliveryType
            ))
            {
                query = query.Where(s =>
                    s.DeliveryType.Equals(
                        deliveryType,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                );
            }

            return query.ToList();
        }

        public static void DisplaySearchResults(
            List<Shipment> shipments
        )
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Search Results ====="
            );

            Console.WriteLine();

            if (!shipments.Any())
            {
                Console.WriteLine(
                    "No shipments found."
                );

                return;
            }

            foreach (var shipment in shipments)
            {
                Console.WriteLine(
                    $"{shipment.ShipmentCode} | " +
                    $"{shipment.Status} | " +
                    $"{shipment.SourceCity} -> " +
                    $"{shipment.DestinationCity} | " +
                    $"₹{shipment.EstimatedCost}"
                );
            }
        }
    }
}