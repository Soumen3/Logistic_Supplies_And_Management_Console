using SwiftShip.Constants;
using SwiftShip.DTOs;
using SwiftShip.Menus;
using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utilities;
using SwiftShip.Utils;

namespace SwiftShip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonStorageService.InitializeStorage();

            JsonStorageService.LoadAllData();

            bool running = true;

            while (running)
            {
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

                            JsonStorageService
                                .SaveAllData();

                            running = false;

                            Console.WriteLine(
                                "Exiting application..."
                            );

                            break;

                        default:

                            NotificationService
                                .SendErrorNotification(
                                    "Invalid option selected."
                                );

                            break;
                    }
                }
                catch (Exception ex)
                {
                    NotificationService
                        .SendErrorNotification(
                            ex.Message
                        );
                }

                ConsoleHelper.Pause();
            }
        }

        private static void RegisterFlow()
        {
            ConsoleHelper.PrintHeader(
                "Customer Registration"
            );

            RegisterRequest request =
                new RegisterRequest();

            Console.Write("Full Name: ");
            request.FullName =
                Console.ReadLine()!;

            Console.Write("Email: ");
            request.Email =
                Console.ReadLine()!;

            Console.Write("Phone: ");
            request.Phone =
                Console.ReadLine()!;

            Console.Write("Password: ");
            request.Password =
                ConsoleHelper.ReadPassword();

            User? user =
                AuthService.RegisterCustomer(
                    request.FullName,
                    request.Email,
                    request.Password,
                    request.Phone
                );

            if (user != null)
            {
                NotificationService
                    .SendSuccessNotification(
                        "Registration successful."
                    );

                AuditLogService.Log(
                    action: "Register",
                    performedBy: user.Id,
                    entityType: "User",
                    entityId: user.Id,
                    details:
                        "Customer registered"
                );

                JsonStorageService.SaveAllData();
            }
        }

        private static void LoginFlow()
        {
            ConsoleHelper.PrintHeader(
                "User Login"
            );

            LoginRequest request =
                new LoginRequest();

            Console.Write("Email: ");
            request.Email =
                Console.ReadLine()!;

            Console.Write("Password: ");
            request.Password =
                ConsoleHelper.ReadPassword();

            User? user =
                AuthService.Login(
                    request.Email,
                    request.Password
                );

            if (user == null)
            {
                return;
            }

            SessionService.CreateSession(user);

            NotificationService
                .SendLoginNotification(user);

            AuditLogService.Log(
                action: "Login",
                performedBy: user.Id,
                entityType: "User",
                entityId: user.Id,
                details:
                    $"User logged in as {user.Role}"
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

            SessionService.Logout(user.Id);

            JsonStorageService.SaveAllData();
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