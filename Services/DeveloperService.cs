using SwiftShip.Constants;
using SwiftShip.Data;
using SwiftShip.Models;
using SwiftShip.Utilities;

namespace SwiftShip.Services
{
    public static class DeveloperService
    {
        private const string DeveloperToken =
            "SwiftShipDevSecret2026";

        public static bool ValidateDeveloperToken(
            string token
        )
        {
            return token == DeveloperToken;
        }

        public static bool AdminExists()
        {
            return InMemoryDatabase.Users
                .Any(u => u.Role == Roles.Admin);
        }

        public static User CreateFirstAdmin(
            string token,
            string fullName,
            string email,
            string password,
            string phone
        )
        {
            if (!ValidateDeveloperToken(token))
            {
                throw new Exception(
                    "Invalid developer token."
                );
            }

            if (AdminExists())
            {
                throw new Exception(
                    "Admin already exists."
                );
            }

            User admin = new User
            {
                Id = Guid.NewGuid().ToString(),

                FullName = fullName,

                Email = email,

                Phone = phone,

                PasswordHash =
                    HashHelper.ComputeSha256Hash(
                        password
                    ),

                Role = Roles.Admin,

                CreatedAt = DateTime.Now
            };

            InMemoryDatabase.Users.Add(admin);

            return admin;
        }
    }
}