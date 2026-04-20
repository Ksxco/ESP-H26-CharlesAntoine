using ESP.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

public class TournoiConfiguration : IEntityTypeConfiguration<Tournoi>
{
    public void Configure(EntityTypeBuilder<Tournoi> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Nom).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Description).HasMaxLength(255);
        builder.Property(t => t.DateDebutTournoi).IsRequired();
        builder.Property(t => t.DateFinTournoi).IsRequired();
        builder.Property(t => t.DateDebutInscription).IsRequired();
        builder.Property(t => t.DateFinInscription).IsRequired();
        builder.Property(t => t.Cashprize).HasColumnType("decimal(18,2)");
        builder.Property(t => t.Archive).HasDefaultValue(false);
        builder.Property(t => t.DateCreation).HasDefaultValueSql("GETDATE()");
        builder.Property(t => t.DatePublication);
        builder.Property(t => t.ToBracket).HasColumnName("bracket")
            .HasConversion(
                b => JsonSerializer.Serialize(b, (JsonSerializerOptions)null),
                s => JsonSerializer.Deserialize<Bracket>(s, (JsonSerializerOptions)null));
        builder.HasOne(t => t.Domaine)
            .WithMany(d => d.Tournois)
            .HasForeignKey(t => t.DomaineId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasOne(t => t.Responsable)
            .WithMany(u => u.Tournois)
            .HasForeignKey(t => t.ResponsableId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(t => t.Equipes)
            .WithMany(e => e.Tournois)
            .UsingEntity<Dictionary<string, object>>(
                "TournoiEquipe",
                j => j
                    .HasOne<Equipe>()
                    .WithMany()
                    .HasForeignKey("EquipeId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<Tournoi>()
                    .WithMany()
                    .HasForeignKey("TournoiId")
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
