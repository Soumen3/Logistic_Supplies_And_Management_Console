using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utilities;
using SwiftShip.Utils;

namespace SwiftShip.Menus
{
    public static class AdminMenu
    {
        public static void Show(User adminUser)
        {
            bool running = true;

            while (running)
            {
                ConsoleHelper.PrintHeader("Admin Dashboard");
                Console.WriteLine($"Total Shipments : {InMemoryDatabase.Shipments.Count}");
                Console.WriteLine($"Active Users : {InMemoryDatabase.Users.Count}");
                Console.WriteLine();
                Console.WriteLine("1. Create Staff");
                Console.WriteLine("2. View Shipments");
                Console.WriteLine("3. Track Shipment");
                Console.WriteLine("4. Update Shipment Status");
                Console.WriteLine("5. View Reports");
                Console.WriteLine("6. Delete All Data");
                Console.WriteLine("7. Logout");
                Console.Write("Choose Option: ");
                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateStaff();
                        break;
                    case "2":
                        ViewShipments();
                        break;
                    case "3":
                        TrackShipment();
                        break;
                    case "4":
                        UpdateShipmentStatus(adminUser);
                        break;
                    case "5":
                        ViewReports();
                        break;
                    case "6":
                        ConfirmAndDeleteAllData();
                        Logout(adminUser);
                        running = false;
                        break;
                    case "7":
                        Logout(adminUser);
                        running = false;
                        break;
                }
            }
        }

        private static void Logout(User adminUser)
        {
            SessionService.Logout(adminUser.Id);
            ConsoleHelper.PrintSuccess("You have been logged out.");
            ConsoleHelper.Pause();
        }

        private static void ConfirmAndDeleteAllData()
        {
            ConsoleHelper.PrintWarning("This will delete ALL data and cannot be undone.");
            Console.Write("Are you sure you want to continue? (Y/N): ");
            string? confirm = Console.ReadLine()?.Trim();
            if (confirm != null && confirm.ToUpper() == "Y")
            {
                SwiftShip.Utilities.DataCleaner.DeleteAllData();
                ConsoleHelper.PrintSuccess("All data deleted. Please restart the application.");
            }
            else
            {
                ConsoleHelper.PrintInfo("Data deletion cancelled.");
            }
            ConsoleHelper.Pause();
        }

        private static void CreateStaff()
        {
            ConsoleHelper.PrintHeader("Create Staff Account");
            Console.Write("Full Name: ");
            string fullName = Console.ReadLine()!;

            Console.Write("Email: ");
            string email = Console.ReadLine()!;

            Console.Write("Phone: ");
            string phone = Console.ReadLine()!;

            Console.Write("Password: ");
            string password = ConsoleHelper.ReadPassword();

            User staff = new User
            {
                Id = Guid.NewGuid().ToString(),

                FullName = fullName,

                Email = email,

                Phone = phone,

                PasswordHash =
                    HashHelper.ComputeSha256Hash(
                        password
                    ),

                Role = Roles.Staff,

                CreatedAt = DateTime.Now
            };

            InMemoryDatabase.Users.Add(staff);

            ConsoleHelper.PrintSuccess(
                "Staff created successfully."
            );

            ConsoleHelper.Pause();
        }

        private static void ViewShipments()
        {
            ConsoleHelper.PrintHeader("View All Shipments");
            var shipments = ShipmentService.GetAllShipments();
            SwiftShip.UI.ShipmentUI.PrintShipmentTableHeader();
            foreach (var shipment in shipments)
            {
                SwiftShip.UI.ShipmentUI.PrintShipmentRow(shipment);
            }
            ConsoleHelper.Pause();
        }

        private static void UpdateShipmentStatus(
            User adminUser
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
                    adminUser.Id,
                    notes
                );

            ConsoleHelper.PrintSuccess(
                "Shipment updated successfully."
            );

            ConsoleHelper.Pause();
        }

        private static void ViewReports()
        {
            ConsoleHelper.PrintHeader("View Reports");
            ReportService.DisplayShipmentStatusReport();
            ReportService.DisplayCityReport();
            ReportService.DisplayUserActivityReport();
            ConsoleHelper.Pause();
        }

        private static void TrackShipment()
        {
            ConsoleHelper.PrintHeader("Track Shipment");
            Console.Write("Enter Shipment Code: ");
            string? shipmentCode = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(shipmentCode))
            {
                ConsoleHelper.PrintError("Shipment code cannot be empty.");
                ConsoleHelper.Pause();
                return;
            }

            try
            {
                var shipment = ShipmentService.TrackShipment(shipmentCode);
                if (shipment != null)
                {
                    SwiftShip.UI.ShipmentUI.PrintShipmentDetail(shipment);
                }
                else
                {
                    ConsoleHelper.PrintError("Shipment not found.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"An error occurred: {ex.Message}");
            }
            ConsoleHelper.Pause();
        }
    }
}