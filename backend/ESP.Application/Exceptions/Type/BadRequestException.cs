namespace ESP.Application.Exceptions.Type;

public class BadRequestException : Exception
{
    public BadRequestException(string message) 
        : base(message) { }
}
