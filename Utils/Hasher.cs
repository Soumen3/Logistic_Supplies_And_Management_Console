using System;
using System.Security.Cryptography;
using System.Text;

namespace SwiftShip.Utils
{
    public static class Hasher
    {
        public static string Sha256(string input)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLower();
        }

        public static bool Verify(string input, string hash) =>
            Sha256(input) == hash;

        /// <summary>Generates an 8-character uppercase alphanumeric recovery code.</summary>
        public static string GenerateRecoveryCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char[] result = new char[8];
            using var rng = RandomNumberGenerator.Create();
            byte[] buf = new byte[8];
            rng.GetBytes(buf);
            for (int i = 0; i < 8; i++)
                result[i] = chars[buf[i] % chars.Length];
            return new string(result);
        }
    }
}