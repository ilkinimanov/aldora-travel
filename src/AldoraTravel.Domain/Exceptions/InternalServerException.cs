using AldoraTravel.Domain.Exceptions;

namespace AldoraTravel.Domain;

public class InternalServerException : AppException
{
    public InternalServerException(string message = "Internal Server error occurred") : base(message) { }
}
