namespace ESP.Application.Exceptions.Type;

public class ValidationException : Exception
{
    public List<string> Errors { get; set; }
    
    public ValidationException(List<string> errors)
        : base("Des erreurs de validation sont survenues.")
    {
        Errors = errors;
    }
}
