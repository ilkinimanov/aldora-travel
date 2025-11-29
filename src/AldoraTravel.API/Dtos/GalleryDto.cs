namespace AldoraTravel.Domain;

public record CreateImageDto
{
    public IFormFile Image { get; set; }
}
