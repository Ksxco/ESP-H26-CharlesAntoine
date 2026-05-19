using ESP.Application.Entities;
using ESP.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ESP.Infrastructure.Provider;

// Ce service de TokenProvider a été réalisé avec l'aide de la vidéo suivante : https://www.youtube.com/watch?v=6DWJIyipxzw
public sealed class AccessTokenProvider : IAccessTokenProvider
{
    private readonly IConfiguration configuration;
    public AccessTokenProvider(IConfiguration configuration)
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
                new Claim("id", utilisateur.Id.ToString()),
                new Claim("username", utilisateur.NomUtilisateur),
                new Claim("role", utilisateur.EstAdmin ? "Admin" : "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Ajout d'un identifiant unique pour le token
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
