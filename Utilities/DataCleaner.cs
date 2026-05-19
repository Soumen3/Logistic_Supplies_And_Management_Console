using System;
using System.IO;
using SwiftShip.Data;

namespace SwiftShip.Utilities
{
    public static class DataCleaner
    {
        public static void DeleteAllData()
        {
            // Clear in-memory data to release file locks
            InMemoryDatabase.ClearAll();

            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Storage");
            if (Directory.Exists(dataFolder))
            {
                try
                {
                    Directory.Delete(dataFolder, true);
                    Console.WriteLine("All data deleted. Storage folder removed.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("No Storage folder found to delete.");
            }
        }
    }
}
