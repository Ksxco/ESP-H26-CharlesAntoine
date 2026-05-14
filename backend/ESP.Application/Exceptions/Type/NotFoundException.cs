namespace ESP.Application.Exceptions.Type;

public class NotFoundException : Exception
{
    public NotFoundException(string message) 
        : base(message) { }
}