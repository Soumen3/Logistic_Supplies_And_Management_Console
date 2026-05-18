namespace SwiftShip.Utilities
{
    public static class TablePrinter
    {
        public static void PrintLine(
            int width = 100
        )
        {
            Console.WriteLine(
                new string('-', width)
            );
        }

        public static void PrintRow(
            params string[] columns
        )
        {
            int width = 20;

            string row = "";

            foreach (string column in columns)
            {
                row += column.PadRight(width);
            }

            Console.WriteLine(row);
        }

        public static void PrintShipmentHeader()
        {
            PrintLine();

            PrintRow(
                "Code",
                "Status",
                "From",
                "To",
                "Cost"
            );

            PrintLine();
        }

        public static void PrintShipmentRow(
            string code,
            string status,
            string from,
            string to,
            string cost
        )
        {
            PrintRow(
                code,
                status,
                from,
                to,
                cost
            );
        }
    }
}