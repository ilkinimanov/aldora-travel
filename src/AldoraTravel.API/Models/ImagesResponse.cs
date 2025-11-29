using AldoraTravel.Domain;

namespace AldoraTravel.API.Models;

public record ImagesResponse
{
    public required int DataCount { get; set; }
    public required IEnumerable<Image> Images { get; set; }
}
