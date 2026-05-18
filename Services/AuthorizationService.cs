using SwiftShip.Constants;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class AuthorizationService
    {
        public static bool IsAdmin(User user)
        {
            return user.Role == Roles.Admin;
        }

        public static bool IsStaff(User user)
        {
            return user.Role == Roles.Staff;
        }

        public static bool IsCustomer(User user)
        {
            return user.Role == Roles.Customer;
        }

        public static void RequireAdmin(User user)
        {
            if (!IsAdmin(user))
            {
                throw new UnauthorizedAccessException(
                    "Admin access required."
                );
            }
        }

        public static void RequireStaffOrAdmin(
            User user
        )
        {
            bool allowed =
                IsAdmin(user) || IsStaff(user);

            if (!allowed)
            {
                throw new UnauthorizedAccessException(
                    "Staff or Admin access required."
                );
            }
        }

        public static void RequireOwnership(
            User user,
            string shipmentCreatedBy
        )
        {
            bool isOwner =
                shipmentCreatedBy == user.Id;

            bool isAdmin =
                IsAdmin(user);

            bool isStaff =
                IsStaff(user);

            if (
                !isOwner &&
                !isAdmin &&
                !isStaff
            )
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized " +
                    "to access this shipment."
                );
            }
        }
    }
}