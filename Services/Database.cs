using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SwiftShip.Models;

namespace SwiftShip.Services
{
    /// <summary>
    /// Central in-memory store simulating a relational database.
    /// Optionally persists data to/from a local JSON file.
    /// </summary>
    public class Database
    {
        private static readonly string DataFile = "swiftship_data.json";

        public List<User>          Users         { get; set; } = new();
        public List<Session>       Sessions      { get; set; } = new();
        public List<Shipment>      Shipments     { get; set; } = new();
        public List<StatusHistory> StatusHistory { get; set; } = new();

        private int _sessionIdCounter   = 1;
        private int _historyIdCounter   = 1;

        // ── Auto-increment helpers ────────────────────────────────────────────
        public int NextSessionId()  => _sessionIdCounter++;
        public int NextHistoryId()  => _historyIdCounter++;

        // ── Persistence ───────────────────────────────────────────────────────
        private class DataSnapshot
        {
            public List<User>          Users         { get; set; } = new();
            public List<Session>       Sessions      { get; set; } = new();
            public List<Shipment>      Shipments     { get; set; } = new();
            public List<StatusHistory> StatusHistory { get; set; } = new();
            public int SessionIdCounter  { get; set; } = 1;
            public int HistoryIdCounter  { get; set; } = 1;
        }

        public void Save()
        {
            try
            {
                var snapshot = new DataSnapshot
                {
                    Users         = Users,
                    Sessions      = Sessions,
                    Shipments     = Shipments,
                    StatusHistory = StatusHistory,
                    SessionIdCounter = _sessionIdCounter,
                    HistoryIdCounter = _historyIdCounter,
                };
                string json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DataFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] Could not save data: {ex.Message}");
            }
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(DataFile)) return;
                string json = File.ReadAllText(DataFile);
                var snapshot = JsonSerializer.Deserialize<DataSnapshot>(json);
                if (snapshot == null) return;

                Users            = snapshot.Users;
                Sessions         = snapshot.Sessions;
                Shipments        = snapshot.Shipments;
                StatusHistory    = snapshot.StatusHistory;
                _sessionIdCounter = snapshot.SessionIdCounter;
                _historyIdCounter = snapshot.HistoryIdCounter;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] Could not load data file: {ex.Message}");
            }
        }
    }
}