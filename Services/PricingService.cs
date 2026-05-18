using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class PricingService
    {
        public static PriceEstimate CalculateEstimate(
            int distanceKm,
            double weightKg,
            string deliveryType
        )
        {
            double baseFare;
            double pricePerKm;
            double pricePerKg;
            int speedPerDay;
            int daysBuffer;

            if (deliveryType.ToLower() == "express")
            {
                baseFare = 150;
                pricePerKm = 0.12;
                pricePerKg = 28;
                speedPerDay = 700;
                daysBuffer = 0;
            }
            else
            {
                baseFare = 80;
                pricePerKm = 0.08;
                pricePerKg = 18;
                speedPerDay = 400;
                daysBuffer = 1;
            }

            double weightMultiplier = GetWeightMultiplier(weightKg);

            double distanceCharge = distanceKm * pricePerKm;

            double weightCharge =
                weightKg *
                pricePerKg *
                weightMultiplier;

            double subtotal =
                baseFare +
                distanceCharge +
                weightCharge;

            double gst = subtotal * 0.18;

            double fuelSurcharge = subtotal * 0.04;

            double totalCost =
                subtotal +
                gst +
                fuelSurcharge;

            int travelDays =
                (int)Math.Ceiling(
                    (double)distanceKm / speedPerDay
                );

            int estimatedDays =
                Math.Max(1, travelDays)
                + 1
                + daysBuffer;

            return new PriceEstimate
            {
                TotalCost = Math.Round(totalCost),

                EstimatedDays = estimatedDays,

                DistanceKm = distanceKm
            };
        }

        private static double GetWeightMultiplier(
            double weight
        )
        {
            if (weight <= 0.5) return 0.5;

            if (weight <= 1) return 1.0;

            if (weight <= 3) return 1.1;

            if (weight <= 5) return 1.2;

            if (weight <= 10) return 1.3;

            if (weight <= 20) return 1.4;

            if (weight <= 50) return 1.5;

            return 1.7;
        }
    }
}