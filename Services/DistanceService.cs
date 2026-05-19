using SwiftShip.Constants;

namespace SwiftShip.Services
{
    public static class DistanceService
    {
        public static int CalculateDistance(
            string sourceCity,
            string destinationCity
        )
        {

            // Normalize input to match dictionary keys (assume keys are Title Case)
            string normSource = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(sourceCity.Trim().ToLower());
            string normDest = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(destinationCity.Trim().ToLower());

            if (!CityCoordinates.Cities.ContainsKey(normSource))
            {
                throw new Exception("Source city not supported.");
            }

            if (!CityCoordinates.Cities.ContainsKey(normDest))
            {
                throw new Exception("Destination city not supported.");
            }

            var source = CityCoordinates.Cities[normSource];
            var destination = CityCoordinates.Cities[normDest];

            double lat1 = DegreesToRadians(source.Lat);

            double lon1 = DegreesToRadians(source.Lon);

            double lat2 = DegreesToRadians(destination.Lat);

            double lon2 = DegreesToRadians(destination.Lon);

            double dLat = lat2 - lat1;

            double dLon = lon2 - lon1;

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                +
                Math.Cos(lat1) * Math.Cos(lat2)
                *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a)
            );

            double straightDistance = 6371 * c;

            double roadDistance = straightDistance * 1.35;

            return (int)Math.Round(roadDistance);
        }

        private static double DegreesToRadians(double degree)
        {
            return degree * (Math.PI / 180);
        }
    }
}