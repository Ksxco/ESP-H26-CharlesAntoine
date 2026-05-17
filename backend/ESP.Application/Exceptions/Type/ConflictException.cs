namespace ESP.Application.Exceptions.Type;

public class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message) { }
}
