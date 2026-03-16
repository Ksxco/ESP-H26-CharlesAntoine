namespace ESP.Application.DTOS.Utilisateur;

public class UtilisateurDto
{
    public int Id { get; set; }
    public string NomUtilisateur { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string Adresse { get; set; }
    public string Ville { get; set; }
    public string Province { get; set; }
    public string Telephone { get; set; }
    public string Courriel { get; set; }
    public string MotDePasse { get; set; }
    public bool EstAdmin { get; set; }

    public UtilisateurDto() { }
}
