using System;

namespace SwiftShip.Utilities
{
    public static class ShipmentCodeGenerator
    {
        public static string GenerateCode()
        {
            Random rand = new Random();
            int num = rand.Next(100000, 999999);
            return $"SS-{num}";
        }
    }
}
