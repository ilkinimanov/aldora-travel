using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Exceptions;

public class UserNotFoundException : NotFoundException
{
    public UserNotFoundException(string field, string value) : base(nameof(User), field, value) { }
}