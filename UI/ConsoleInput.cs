namespace FoodDeliveryPlatform.UI;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;
            Console.WriteLine("Please enter a whole number.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value))
                return value;
            Console.WriteLine("Please enter a number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value))
                return value;
            Console.WriteLine("Please enter a number.");
        }
    }

    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text))
                return text.Trim();
            Console.WriteLine("This cannot be empty.");
        }
    }

    public static string ReadOptionalText(string prompt)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();
        return text == null ? "" : text.Trim();
    }

    public static List<int> ReadIdList(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            List<int> ids = new List<int>();

            if (string.IsNullOrWhiteSpace(text))
                return ids;

            bool valid = true;

            foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(part, out int id))
                {
                    ids.Add(id);
                }
                else
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return ids;

            Console.WriteLine("Please enter ids separated by commas, or leave it empty.");
        }
    }
}