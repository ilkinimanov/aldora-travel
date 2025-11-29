using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Exceptions;

public class DestinationNotFoundException : NotFoundException
{
    public DestinationNotFoundException(string field, string value) : base(nameof(Destination), field, value) { }
}
