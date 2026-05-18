using System;
using System.Collections.Generic;

namespace SwiftShip.Models
{
    public class RecoveryCode
    {
        public string Code { get; set; } = string.Empty;
        public int Used { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // admin, staff, customer
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; } = null;
        public List<RecoveryCode> RecoveryCodes { get; set; } = new();
    }
}