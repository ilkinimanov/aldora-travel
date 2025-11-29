using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Exceptions;

public class TravelNotFoundException : NotFoundException
{
    public TravelNotFoundException(string field, string value) : base(nameof(Travel), field, value) { }
}
