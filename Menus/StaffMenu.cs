using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utilities;
using SwiftShip.Utils;

namespace SwiftShip.Menus
{
    public static class StaffMenu
    {
        public static void Show(User staffUser)
        {
            bool running = true;

            while (running)
            {
                ConsoleHelper.PrintHeader(
                    "Staff Dashboard"
                );

                Console.WriteLine(
                    "1. View All Shipments"
                );

                Console.WriteLine(
                    "2. Track Shipment"
                );

                Console.WriteLine(
                    "3. Update Shipment Status"
                );

                Console.WriteLine(
                    "4. Logout"
                );

                Console.Write("Choose Option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        ViewAllShipments();

                        break;

                    case "2":

                        TrackShipment();

                        break;

                    case "3":

                        UpdateShipmentStatus(
                            staffUser
                        );

                        break;

                    case "4":

                        running = false;

                        break;
                }
            }
        }

        private static void ViewAllShipments()
        {
            var shipments =
                ShipmentService.GetAllShipments();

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
            Console.Write("Shipment Code: ");

            string code = Console.ReadLine()!;

            var shipment =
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
                    $"Status : {shipment.Status}"
                );

                Console.WriteLine(
                    $"From : {shipment.SourceCity}"
                );

                Console.WriteLine(
                    $"To : {shipment.DestinationCity}"
                );
            }

            ConsoleHelper.Pause();
        }

        private static void UpdateShipmentStatus(
            User staffUser
        )
        {
            Console.Write("Shipment Code: ");

            string shipmentCode =
                Console.ReadLine()!;

            Console.Write("New Status: ");

            string status =
                Console.ReadLine()!;

            Console.Write("Notes: ");

            string notes =
                Console.ReadLine()!;

            StatusUpdateService
                .UpdateShipmentStatus(
                    shipmentCode,
                    status,
                    staffUser.Id,
                    notes
                );

            ConsoleHelper.PrintSuccess(
                "Shipment status updated."
            );

            ConsoleHelper.Pause();
        }
    }
}