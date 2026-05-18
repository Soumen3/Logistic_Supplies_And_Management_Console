using System;
using System.Linq;
using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.Models;
using SwiftShip.Utilities;

namespace SwiftShip.Services
{
    public static class AuthService
    {
        // ── Registration ──────────────────────────────────────────────────────

        public static User? RegisterCustomer(string fullName, string email, string password, string phone)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required.");
            
            if (InMemoryDatabase.Users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("A user with this email already exists.");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                throw new Exception("Password must be at least 6 characters.");

            User user = new User
            {
                Id = Guid.NewGuid().ToString(),
                FullName = fullName,
                Email = email.ToLower(),
                Phone = phone,
                PasswordHash = HashHelper.ComputeSha256Hash(password),
                Role = Roles.Customer,
                CreatedAt = DateTime.Now
            };

            InMemoryDatabase.Users.Add(user);
            return user;
        }

        // ── Login ─────────────────────────────────────────────────────────────

        public static User? Login(string email, string password)
        {
            var user = InMemoryDatabase.Users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (user == null)
            {
                NotificationService.SendErrorNotification("No account found with this email.");
                return null;
            }

            string inputHash = HashHelper.ComputeSha256Hash(password);
            if (user.PasswordHash != inputHash)
            {
                NotificationService.SendErrorNotification("Incorrect password.");
                return null;
            }

            return user;
        }
    }
}