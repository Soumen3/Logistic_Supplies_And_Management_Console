namespace SwiftShip.Utilities
{
    public static class MenuRenderer
    {
        public static void RenderMenu(
            string title,
            List<string> options
        )
        {
            try { Console.Clear(); } catch (System.IO.IOException) {}

            Console.ForegroundColor =
                ConsoleColor.Cyan;

            Console.WriteLine(
                "=================================="
            );

            Console.WriteLine(
                $" {title}"
            );

            Console.WriteLine(
                "=================================="
            );

            Console.ResetColor();

            Console.WriteLine();

            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {options[i]}"
                );
            }

            Console.WriteLine();
        }

        public static int GetChoice()
        {
            Console.Write("Choose Option: ");

            string? input =
                Console.ReadLine();

            if (int.TryParse(input, out int choice))
            {
                return choice;
            }

            return -1;
        }
    }
}