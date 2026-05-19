using ESP.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AuthConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> builder)
    {
        builder.Property(t => t.Courriel)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.MotDePasse)
            .IsRequired()
            .HasMaxLength(255);
    }
}