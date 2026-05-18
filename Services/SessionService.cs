using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class SessionService
    {
        public static Session CreateSession(User user)
        {
            Session session = new Session
            {
                Id = InMemoryDatabase.Sessions.Count + 1,

                UserId = user.Id,

                IsActive = true,

                Role = user.Role,

                CreatedAt = DateTime.Now,

                ExpiresAt = DateTime.Now.AddDays(7)
            };

            InMemoryDatabase.Sessions.Add(session);

            return session;
        }

        public static void Logout(string userId)
        {
            var sessions =
                InMemoryDatabase.Sessions
                .Where(s =>
                    s.UserId == userId &&
                    s.IsActive
                );

            foreach (var session in sessions)
            {
                session.IsActive = false;
            }
        }

        public static bool HasActiveSession(
            string userId
        )
        {
            return InMemoryDatabase.Sessions
                .Any(s =>
                    s.UserId == userId
                    &&
                    s.IsActive
                    &&
                    s.ExpiresAt > DateTime.Now
                );
        }
    }
}