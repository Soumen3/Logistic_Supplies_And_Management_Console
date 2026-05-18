using System;
using System.Collections.Generic;

namespace SwiftShip.Services
{
    public record CityCoordinate(double Lat, double Lon);

    public record ShippingEstimate(
        float  Cost,
        int    DistanceKm,
        int    EstimatedDaysMin,
        int    EstimatedDaysMax,
        float  Subtotal,
        float  Gst,
        float  FuelSurcharge
    );

    public static class ShippingCalculator
    {
        // ── City Coordinate Matrix ────────────────────────────────────────────
        public static readonly Dictionary<string, CityCoordinate> CityCoords =
            new(StringComparer.OrdinalIgnoreCase)
        {
            ["Mumbai"]    = new(19.0760, 72.8777),
            ["Delhi"]     = new(28.6139, 77.2090),
            ["Bangalore"] = new(12.9716, 77.5946),
            ["Chennai"]   = new(13.0827, 80.2707),
            ["Hyderabad"] = new(17.3850, 78.4867),
            ["Kolkata"]   = new(22.5726, 88.3639),
            ["Pune"]      = new(18.5204, 73.8567),
            ["Ahmedabad"] = new(23.0225, 72.5714),
            ["Jaipur"]    = new(26.9124, 75.7873),
            ["Lucknow"]   = new(26.8467, 80.9462),
        };

        // ── Haversine Formula ─────────────────────────────────────────────────
        public static int CalculateDistance(string sourceCity, string destCity)
        {
            if (!CityCoords.TryGetValue(sourceCity, out var c1))
                throw new ArgumentException($"City '{sourceCity}' is not in our supported city database.");
            if (!CityCoords.TryGetValue(destCity, out var c2))
                throw new ArgumentException($"City '{destCity}' is not in our supported city database.");

            double dLat = ToRad(c2.Lat - c1.Lat);
            double dLon = ToRad(c2.Lon - c1.Lon);
            double a = Math.Pow(Math.Sin(dLat / 2), 2)
                     + Math.Cos(ToRad(c1.Lat)) * Math.Cos(ToRad(c2.Lat))
                     * Math.Pow(Math.Sin(dLon / 2), 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double straightLine = 6371 * c;
            return (int)Math.Round(straightLine * 1.35);
        }

        private static double ToRad(double deg) => deg * Math.PI / 180.0;

        // ── Weight Slab Multiplier ────────────────────────────────────────────
        public static float GetWeightMultiplier(float weightKg) => weightKg switch
        {
            <= 0.5f  => 0.5f,
            <= 1.0f  => 1.0f,
            <= 3.0f  => 1.1f,
            <= 5.0f  => 1.2f,
            <= 10.0f => 1.3f,
            <= 20.0f => 1.4f,
            <= 50.0f => 1.5f,
            _        => 1.7f,
        };

        // ── Pricing ───────────────────────────────────────────────────────────
        public static ShippingEstimate Calculate(int distanceKm, float weightKg, string deliveryType)
        {
            bool isExpress = deliveryType.Equals("express", StringComparison.OrdinalIgnoreCase);

            float baseFare     = isExpress ? 150f   : 80f;
            float pricePerKm   = isExpress ? 0.12f  : 0.08f;
            float pricePerKg   = isExpress ? 28f    : 18f;
            int   speedPerDay  = isExpress ? 700    : 400;
            int   daysBuffer   = isExpress ? 0      : 1;

            float distCharge   = distanceKm * pricePerKm;
            float weightMult   = GetWeightMultiplier(weightKg);
            float weightCharge = weightKg * pricePerKg * weightMult;
            float subtotal     = baseFare + distCharge + weightCharge;
            float gst          = subtotal * 0.18f;
            float fuelSurcharge= subtotal * 0.04f;
            float total        = (float)Math.Round(subtotal + gst + fuelSurcharge);

            int travelDays = (int)Math.Ceiling((double)distanceKm / speedPerDay);
            int minDays    = Math.Max(1, travelDays);
            int maxDays    = minDays + 1 + daysBuffer;

            return new ShippingEstimate(total, distanceKm, minDays, maxDays, subtotal, gst, fuelSurcharge);
        }

        public static string ListCities() =>
            string.Join(", ", CityCoords.Keys);
    }
}