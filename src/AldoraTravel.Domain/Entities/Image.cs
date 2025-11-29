using AldoraTravel.Domain.Common;

namespace AldoraTravel.Domain;

public class Image : BaseEntity
{
    public required string ImagePath { get; set; }
}
