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
            ConsoleHelper.PrintHeader("All Shipments");
            var shipments = ShipmentService.GetAllShipments();
            SwiftShip.UI.ShipmentUI.PrintShipmentTableHeader();
            foreach (var shipment in shipments)
            {
                SwiftShip.UI.ShipmentUI.PrintShipmentRow(shipment);
            }
            ConsoleHelper.Pause();
        }

        private static void TrackShipment()
        {
            ConsoleHelper.PrintHeader("Track Shipment");
            Console.Write("Shipment Code: ");
            string code = Console.ReadLine()!;
            var shipment = ShipmentService.TrackShipment(code);
            if (shipment == null)
            {
                ConsoleHelper.PrintError("Shipment not found.");
            }
            else
            {
                SwiftShip.UI.ShipmentUI.PrintShipmentDetail(shipment);
            }
            ConsoleHelper.Pause();
        }

        private static void UpdateShipmentStatus(
            User staffUser
        )
        {
            ConsoleHelper.PrintHeader("Update Shipment Status");
            Console.Write("Shipment Code: ");

            string shipmentCode =
                Console.ReadLine()!.Trim();

            Console.Write("New Status: ");

            string status =
                Console.ReadLine()!.Trim();

            Console.Write("Notes: ");

            string notes =
                Console.ReadLine()!.Trim();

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