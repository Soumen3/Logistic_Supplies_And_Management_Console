using System;

namespace SwiftShip.Utils
{
    public static class ConsoleHelper
    {
        // ANSI color codes
        private const string Reset   = "\x1b[0m";
        private const string Red     = "\x1b[31m";
        private const string Green   = "\x1b[32m";
        private const string Yellow  = "\x1b[33m";
        private const string Blue    = "\x1b[34m";
        private const string Magenta = "\x1b[35m";
        private const string Cyan    = "\x1b[36m";
        private const string White   = "\x1b[37m";
        private const string Bold    = "\x1b[1m";

        public static void PrintSuccess(string msg) => Console.WriteLine($"{Green}✔ {msg}{Reset}");
        public static void PrintError(string msg)   => Console.WriteLine($"{Red}✘ {msg}{Reset}");
        public static void PrintWarning(string msg) => Console.WriteLine($"{Yellow}⚠ {msg}{Reset}");
        public static void PrintInfo(string msg)    => Console.WriteLine($"{Cyan}ℹ {msg}{Reset}");
        public static void PrintHighlight(string msg) => Console.WriteLine($"{Bold}{Yellow}{msg}{Reset}");

        public static void PrintDivider(char c = '═', int width = 60)
        {
            Console.WriteLine($"{Cyan}{new string(c, width)}{Reset}");
        }

        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            PrintDivider();
            string padding = new string(' ', Math.Max(0, (60 - title.Length) / 2));
            Console.WriteLine($"{Bold}{Cyan}{padding}{title}{Reset}");
            PrintDivider();
        }

        public static void PrintSubHeader(string title)
        {
            Console.WriteLine($"\n{Bold}{Blue}── {title} ──{Reset}");
        }

        public static void PrintLogo()
        {
            try { Console.Clear(); } catch (System.IO.IOException) {}
            Console.WriteLine($"{Bold}{Cyan}");
            Console.WriteLine("  ╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║   ____          _  __ _   ____  _     _               ║");
            Console.WriteLine("  ║  / ___|_      _(_)/ _| |_/ ___|| |__ (_)_ __          ║");
            Console.WriteLine("  ║  \\___ \\ \\ /\\ / / | |_| __\\___ \\| '_ \\| | '_ \\        ║");
            Console.WriteLine("  ║   ___) \\ V  V /| |  _| |_ ___) | | | | | |_) |       ║");
            Console.WriteLine("  ║  |____/ \\_/\\_/ |_|_|  \\__|____/|_| |_|_| .__/        ║");
            Console.WriteLine("  ║                                          |_|           ║");
            Console.WriteLine("  ║          🚚  Logistics & Shipment Console  🚚          ║");
            Console.WriteLine("  ╚═══════════════════════════════════════════════════════╝");
            Console.WriteLine($"{Reset}");
        }

        public static void PrintMetricCard(string label, int value, string color = "cyan")
        {
            string c = color switch { "green" => Green, "yellow" => Yellow, "red" => Red, _ => Cyan };
            Console.WriteLine($"  {c}┌─────────────────────────────┐{Reset}");
            Console.WriteLine($"  {c}│  {Bold}{value,-6}{Reset}{c}  {label,-21}│{Reset}");
            Console.WriteLine($"  {c}└─────────────────────────────┘{Reset}");
        }

        public static string ReadPassword()
        {
            string pass = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    pass += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass[..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return pass;
        }

        public static string Prompt(string label, bool mask = false)
        {
            Console.Write($"{Yellow}  {label}: {Reset}");
            return mask ? ReadPassword() : Console.ReadLine()?.Trim() ?? "";
        }

        public static int PromptMenu(string[] options, string header = "Select an option")
        {
            Console.WriteLine();
            PrintSubHeader(header);
            for (int i = 0; i < options.Length; i++)
                Console.WriteLine($"  {Cyan}[{i + 1}]{Reset} {options[i]}");
            Console.WriteLine($"  {Cyan}[0]{Reset} Back / Logout");
            Console.WriteLine();
            Console.Write($"{Yellow}  → {Reset}");
            if (int.TryParse(Console.ReadLine()?.Trim(), out int choice))
                return choice;
            return -1;
        }

        public static void PressAnyKey()
        {
            Console.WriteLine($"\n{Cyan}  Press any key to continue...{Reset}");
            Console.ReadKey(true);
        }

        public static void Pause() => PressAnyKey();

        public static bool Confirm(string question)
        {
            Console.Write($"{Yellow}  {question} (y/n): {Reset}");
            return (Console.ReadLine()?.Trim().ToLower() == "y");
        }

        public static void PrintStatusTimeline(System.Collections.Generic.List<Models.StatusHistory> history)
        {
            string[] allStatuses = { "pending", "processing", "in_transit", "delivered" };
            Console.WriteLine();
            foreach (var status in allStatuses)
            {
                bool reached = history.Exists(h => h.Status == status);
                bool isCancelled = history.Exists(h => h.Status == "cancelled");

                if (isCancelled && status == "delivered")
                {
                    var cancelled = history.Find(h => h.Status == "cancelled")!;
                    Console.WriteLine($"  {Red}✘  [CANCELLED]{Reset}  {cancelled.Timestamp:dd MMM yyyy HH:mm}");
                    if (!string.IsNullOrWhiteSpace(cancelled.Notes))
                        Console.WriteLine($"     {Yellow}↳ {cancelled.Notes}{Reset}");
                    break;
                }

                if (reached)
                {
                    var entry = history.Find(h => h.Status == status)!;
                    string label = status.Replace("_", " ").ToUpper();
                    Console.WriteLine($"  {Green}●──[ {label} ]{Reset}  {entry.Timestamp:dd MMM yyyy HH:mm}");
                    if (!string.IsNullOrWhiteSpace(entry.Notes))
                        Console.WriteLine($"     {Yellow}↳ {entry.Notes}{Reset}");
                }
                else
                {
                    string label = status.Replace("_", " ").ToUpper();
                    Console.WriteLine($"  {Cyan}○──[ {label} ]{Reset}  (pending)");
                }

                if (status != "delivered") Console.WriteLine($"  {Cyan}│{Reset}");
            }
            Console.WriteLine();
        }
    }
}