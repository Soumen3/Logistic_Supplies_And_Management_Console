using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.DTOs;
using SwiftShip.Exceptions;
using SwiftShip.Menus;
using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utilities;
using SwiftShip.Utils;
using SwiftShip.Repositories;

namespace SwiftShip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonStorageService.InitializeStorage();

            JsonStorageService.LoadAllData();

            ConsoleHelper.PrintLogo();
            ConsoleHelper.Pause();

            bool running = true;

            while (running)
            {
                // Check for an active session (first valid session in memory)
                var activeSession = InMemoryDatabase.Sessions.FirstOrDefault(s => s.IsActive && s.ExpiresAt > DateTime.Now);
                if (activeSession != null)
                {
                    var user = UserRepository.GetById(activeSession.UserId);
                    if (user != null)
                    {
                        if (user.Role == Roles.Admin)
                        {
                            AdminMenu.Show(user);
                        }
                        else if (user.Role == Roles.Staff)
                        {
                            StaffMenu.Show(user);
                        }
                        else
                        {
                            CustomerMenu.Show(user);
                        }
                        SessionService.Logout(user.Id);
                        JsonStorageService.SaveAllData();
                        continue;
                    }
                }

                MenuRenderer.RenderMenu(
                    "SwiftShip Logistics System",
                    new List<string>
                    {
                        "Login",
                        "Register Customer",
                        "Developer Bootstrap",
                        "Recover Password",
                        "Exit"
                    }
                );

                int choice = MenuRenderer.GetChoice();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            LoginFlow();
                            break;
                        case 2:
                            RegisterFlow();
                            break;
                        case 3:
                            DeveloperBootstrapFlow();
                            break;
                        case 4:
                            RecoveryFlow();
                            break;
                        case 5:
                            JsonStorageService.SaveAllData();
                            running = false;
                            Console.WriteLine("Exiting application...");
                            break;
                        default:
                            NotificationService.SendErrorNotification("Invalid option selected.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    NotificationService.SendErrorNotification(ex.Message);
                }

                ConsoleHelper.Pause();
            }
        }

        private static void RegisterFlow()
        {
            try
            {
                ConsoleHelper.PrintHeader("Customer Registration");

                Console.Write("Full Name: ");
                string fullName = Console.ReadLine()!;
                FieldValidator.ValidateName(fullName);

                Console.Write("Email: ");
                string email = Console.ReadLine()!;
                FieldValidator.ValidateEmail(email);

                Console.Write("Phone: ");
                string phone = Console.ReadLine()!;
                FieldValidator.ValidatePhone(phone);

                Console.Write("Password: ");
                string password = ConsoleHelper.ReadPassword();
                FieldValidator.ValidatePassword(password);

                User? user = AuthService.RegisterCustomer(fullName, email, password, phone);

                if (user != null)
                {
                    NotificationService.SendSuccessNotification("Registration successful.");
                    AuditLogService.Log(
                        action: "Register",
                        performedBy: user.Id,
                        entityType: "User",
                        entityId: user.Id,
                        details: "Customer registered"
                    );
                    JsonStorageService.SaveAllData();
                }
            }
            catch (ValidationException ex)
            {
                NotificationService.SendErrorNotification(ex.Message);
            }
            catch (Exception ex)
            {
                NotificationService.SendErrorNotification($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void LoginFlow()
        {
            try
            {
                ConsoleHelper.PrintHeader("User Login");

                Console.Write("Email: ");
                string email = Console.ReadLine()!;
                FieldValidator.ValidateEmail(email);

                Console.Write("Password: ");
                string password = ConsoleHelper.ReadPassword();
                FieldValidator.ValidatePassword(password);

                User? user = AuthService.Login(email, password);

                if (user == null)
                {
                    return;
                }

                SessionService.CreateSession(user);
                NotificationService.SendLoginNotification(user);

                AuditLogService.Log(
                    action: "Login",
                    performedBy: user.Id,
                    entityType: "User",
                    entityId: user.Id,
                    details: $"User logged in as {user.Role}"
                );

                JsonStorageService.SaveAllData();

                if (user.Role == Roles.Admin)
                {
                    AdminMenu.Show(user);
                }
                else if (user.Role == Roles.Staff)
                {
                    StaffMenu.Show(user);
                }
                else
                {
                    CustomerMenu.Show(user);
                }
            }
            catch (ValidationException ex)
            {
                NotificationService.SendErrorNotification(ex.Message);
            }
            catch (Exception ex)
            {
                NotificationService.SendErrorNotification($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void DeveloperBootstrapFlow()
        {
            ConsoleHelper.PrintHeader(
                "Developer Bootstrap"
            );

            if (DeveloperService.AdminExists())
            {
                Console.WriteLine(
                    "Admin already exists."
                );

                return;
            }

            Console.Write("Developer Token: ");

            string token =
                Console.ReadLine()!;

            Console.Write("Admin Full Name: ");

            string fullName =
                Console.ReadLine()!;

            Console.Write("Admin Email: ");

            string email =
                Console.ReadLine()!;

            Console.Write("Admin Phone: ");

            string phone =
                Console.ReadLine()!;

            Console.Write("Admin Password: ");

            string password =
                ConsoleHelper.ReadPassword();

            User admin =
                DeveloperService
                .CreateFirstAdmin(
                    token,
                    fullName,
                    email,
                    password,
                    phone
                );

            NotificationService
                .SendSuccessNotification(
                    "Admin created successfully."
                );

            AuditLogService.Log(
                action: "Bootstrap Admin",
                performedBy: admin.Id,
                entityType: "User",
                entityId: admin.Id,
                details:
                    "Initial admin account created"
            );

            JsonStorageService.SaveAllData();
        }

        private static void RecoveryFlow()
        {
            ConsoleHelper.PrintHeader(
                "Password Recovery"
            );

            Console.Write("Enter Email: ");

            string email =
                Console.ReadLine()!;

            string code =
                RecoveryService
                .GenerateRecoveryCode(email);

            Console.WriteLine();

            Console.WriteLine(
                $"Recovery Code: {code}"
            );

            Console.WriteLine();

            Console.Write(
                "Enter Recovery Code: "
            );

            string enteredCode =
                Console.ReadLine()!;

            Console.Write(
                "Enter New Password: "
            );

            string newPassword =
                ConsoleHelper.ReadPassword();

            RecoveryService.ResetPassword(
                email,
                enteredCode,
                newPassword
            );

            NotificationService
                .SendSuccessNotification(
                    "Password reset successful."
                );

            JsonStorageService.SaveAllData();
        }
    }
}