namespace Service.Helpers.Extensions;

public static class StringExtensions
{
    // Böyük/kiçik hərfi fərqləndirmədən "içində var?"
    public static bool ContainsIgnoreCase(this string source, string value)
    {
        return source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    // Böyük/kiçik hərfi fərqləndirmədən "tam bərabərdir?"
    public static bool EqualsIgnoreCase(this string source, string value)
    {
        return string.Equals(source, value, StringComparison.OrdinalIgnoreCase);
    }
}
