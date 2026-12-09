using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Controllers.Helpers;

// Konsol ilə bağlı bütün işlər (rəng, oxuma) burada toplanıb
public static class ConsoleHelper
{
    public static void Print(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Success(string message) => Print("[+] " + message, ConsoleColor.Green);
    public static void Error(string message) => Print("[x] " + message, ConsoleColor.Red);
    public static void Warning(string message) => Print("[!] " + message, ConsoleColor.Yellow);
    public static void Info(string message) => Print("[i] " + message, ConsoleColor.Cyan);

    public static string ReadString(string prompt)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(prompt + ": ");
        Console.ResetColor();
        return Console.ReadLine() ?? string.Empty;
    }

    // Düzgün tam ədəd daxil olunana qədər təkrar soruşur
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt).Trim();
            if (int.TryParse(input, out int result))
                return result;
            Error(Messages.InvalidNumberFormat);
        }
    }

    // 12.5 və 12,5 hər ikisi qəbul olunur
    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt).Trim().Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal result))
                return result;
            Error(Messages.InvalidNumberFormat);
        }
    }
    public static T ReadUntilValid<T>(Func<T> read, Func<T, T> validate)
    {
        while (true)
        {
            T value = read();
            try
            {
                return validate(value);
            }
            catch (AppException ex)
            {
                Error(ex.Message);
            }
        }
    }
}
