namespace AldoraTravel.Domain.Exceptions;

public class ArgumentException : AppException
{
    public ArgumentException(string message = "Argument is invalid") : base(message) { }
}