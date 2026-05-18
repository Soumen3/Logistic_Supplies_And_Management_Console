using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class AuditLogService
    {
        private static readonly List<AuditLog>
            AuditLogs = new();

        public static void Log(
            string action,
            string performedBy,
            string entityType,
            string entityId,
            string details,
            string status = "Success"
        )
        {
            AuditLog log = new AuditLog
            {
                Id = AuditLogs.Count + 1,

                Action = action,

                PerformedBy = performedBy,

                EntityType = entityType,

                EntityId = entityId,

                Details = details,

                Timestamp = DateTime.Now,

                Status = status
            };

            AuditLogs.Add(log);
        }

        public static List<AuditLog> GetAllLogs()
        {
            return AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }

        public static List<AuditLog>
            GetLogsByUser(string userId)
        {
            return AuditLogs
                .Where(l =>
                    l.PerformedBy == userId
                )
                .OrderByDescending(l =>
                    l.Timestamp
                )
                .ToList();
        }

        public static List<AuditLog>
            GetLogsByEntity(
                string entityType,
                string entityId
            )
        {
            return AuditLogs
                .Where(l =>
                    l.EntityType == entityType
                    &&
                    l.EntityId == entityId
                )
                .OrderByDescending(l =>
                    l.Timestamp
                )
                .ToList();
        }

        public static List<AuditLog>
            GetLogsByAction(string action)
        {
            return AuditLogs
                .Where(l =>
                    l.Action.Equals(
                        action,
                        StringComparison
                            .OrdinalIgnoreCase
                    )
                )
                .OrderByDescending(l =>
                    l.Timestamp
                )
                .ToList();
        }

        public static void PrintLogs(
            List<AuditLog> logs
        )
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== Audit Logs ====="
            );

            Console.WriteLine();

            if (!logs.Any())
            {
                Console.WriteLine(
                    "No audit logs found."
                );

                return;
            }

            foreach (var log in logs)
            {
                Console.WriteLine(
                    $"[{log.Timestamp:dd-MM-yyyy HH:mm:ss}]"
                );

                Console.WriteLine(
                    $"Action : {log.Action}"
                );

                Console.WriteLine(
                    $"Performed By : " +
                    $"{log.PerformedBy}"
                );

                Console.WriteLine(
                    $"Entity : " +
                    $"{log.EntityType}"
                );

                Console.WriteLine(
                    $"Entity Id : " +
                    $"{log.EntityId}"
                );

                Console.WriteLine(
                    $"Status : {log.Status}"
                );

                Console.WriteLine(
                    $"Details : {log.Details}"
                );

                Console.WriteLine(
                    "--------------------------------------"
                );
            }
        }

        public static void ClearLogs()
        {
            AuditLogs.Clear();
        }
    }
}