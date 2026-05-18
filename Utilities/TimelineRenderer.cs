using SwiftShip.Models;

namespace SwiftShip.Utilities
{
    public static class TimelineRenderer
    {
        public static void RenderShipmentTimeline(
            List<StatusHistory> histories
        )
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Shipment Timeline ====="
            );

            Console.WriteLine();

            if (!histories.Any())
            {
                Console.WriteLine(
                    "No tracking history available."
                );

                return;
            }

            foreach (var history in histories)
            {
                Console.ForegroundColor =
                    GetStatusColor(history.Status);

                Console.WriteLine(
                    $"● [{history.Timestamp:dd-MM-yyyy HH:mm}]"
                );

                Console.WriteLine(
                    $"  Status : {history.Status}"
                );

                Console.WriteLine(
                    $"  Notes  : {history.Notes}"
                );

                Console.WriteLine(
                    "  |"
                );

                Console.ResetColor();
            }
        }

        private static ConsoleColor GetStatusColor(
            string status
        )
        {
            return status.ToLower() switch
            {
                "pending" =>
                    ConsoleColor.Yellow,

                "processing" =>
                    ConsoleColor.Cyan,

                "in_transit" =>
                    ConsoleColor.Blue,

                "delivered" =>
                    ConsoleColor.Green,

                "cancelled" =>
                    ConsoleColor.Red,

                _ =>
                    ConsoleColor.White
            };
        }
    }
}