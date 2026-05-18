namespace ESP.Application.DTOS;

public class AuthRefreshDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
