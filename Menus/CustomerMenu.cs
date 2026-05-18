using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utilities;
using SwiftShip.Utils;

namespace SwiftShip.Menus
{
    public static class CustomerMenu
    {
        public static void Show(User user)
        {
            bool running = true;

            while (running)
            {
                ConsoleHelper.PrintHeader(
                    "Customer Dashboard"
                );

                Console.WriteLine("1. Create Shipment");
                Console.WriteLine("2. View My Shipments");
                Console.WriteLine("3. Track Shipment");
                Console.WriteLine("4. Logout");

                Console.Write("Choose Option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        CreateShipment(user);

                        break;

                    case "2":

                        ViewMyShipments(user);

                        break;

                    case "3":

                        TrackShipment();

                        break;

                    case "4":

                        running = false;

                        break;
                }
            }
        }

        private static void CreateShipment(User user)
        {
            Console.Write("Sender Name: ");
            string senderName = Console.ReadLine()!;

            Console.Write("Sender Phone: ");
            string senderPhone = Console.ReadLine()!;

            Console.Write("Sender Address: ");
            string senderAddress = Console.ReadLine()!;

            Console.Write("Source City: ");
            string sourceCity = Console.ReadLine()!;

            Console.Write("Receiver Name: ");
            string receiverName = Console.ReadLine()!;

            Console.Write("Receiver Phone: ");
            string receiverPhone = Console.ReadLine()!;

            Console.Write("Receiver Address: ");
            string receiverAddress = Console.ReadLine()!;

            Console.Write("Destination City: ");
            string destinationCity = Console.ReadLine()!;

            Console.Write("Weight (kg): ");
            double weightKg =
                Convert.ToDouble(Console.ReadLine());

            Console.Write("Delivery Type: ");
            string deliveryType = Console.ReadLine()!;

            Shipment shipment =
                ShipmentService.CreateShipment(
                    senderName,
                    senderPhone,
                    senderAddress,
                    sourceCity,
                    receiverName,
                    receiverPhone,
                    receiverAddress,
                    destinationCity,
                    weightKg,
                    deliveryType,
                    user.Id
                );

            ConsoleHelper.PrintSuccess(
                $"Shipment Created: {shipment.ShipmentCode}"
            );

            ConsoleHelper.Pause();
        }

        private static void ViewMyShipments(User user)
        {
            var shipments =
                ShipmentService.GetShipmentsByUser(
                    user.Id
                );

            foreach (var shipment in shipments)
            {
                Console.WriteLine(
                    $"{shipment.ShipmentCode} | " +
                    $"{shipment.Status} | " +
                    $"₹{shipment.EstimatedCost}"
                );
            }

            ConsoleHelper.Pause();
        }

        private static void TrackShipment()
        {
            Console.Write("Enter Shipment Code: ");

            string code = Console.ReadLine()!;

            Shipment? shipment =
                ShipmentService.TrackShipment(code);

            if (shipment == null)
            {
                ConsoleHelper.PrintError(
                    "Shipment not found."
                );
            }
            else
            {
                Console.WriteLine(
                    $"Code: {shipment.ShipmentCode}"
                );

                Console.WriteLine(
                    $"Status: {shipment.Status}"
                );

                Console.WriteLine(
                    $"From: {shipment.SourceCity}"
                );

                Console.WriteLine(
                    $"To: {shipment.DestinationCity}"
                );
            }

            ConsoleHelper.Pause();
        }
    }
}