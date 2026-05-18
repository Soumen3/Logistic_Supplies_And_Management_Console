using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Repositories
{
    public static class UserRepository
    {
        public static void Add(User user)
        {
            InMemoryDatabase.Users.Add(user);
        }

        public static List<User> GetAll()
        {
            return InMemoryDatabase.Users;
        }

        public static User? GetById(string id)
        {
            return InMemoryDatabase.Users
                .FirstOrDefault(u => u.Id == id);
        }

        public static User? GetByEmail(string email)
        {
            return InMemoryDatabase.Users
                .FirstOrDefault(u =>
                    u.Email.ToLower() ==
                    email.ToLower()
                );
        }

        public static List<User> GetByRole(string role)
        {
            return InMemoryDatabase.Users
                .Where(u => u.Role == role)
                .ToList();
        }

        public static bool EmailExists(string email)
        {
            return InMemoryDatabase.Users
                .Any(u =>
                    u.Email.ToLower() ==
                    email.ToLower()
                );
        }

        public static void Remove(string id)
        {
            User? user = GetById(id);

            if (user != null)
            {
                InMemoryDatabase.Users.Remove(user);
            }
        }
    }
}