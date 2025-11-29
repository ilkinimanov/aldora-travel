namespace AldoraTravel.API.Exceptions;

public class HttpException : Exception
{
    public HttpException(int statusCode, string message) : base(message) { }
}
