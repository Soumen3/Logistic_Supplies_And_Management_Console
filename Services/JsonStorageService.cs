using System.Text.Json;
using SwiftShip.Data;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    public static class JsonStorageService
    {
        private static readonly string DataFolder =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Storage"
            );

        private static readonly string UsersFile =
            Path.Combine(DataFolder, "users.json");

        private static readonly string ShipmentsFile =
            Path.Combine(DataFolder, "shipments.json");

        private static readonly string SessionsFile =
            Path.Combine(DataFolder, "sessions.json");

        private static readonly string StatusHistoryFile =
            Path.Combine(DataFolder, "statusHistory.json");

        public static void InitializeStorage()
        {
            if (!Directory.Exists(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
            }

            CreateFileIfNotExists(UsersFile);

            CreateFileIfNotExists(ShipmentsFile);

            CreateFileIfNotExists(SessionsFile);

            CreateFileIfNotExists(StatusHistoryFile);
        }

        private static void CreateFileIfNotExists(
            string filePath
        )
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
        }

        public static void SaveAllData()
        {
            SaveUsers();

            SaveShipments();

            SaveSessions();

            SaveStatusHistories();
        }

        public static void LoadAllData()
        {
            LoadUsers();

            LoadShipments();

            LoadSessions();

            LoadStatusHistories();
        }

        public static void SaveUsers()
        {
            string json =
                JsonSerializer.Serialize(
                    InMemoryDatabase.Users,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

            File.WriteAllText(UsersFile, json);
        }

        public static void LoadUsers()
        {
            string json =
                File.ReadAllText(UsersFile);

            List<User>? users =
                JsonSerializer.Deserialize<
                    List<User>
                >(json);

            if (users != null)
            {
                InMemoryDatabase.Users = users;
            }
        }

        public static void SaveShipments()
        {
            string json =
                JsonSerializer.Serialize(
                    InMemoryDatabase.Shipments,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

            File.WriteAllText(
                ShipmentsFile,
                json
            );
        }

        public static void LoadShipments()
        {
            string json =
                File.ReadAllText(
                    ShipmentsFile
                );

            List<Shipment>? shipments =
                JsonSerializer.Deserialize<
                    List<Shipment>
                >(json);

            if (shipments != null)
            {
                InMemoryDatabase.Shipments =
                    shipments;
            }
        }

        public static void SaveSessions()
        {
            string json =
                JsonSerializer.Serialize(
                    InMemoryDatabase.Sessions,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

            File.WriteAllText(
                SessionsFile,
                json
            );
        }

        public static void LoadSessions()
        {
            string json =
                File.ReadAllText(
                    SessionsFile
                );

            List<Session>? sessions =
                JsonSerializer.Deserialize<
                    List<Session>
                >(json);

            if (sessions != null)
            {
                InMemoryDatabase.Sessions =
                    sessions;
            }
        }

        public static void SaveStatusHistories()
        {
            string json =
                JsonSerializer.Serialize(
                    InMemoryDatabase.StatusHistories,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

            File.WriteAllText(
                StatusHistoryFile,
                json
            );
        }

        public static void LoadStatusHistories()
        {
            string json =
                File.ReadAllText(
                    StatusHistoryFile
                );

            List<StatusHistory>? histories =
                JsonSerializer.Deserialize<
                    List<StatusHistory>
                >(json);

            if (histories != null)
            {
                InMemoryDatabase.StatusHistories =
                    histories;
            }
        }
    }
}