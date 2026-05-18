using SwiftShip.Models;
using SwiftShip.Utilities;

namespace SwiftShip.Services
{
    public static class NotificationService
    {
        public static void SendShipmentCreatedNotification(
            Shipment shipment
        )
        {
            Console.ForegroundColor =
                ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                " Shipment Created Successfully"
            );

            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                $"Shipment Code : " +
                $"{shipment.ShipmentCode}"
            );

            Console.WriteLine(
                $"Receiver : " +
                $"{shipment.ReceiverName}"
            );

            Console.WriteLine(
                $"Destination : " +
                $"{shipment.DestinationCity}"
            );

            Console.WriteLine(
                $"Estimated Cost : " +
                $"₹{shipment.EstimatedCost}"
            );

            Console.WriteLine(
                $"Estimated Days : " +
                $"{shipment.EstimatedDaysMin} - {shipment.EstimatedDaysMax}"
            );

            Console.ResetColor();
        }

        public static void SendStatusUpdateNotification(
            Shipment shipment,
            string newStatus
        )
        {
            Console.ForegroundColor =
                GetStatusColor(newStatus);

            Console.WriteLine();
            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                " Shipment Status Updated"
            );

            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                $"Shipment Code : " +
                $"{shipment.ShipmentCode}"
            );

            Console.WriteLine(
                $"Current Status : " +
                $"{newStatus}"
            );

            Console.ResetColor();
        }

        public static void SendDeliveryNotification(
            Shipment shipment
        )
        {
            Console.ForegroundColor =
                ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                " Shipment Delivered"
            );

            Console.WriteLine(
                "======================================"
            );

            Console.WriteLine(
                $"Shipment Code : " +
                $"{shipment.ShipmentCode}"
            );

            Console.WriteLine(
                $"Delivered To : " +
                $"{shipment.ReceiverName}"
            );

            Console.WriteLine(
                $"Destination : " +
                $"{shipment.DestinationCity}"
            );

            Console.WriteLine(
                "Package delivered successfully."
            );

            Console.ResetColor();
        }

        public static void SendLoginNotification(
            User user
        )
        {
            Console.ForegroundColor =
                ConsoleColor.Cyan;

            Console.WriteLine();
            Console.WriteLine(
                $"Welcome back, {user.FullName}"
            );

            Console.WriteLine(
                $"Role : {user.Role}"
            );

            Console.WriteLine(
                $"Login Time : " +
                $"{DateTime.Now}"
            );

            Console.ResetColor();
        }

        public static void SendErrorNotification(
            string message
        )
        {
            Console.ForegroundColor =
                ConsoleColor.Red;

            Console.WriteLine();
            Console.WriteLine(
                $"Error : {message}"
            );

            Console.ResetColor();
        }

        public static void SendSuccessNotification(
            string message
        )
        {
            Console.ForegroundColor =
                ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine(message);

            Console.ResetColor();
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