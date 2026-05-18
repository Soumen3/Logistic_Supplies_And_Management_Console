using System;

namespace SwiftShip.Models
{
    public class Session
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(7);
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsValid() => IsActive && DateTime.UtcNow < ExpiresAt;
    }
}