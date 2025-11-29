namespace AldoraTravel.Domain.Exceptions;

public class ImageNotFoundException : NotFoundException
{
    public ImageNotFoundException(string field, string value) : base(nameof(Image), field, value) { }
}
