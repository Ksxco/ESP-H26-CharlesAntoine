namespace ESP.Application.Entities;

public class AuthRefresh
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
