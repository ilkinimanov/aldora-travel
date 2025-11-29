using AldoraTravel.Domain.Exceptions;

namespace AldoraTravel.Domain.Common;

public class UserAlreadyExistsException : ConflictException
{
    public UserAlreadyExistsException(string email) : base($"User already exists with Email: {email}") { }
}
