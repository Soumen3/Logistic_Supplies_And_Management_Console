using SwiftShip.Exceptions;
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
                ConsoleHelper.PrintHeader("Customer Dashboard");
                Console.WriteLine("1. Create Shipment");
                Console.WriteLine("2. View My Shipments");
                Console.WriteLine("3. Track Shipment");
                Console.WriteLine("4. Estimate Cost");
                Console.WriteLine("5. Logout");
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
                        CostEstimate();
                        break;
                    case "5":
                        Logout(user);
                        running = false;
                        break;
                }
            }
        }

        private static void Logout(User user)
        {
            SessionService.Logout(user.Id);
            ConsoleHelper.PrintSuccess("You have been logged out.");
            ConsoleHelper.Pause();
        }
    

        private static void CreateShipment(User user)
        {
            try
            {
                ConsoleHelper.PrintHeader("Shipment Creation");

                Console.Write("Sender Name: ");
                string senderName = Console.ReadLine()!;
                FieldValidator.ValidateName(senderName);

                Console.Write("Sender Phone: ");
                string senderPhone = Console.ReadLine()!;
                FieldValidator.ValidatePhone(senderPhone);

                Console.Write("Sender Address: ");
                string senderAddress = Console.ReadLine()!;
                FieldValidator.ValidateAddress(senderAddress);

                Console.Write("Source City: ");
                string sourceCity = Console.ReadLine()!;
                FieldValidator.ValidateCity(sourceCity);

                Console.Write("Receiver Name: ");
                string receiverName = Console.ReadLine()!;
                FieldValidator.ValidateName(receiverName);

                Console.Write("Receiver Phone: ");
                string receiverPhone = Console.ReadLine()!;
                FieldValidator.ValidatePhone(receiverPhone);

                Console.Write("Receiver Address: ");
                string receiverAddress = Console.ReadLine()!;
                FieldValidator.ValidateAddress(receiverAddress);

                Console.Write("Destination City: ");
                string destinationCity = Console.ReadLine()!;
                FieldValidator.ValidateCity(destinationCity);

                Console.Write("Weight (kg): ");
                double weightKg = Convert.ToDouble(Console.ReadLine());
                FieldValidator.ValidateWeight(weightKg);

                Console.Write("Delivery Type (standard/express): ");
                string deliveryType = Console.ReadLine()!;
                FieldValidator.ValidateDeliveryType(deliveryType);

                if (!ShowEstimation(sourceCity, destinationCity, weightKg, deliveryType))
                {
                    ConsoleHelper.Pause();
                    return;
                }

                string confirm;
                do
                {
                    Console.Write("\nConfirm shipment (Y/N): ");
                    confirm = Console.ReadLine()!.Trim().ToUpper();
                } while (confirm != "Y" && confirm != "N");

                if (confirm == "Y")
                {
                    var shipment = ShipmentService.CreateShipment(
                        senderName, senderPhone, senderAddress, sourceCity,
                        receiverName, receiverPhone, receiverAddress, destinationCity,
                        weightKg, deliveryType, user.Id
                    );
                    ConsoleHelper.PrintSuccess($"Shipment created successfully! Your tracking code is: {shipment.ShipmentCode}");
                }
                else
                {
                    ConsoleHelper.PrintInfo("Shipment creation cancelled.");
                }
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            catch (FormatException)
            {
                ConsoleHelper.PrintError("Invalid input format. Please enter a valid number for weight.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
            }
            ConsoleHelper.Pause();
        }

        private static void ViewMyShipments(User user)
        {
            ConsoleHelper.PrintHeader("All Shipments");
            var shipments = ShipmentService.GetShipmentsByUser(user.Id);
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
            Console.Write("Enter Shipment Code: ");
            string code = Console.ReadLine()!.Trim();
            Shipment? shipment = ShipmentService.TrackShipment(code);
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

        public static void CostEstimate()
        {
            try
            {
                ConsoleHelper.PrintHeader("Cost Estimation");

                Console.Write("Source City: ");
                string sourceCity = Console.ReadLine()!;
                FieldValidator.ValidateCity(sourceCity);

                Console.Write("Destination City: ");
                string destinationCity = Console.ReadLine()!;
                FieldValidator.ValidateCity(destinationCity);

                Console.Write("Weight (kg): ");
                double weightKg = Convert.ToDouble(Console.ReadLine());
                FieldValidator.ValidateWeight(weightKg);

                Console.Write("Delivery Type (standard/express): ");
                string deliveryType = Console.ReadLine()!;
                FieldValidator.ValidateDeliveryType(deliveryType);

                int distance = DistanceService.CalculateDistance(sourceCity, destinationCity);
                ShippingEstimate estimate = ShippingCalculator.Calculate(distance, Convert.ToSingle(weightKg), deliveryType);

                Console.WriteLine($"\nEstimated Cost: {estimate.Cost:C}");
                Console.WriteLine($"Distance: {estimate.DistanceKm} km");
                Console.WriteLine($"Estimated Delivery: {estimate.EstimatedDaysMin}-{estimate.EstimatedDaysMax} days");
                Console.WriteLine($"Subtotal: {estimate.Subtotal:C}");
                Console.WriteLine($"GST (18%): {estimate.Gst:C}");
                Console.WriteLine($"Fuel Surcharge: {estimate.FuelSurcharge:C}");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            catch (FormatException)
            {
                ConsoleHelper.PrintError("Invalid input format. Please enter a valid number for weight.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
            }
            ConsoleHelper.Pause();
        }

        public static bool ShowEstimation(
            string sourceCity,
            string destinationCity,
            double weightKg,
            string deliveryType
        )
        {
            try
            {
                int distance = DistanceService.CalculateDistance(
                    sourceCity,
                    destinationCity
                );

                ShippingEstimate estimate =
                    ShippingCalculator.Calculate(distance, Convert.ToSingle(weightKg), deliveryType);

                ConsoleHelper.PrintHeader(
                       "Cost Estimation"
                );
                Console.WriteLine($"Cost: {estimate.Cost}");
                Console.WriteLine($"Distance: {estimate.DistanceKm}");
                Console.WriteLine($"Days: {estimate.EstimatedDaysMin}-{estimate.EstimatedDaysMax}");
                Console.WriteLine($"Subtotal: {estimate.Subtotal}");
                Console.WriteLine($"GST: {estimate.Gst}");
                Console.WriteLine($"Fule Charge: {estimate.FuelSurcharge}");
                return true;
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
                return false;
            }
        }
    }
}