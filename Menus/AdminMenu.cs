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
                ConsoleHelper.PrintHeader(
                    "Admin Dashboard"
                );

                Console.WriteLine(
                    $"Total Shipments : " +
                    $"{InMemoryDatabase.Shipments.Count}"
                );

                Console.WriteLine(
                    $"Active Users : " +
                    $"{InMemoryDatabase.Users.Count}"
                );

                Console.WriteLine();

                Console.WriteLine("1. Create Staff");
                Console.WriteLine("2. View Shipments");
                Console.WriteLine("3. Update Shipment Status");
                Console.WriteLine("4. View Reports");
                Console.WriteLine("5. Logout");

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

                        UpdateShipmentStatus(
                            adminUser
                        );

                        break;

                    case "4":

                        ViewReports();

                        break;

                    case "5":

                        running = false;

                        break;
                }
            }
        }

        private static void CreateStaff()
        {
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
            var shipments =
                ShipmentService.GetAllShipments();

            foreach (var shipment in shipments)
            {
                Console.WriteLine(
                    $"{shipment.ShipmentCode} | " +
                    $"{shipment.Status} | " +
                    $"{shipment.SourceCity} -> " +
                    $"{shipment.DestinationCity}"
                );
            }

            ConsoleHelper.Pause();
        }

        private static void UpdateShipmentStatus(
            User adminUser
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
            ReportService
                .DisplayShipmentStatusReport();

            Console.WriteLine();

            ReportService.DisplayCityReport();

            ConsoleHelper.Pause();
        }
    }
}