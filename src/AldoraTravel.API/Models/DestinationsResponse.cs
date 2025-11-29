using AldoraTravel.Domain.Entities;

namespace AldoraTravel.API.Models;

public record DestinationsResponse
{
    public required int DataCount { get; set; }
    public required IEnumerable<Destination> Destinations { get; set; }
}
