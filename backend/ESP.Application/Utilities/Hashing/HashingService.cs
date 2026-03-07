using ESP.Application.Entities;
using Microsoft.AspNetCore.Identity;

namespace ESP.Application.Utilities.Hashing;

public class Hashing
{
    
    public static Utilisateur HashPassword(Utilisateur utilisateur)
    {
        var hashPassword = new PasswordHasher<Entities.Utilisateur>().HashPassword(utilisateur, utilisateur.MotDePasse);
        utilisateur.MotDePasse = hashPassword.ToString();
        return utilisateur;
    }

    public static Utilisateur VerifyPassword(string motDePasse, string hashMotDePasse)
    {
        var result = new PasswordHasher<Entities.Utilisateur>().VerifyHashedPassword(null, hashMotDePasse, motDePasse);
        if (result == PasswordVerificationResult.Success)
            return new Utilisateur { MotDePasse = hashMotDePasse };
        else
            throw new Exception("Mot de passe incorrect");
    }
}
