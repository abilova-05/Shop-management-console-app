namespace Service.Helpers.Exceptions;

// Bütün bizim xətaların əsas sinfi. Controller yalnız bunu tutur və mesajı göstərir.
public class AppException : Exception
{
    public AppException(string message) : base(message) { }
}
