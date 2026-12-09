using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;

namespace Controllers.Helpers;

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
            if (!string.IsNullOrEmpty(input) && int.TryParse(input, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int result))
                return result;

            Error(Messages.InvalidNumberFormat);
        }
    }

    // Yalnız müsbət (0 və ya mənfi olmayan) tam ədəd oxuyur (Say və ID üçün)
    public static int ReadPositiveInt(string prompt, bool allowZero = false)
    {
        while (true)
        {
            int result = ReadInt(prompt);
            if (allowZero ? result >= 0 : result > 0)
                return result;

            Error(Messages.CountNegative);
        }
    }

    // 12.5 və 12,5 hər ikisi qəbul olunur
    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt).Trim().Replace(',', '.');
            if (!string.IsNullOrEmpty(input) &&
                decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal result))
                return result;

            Error(Messages.InvalidNumberFormat);
        }
    }

    // Yalnız müsbət onluq ədəd oxuyur (Qiymət üçün)
    public static decimal ReadPositiveDecimal(string prompt, bool allowZero = false)
    {
        while (true)
        {
            decimal result = ReadDecimal(prompt);
            if (allowZero ? result >= 0 : result > 0)
                return result;

            Error(Messages.PriceNegative);
        }
    }

    // Ad oxuyarkən dərhal boşluqları təmizləyir və validasiya edir
    public static string ReadValidName(string prompt, string onlyDigitsMessage)
    {
        return ReadUntilValid(
            () => ReadString(prompt),
            val => val.EnsureValidName()
                      .NormalizeSpaces()
                      .EnsureNotNegativeNumber(Messages.NameNegative)
                      .EnsureNotOnlyDigits(onlyDigitsMessage)
        );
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