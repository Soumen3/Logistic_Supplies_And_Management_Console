using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Repositories
{
    public static class SessionRepository
    {
        public static void Add(Session session)
        {
            InMemoryDatabase.Sessions.Add(session);
        }

        public static List<Session> GetAll()
        {
            return InMemoryDatabase.Sessions;
        }

        public static Session? GetById(int id)
        {
            return InMemoryDatabase.Sessions
                .FirstOrDefault(s => s.Id == id);
        }

        public static List<Session> GetByUserId(
            string userId
        )
        {
            return InMemoryDatabase.Sessions
                .Where(s => s.UserId == userId)
                .ToList();
        }

        public static List<Session> GetActiveSessions()
        {
            return InMemoryDatabase.Sessions
                .Where(s =>
                    s.IsActive &&
                    s.ExpiresAt > DateTime.Now
                )
                .ToList();
        }

        public static void DeactivateSession(
            int sessionId
        )
        {
            Session? session = GetById(sessionId);

            if (session != null)
            {
                session.IsActive = false;
            }
        }

        public static void DeactivateUserSessions(
            string userId
        )
        {
            var sessions =
                GetByUserId(userId);

            foreach (var session in sessions)
            {
                session.IsActive = false;
            }
        }
    }
}