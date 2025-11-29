namespace AldoraTravel.API.Exceptions;

public class HttpNotFoundException : HttpException
{
    public HttpNotFoundException(string message = "Resource not found") : base(404, message) { }
}
