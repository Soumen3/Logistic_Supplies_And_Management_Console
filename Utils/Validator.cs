using System;
using System.Text.RegularExpressions;

namespace SwiftShip.Utils
{
    public static class Validator
    {
        public static bool IsValidPhone(string phone) =>
            Regex.IsMatch(phone, @"^[6-9]\d{9}$");

        public static bool IsValidPincode(string pin) =>
            Regex.IsMatch(pin, @"^[1-9][0-9]{5}$");

        public static bool IsValidEmail(string email) =>
            Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static bool IsValidName(string name) =>
            Regex.IsMatch(name, @"^[A-Za-z\s]{2,50}$");

        public static bool IsValidPassword(string password)
        {
            if (password.Length < 6) return false;
            bool hasLetter = Regex.IsMatch(password, @"[A-Za-z]");
            bool hasDigit  = Regex.IsMatch(password, @"\d");
            return hasLetter && hasDigit;
        }

        public static bool IsValidWeight(float weight) =>
            weight > 0 && weight <= 2000;

        public static string? ValidatePhone(string phone) =>
            IsValidPhone(phone) ? null : "Phone must be a 10-digit Indian number starting with 6-9.";

        public static string? ValidateEmail(string email) =>
            IsValidEmail(email) ? null : "Invalid email format.";

        public static string? ValidateName(string name) =>
            IsValidName(name) ? null : "Name must be 2-50 alphabetic characters (spaces allowed).";

        public static string? ValidatePassword(string password)
        {
            if (password.Length < 6) return "Password must be at least 6 characters.";
            if (!Regex.IsMatch(password, @"[A-Za-z]")) return "Password must contain letters.";
            if (!Regex.IsMatch(password, @"\d")) return "Password must contain numbers.";
            return null;
        }

        public static string? ValidateWeight(float weight)
        {
            if (weight <= 0) return "Weight must be greater than 0.";
            if (weight > 2000) return "Weight cannot exceed 2000 kg.";
            return null;
        }
    }
}