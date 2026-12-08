namespace Service.Helpers.Extensions;

public static class StringExtensions
{
    public static bool ContainsIgnoreCase(this string source, string value)
    {
        return source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    public static bool EqualsIgnoreCase(this string source, string value)
    {
        return string.Equals(source, value, StringComparison.OrdinalIgnoreCase);
    }
}
