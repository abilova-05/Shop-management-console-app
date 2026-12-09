using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Service.Helpers.Extensions;

public static class ValidationExtensions
{
    public static string NormalizeSpaces(this string name)
    {
        return Regex.Replace(name, @"\s+", " ");
    }
    public static int EnsureValidId(this int id)
    {
        if (id <= 0) throw new InvalidInputException(Messages.InvalidId);
        return id;
    }

    public static string EnsureNotEmpty(this string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidInputException(message);
        return value.Trim();
    }

    public static string EnsureValidName(this string? name)
    {
        string trimmed = name.EnsureNotEmpty(Messages.NameEmpty)
                             .NormalizeSpaces(); 
        if (trimmed.Length > ValidationRules.MaxNameLength)
            throw new InvalidInputException(string.Format(Messages.NameTooLongFormat, ValidationRules.MaxNameLength));
        return trimmed;
    }

    public static int EnsureValidCount(this int count)
    {
        if (count <= 0) throw new InvalidInputException(Messages.CountNegative);
        return count;
    }

    public static decimal EnsureValidPrice(this decimal price)
    {
        if (price <= 0) throw new InvalidInputException(Messages.PriceNegative);
        return price;
    }

    public static string EnsureNotOnlyDigits(this string name, string message)
    {
        if (name.All(c => char.IsDigit(c) || char.IsWhiteSpace(c)))
            throw new InvalidInputException(message);
        return name;
    }
    public static string EnsureNotStartsWithDigit(this string name, string message)
    {
        if (char.IsDigit(name[0]))
            throw new InvalidInputException(message);
        return name;
    }
    public static string EnsureNotNegativeNumber(this string name, string message)
    {
        string normalized = name.Replace(',', '.');
        bool isNumber = decimal.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal number);

        if (isNumber && number < 0)
            throw new InvalidInputException(message);
        return name;
    }
}
