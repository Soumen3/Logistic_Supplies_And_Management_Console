namespace SwiftShip.Utilities
{
    public static class TablePrinter
    {
        private static int[] _columnWidths = new int[0];

        public static void PrintHeader(params string[] headers)
        {
            _columnWidths = new int[headers.Length];
            for (int i = 0; i < headers.Length; i++)
            {
                _columnWidths[i] = headers[i].Length + 4; // Add padding
            }

            PrintLine();
            PrintRow(headers);
            PrintLine();
        }

        public static void PrintFooter()
        {
            PrintLine();
        }

        public static void PrintLine()
        {
            int totalWidth = _columnWidths.Sum();
            Console.WriteLine(new string('-', totalWidth > 0 ? totalWidth + _columnWidths.Length - 1 : 100));
        }

        public static void PrintRow(params string[] columns)
        {
            if (columns.Length != _columnWidths.Length)
            {
                // Fallback for simple rows if widths aren't set
                int width = 20;
                string simpleRow = "";
                foreach (string column in columns)
                {
                    simpleRow += column.PadRight(width);
                }
                Console.WriteLine(simpleRow);
                return;
            }

            string row = "";
            for (int i = 0; i < columns.Length; i++)
            {
                row += columns[i].PadRight(_columnWidths[i]);
            }
            Console.WriteLine(row);
        }

        public static void PrintShipmentHeader()
        {
            PrintHeader(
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