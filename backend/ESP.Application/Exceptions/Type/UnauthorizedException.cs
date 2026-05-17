namespace ESP.Application.Exceptions.Type;

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) 
        : base(message) { }
}
