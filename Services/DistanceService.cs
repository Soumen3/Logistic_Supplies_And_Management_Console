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
            if (!CityCoordinates.Cities.ContainsKey(sourceCity))
            {
                throw new Exception("Source city not supported.");
            }

            if (!CityCoordinates.Cities.ContainsKey(destinationCity))
            {
                throw new Exception("Destination city not supported.");
            }

            var source = CityCoordinates.Cities[sourceCity];

            var destination = CityCoordinates.Cities[destinationCity];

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