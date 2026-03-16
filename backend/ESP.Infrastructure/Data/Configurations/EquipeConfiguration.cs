using ESP.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class EquipeConfiguration : IEntityTypeConfiguration<Equipe>
{
    public void Configure(EntityTypeBuilder<Equipe> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.NomEquipe).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(255);
        builder.Property(e => e.Logo).HasMaxLength(1000);
        builder.HasMany(e => e.Utilisateurs)
            .WithMany(u => u.Equipes)
            .UsingEntity<Dictionary<string, object>>(
                "EquipeUtilisateur",
                j => j
                    .HasOne<Utilisateur>()
                    .WithMany()
                    .HasForeignKey("UtilisateurId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<Equipe>()
                    .WithMany()
                    .HasForeignKey("EquipeId")
                    .OnDelete(DeleteBehavior.Cascade));
        builder.HasMany(e => e.Tournois)
            .WithMany(t => t.Equipes)
            .UsingEntity<Dictionary<string, object>>(
                "TournoiEquipe",
                j => j
                    .HasOne<Tournoi>()
                    .WithMany()
                    .HasForeignKey("TournoiId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<Equipe>()
                    .WithMany()
                    .HasForeignKey("EquipeId")
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
