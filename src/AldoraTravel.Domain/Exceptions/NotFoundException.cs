namespace AldoraTravel.Domain.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string entity, string field, string value) : base($"{entity} not found with given {field}: {value}") { }
}
