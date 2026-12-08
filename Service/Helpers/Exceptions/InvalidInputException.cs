namespace Service.Helpers.Exceptions;

public class InvalidInputException : AppException
{
    public InvalidInputException(string message) : base(message) { }
}
