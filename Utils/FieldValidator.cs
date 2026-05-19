using System.Text.RegularExpressions;
using SwiftShip.Exceptions;

namespace SwiftShip.Utils
{
    public static class FieldValidator
    {
        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[A-Za-z\s]{2,50}$"))
            {
                throw new ValidationException("Invalid name. Must be 2-50 alphabetic characters (spaces allowed).");
            }
        }

        public static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ValidationException("Invalid email format.");
            }
        }

        public static void ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
            {
                throw new ValidationException("Invalid phone number. Must be a 10-digit Indian number starting with 6-9.");
            }
        }

        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ValidationException("Password must be at least 6 characters long.");
            }
            if (!Regex.IsMatch(password, @"[A-Za-z]"))
            {
                throw new ValidationException("Password must contain at least one letter.");
            }
            if (!Regex.IsMatch(password, @"\d"))
            {
                throw new ValidationException("Password must contain at least one number.");
            }
        }

        public static void ValidateWeight(double weight)
        {
            if (weight <= 0)
            {
                throw new ValidationException("Weight must be greater than 0.");
            }
            if (weight > 2000)
            {
                throw new ValidationException("Weight cannot exceed 2000 kg.");
            }
        }

        public static void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address) || address.Length < 4)
            {
                throw new ValidationException("Address must be at least 4 characters long.");
            }
        }

        public static void ValidateCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ValidationException("City name cannot be empty.");
            }
        }
         public static void ValidateDeliveryType(string deliveryType)
        {
            if (string.IsNullOrWhiteSpace(deliveryType) || (deliveryType.ToLower() != "standard" && deliveryType.ToLower() != "express"))
            {
                throw new ValidationException("Invalid delivery type. Choose 'standard' or 'express'.");
            }
        }
    }
}
