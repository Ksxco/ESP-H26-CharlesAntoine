namespace ESP.Application.DTOS;

public class ApiErrorResponseDto
{
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new List<string>();
    public int StatusCode { get; set; }

    public ApiErrorResponseDto() { }
}
