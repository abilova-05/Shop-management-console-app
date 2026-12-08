namespace Service.Helpers.Exceptions;

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}
