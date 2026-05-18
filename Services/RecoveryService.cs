using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class RecoveryService
    {
        private static Dictionary<string, string>
            RecoveryCodes = new();

        public static string GenerateRecoveryCode(
            string email
        )
        {
            User? user =
                InMemoryDatabase.Users
                .FirstOrDefault(u =>
                    u.Email.ToLower() ==
                    email.ToLower()
                );

            if (user == null)
            {
                throw new Exception(
                    "User not found."
                );
            }

            string code =
                Guid.NewGuid()
                .ToString()
                .Substring(0, 8)
                .ToUpper();

            RecoveryCodes[email] = code;

            return code;
        }

        public static bool VerifyRecoveryCode(
            string email,
            string code
        )
        {
            if (!RecoveryCodes.ContainsKey(email))
            {
                return false;
            }

            return RecoveryCodes[email] == code;
        }

        public static void ResetPassword(
            string email,
            string code,
            string newPassword
        )
        {
            bool valid =
                VerifyRecoveryCode(email, code);

            if (!valid)
            {
                throw new Exception(
                    "Invalid recovery code."
                );
            }

            User? user =
                InMemoryDatabase.Users
                .FirstOrDefault(u =>
                    u.Email.ToLower() ==
                    email.ToLower()
                );

            if (user == null)
            {
                throw new Exception(
                    "User not found."
                );
            }

            user.PasswordHash =
                Utilities.HashHelper
                .ComputeSha256Hash(newPassword);

            RecoveryCodes.Remove(email);
        }
    }
}