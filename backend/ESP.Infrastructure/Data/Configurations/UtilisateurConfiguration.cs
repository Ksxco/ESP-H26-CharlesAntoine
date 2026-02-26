using ESP.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.NomUtilisateur)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(t => t.Nom)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(t => t.Prenom)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(t => t.Adresse)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(t => t.Ville)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.Province)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.Telephone)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(t => t.Courriel)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.MotDePasse)
            .IsRequired()
            .HasMaxLength(255);

    }
}
