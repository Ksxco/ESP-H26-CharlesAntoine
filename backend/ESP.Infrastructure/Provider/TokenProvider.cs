using ESP.Application.Entities;
using ESP.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace ESP.Infrastructure.Provider;

// Ce service de TokenProvider a été réalisé avec l'aide de la vidéo suivante : https://www.youtube.com/watch?v=6DWJIyipxzw
public sealed class TokenProvider : ITokenProvider
{
    private readonly IConfiguration configuration;
    public TokenProvider(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public string CreateToken(Utilisateur utilisateur)
    {

        string secretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("La clé secrète pour JWT n'est pas configurée.");
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
                new Claim(ClaimTypes.Name, utilisateur.NomUtilisateur),
                new Claim(ClaimTypes.Email, utilisateur.Courriel),
                new Claim(ClaimTypes.Role, utilisateur.EstAdmin ? "Admin" : "User")
            }),
            Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationMinutes")),
            SigningCredentials = credentials,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"]
        };

        var tokenHandler = new JsonWebTokenHandler();

        string token = tokenHandler.CreateToken(tokenDescriptor);
        return token;
    }
}
