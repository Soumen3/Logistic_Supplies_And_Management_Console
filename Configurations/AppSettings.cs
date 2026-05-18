namespace SwiftShip.Configurations
{
    public static class AppSettings
    {
        // Developer Settings
        public static string DeveloperToken =>
            "SwiftShipDevSecret2026";

        // Tax & Charges
        public static double GstPercentage =>
            0.18;

        public static double FuelSurchargePercentage =>
            0.04;

        // Session Settings
        public static int SessionExpiryDays =>
            7;

        // Shipment Settings
        public static int MaxShipmentWeightKg =>
            2000;

        public static int MinPasswordLength =>
            6;

        // Standard Delivery Settings
        public static int StandardSpeedPerDay =>
            400;

        public static double StandardBaseFare =>
            80;

        public static double StandardPricePerKm =>
            0.08;

        public static double StandardPricePerKg =>
            18;

        public static int StandardBufferDays =>
            1;

        // Express Delivery Settings
        public static int ExpressSpeedPerDay =>
            700;

        public static double ExpressBaseFare =>
            150;

        public static double ExpressPricePerKm =>
            0.12;

        public static double ExpressPricePerKg =>
            28;

        public static int ExpressBufferDays =>
            0;

        // File Storage Paths
        public static string StorageFolder =>
            "Storage";

        public static string UsersFile =>
            "Storage/users.json";

        public static string ShipmentsFile =>
            "Storage/shipments.json";

        public static string SessionsFile =>
            "Storage/sessions.json";

        public static string StatusHistoryFile =>
            "Storage/statusHistory.json";

        // Console UI
        public static string Divider =>
            "======================================";

        public static ConsoleColor SuccessColor =>
            ConsoleColor.Green;

        public static ConsoleColor ErrorColor =>
            ConsoleColor.Red;

        public static ConsoleColor HighlightColor =>
            ConsoleColor.Yellow;
    }
}