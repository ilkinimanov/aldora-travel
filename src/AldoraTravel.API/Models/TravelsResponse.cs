using AldoraTravel.Domain.Entities;

namespace AldoraTravel.API.Models;

public class TravelsResponse
{
    public required int DataCount { get; set; }
    public required IEnumerable<Travel> Travels { get; set; }
}
