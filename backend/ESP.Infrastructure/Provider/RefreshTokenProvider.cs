using ESP.Application.Interfaces;
using System.Security.Cryptography;

namespace ESP.Infrastructure.Provider;

public class RefreshTokenProvider : IRefreshTokenProvider
{
    public string Generate()
    {
        byte[] bytes = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
