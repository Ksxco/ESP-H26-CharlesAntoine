using DotNetEnv;
using ESP.Application.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ESP.Infrastructure;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Discipline> Disciplines { get; set; }

    public virtual DbSet<Domaine> Domaines { get; set; }

    public virtual DbSet<Equipe> Equipes { get; set; }

    public virtual DbSet<Etat> Etats { get; set; }

    public virtual DbSet<Format> Formats { get; set; }

    public virtual DbSet<Tournoi> Tournois { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            Env.Load();
            
            var server = Environment.GetEnvironmentVariable("DB_SERVER");
            var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "3306";
            var database = Environment.GetEnvironmentVariable("DB_DATABASE");
            var user = Environment.GetEnvironmentVariable("DB_USER");
            var password = Environment.GetEnvironmentVariable("DB_PASSWORD");
            
            var connectionString = $"server={server};port={port};database={database};uid={user};password={password};SslMode=Preferred";
            
            optionsBuilder.UseMySql(connectionString, Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("disciplines");

            entity.HasIndex(e => e.DomaineId, "fk_disciplines_domaines");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Discipline1)
                .HasMaxLength(50)
                .HasColumnName("discipline");
            entity.Property(e => e.DomaineId).HasColumnName("domaine_id");

            entity.HasOne(d => d.Domaine).WithMany(p => p.Disciplines)
                .HasForeignKey(d => d.DomaineId)
                .HasConstraintName("fk_disciplines_domaines");
        });

        modelBuilder.Entity<Domaine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("domaines");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Domaine1)
                .HasMaxLength(100)
                .HasColumnName("domaine");
        });

        modelBuilder.Entity<Equipe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("equipes");

            entity.HasIndex(e => e.DomaineId, "fk_equipes_domaines");

            entity.HasIndex(e => e.CapitaineId, "fk_equipes_utilisateurs_capitaine");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CapitaineId).HasColumnName("capitaine_id");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.DomaineId).HasColumnName("domaine_id");
            entity.Property(e => e.Logo)
                .HasMaxLength(1000)
                .HasColumnName("logo");
            entity.Property(e => e.NomEquipe)
                .HasMaxLength(100)
                .HasColumnName("nom_equipe");

            entity.HasOne(d => d.Capitaine).WithMany(p => p.Equipes)
                .HasForeignKey(d => d.CapitaineId)
                .HasConstraintName("fk_equipes_utilisateurs_capitaine");

            entity.HasOne(d => d.Domaine).WithMany(p => p.Equipes)
                .HasForeignKey(d => d.DomaineId)
                .HasConstraintName("fk_equipes_domaines");

            entity.HasMany(d => d.Utilisateurs).WithMany(p => p.EquipesNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "EquipesUtilisateur",
                    r => r.HasOne<Utilisateur>().WithMany()
                        .HasForeignKey("UtilisateurId")
                        .HasConstraintName("fk_eu_utilisateurs"),
                    l => l.HasOne<Equipe>().WithMany()
                        .HasForeignKey("EquipeId")
                        .HasConstraintName("fk_eu_equipes"),
                    j =>
                    {
                        j.HasKey("EquipeId", "UtilisateurId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("equipes_utilisateurs");
                        j.HasIndex(new[] { "UtilisateurId" }, "fk_eu_utilisateurs");
                        j.IndexerProperty<int>("EquipeId").HasColumnName("equipe_id");
                        j.IndexerProperty<int>("UtilisateurId").HasColumnName("utilisateur_id");
                    });
        });

        modelBuilder.Entity<Etat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("etats");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Etat1)
                .HasMaxLength(25)
                .HasColumnName("etat");
        });

        modelBuilder.Entity<Format>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("formats");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Format1)
                .HasMaxLength(10)
                .HasColumnName("format");
        });

        modelBuilder.Entity<Tournoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tournois");

            entity.HasIndex(e => e.DisciplineId, "fk_tournois_disciplines");

            entity.HasIndex(e => e.DomaineId, "fk_tournois_domaines");

            entity.HasIndex(e => e.EtatId, "fk_tournois_etats");

            entity.HasIndex(e => e.FormatId, "fk_tournois_formats");

            entity.HasIndex(e => e.ResponsableId, "fk_tournois_utilisateurs_responsable");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Archive)
                .HasDefaultValueSql("'0'")
                .HasColumnName("archive");
            entity.Property(e => e.Cashprize)
                .HasPrecision(10, 2)
                .HasColumnName("cashprize");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("date_creation");
            entity.Property(e => e.DateDebutInscription)
                .HasColumnType("datetime")
                .HasColumnName("date_debut_inscription");
            entity.Property(e => e.DateDebutTournoi)
                .HasColumnType("datetime")
                .HasColumnName("date_debut_tournoi");
            entity.Property(e => e.DateFinInscription)
                .HasColumnType("datetime")
                .HasColumnName("date_fin_inscription");
            entity.Property(e => e.DateFinTournoi)
                .HasColumnType("datetime")
                .HasColumnName("date_fin_tournoi");
            entity.Property(e => e.DatePublication)
                .HasColumnType("datetime")
                .HasColumnName("date_publication");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.DisciplineId).HasColumnName("discipline_id");
            entity.Property(e => e.DomaineId).HasColumnName("domaine_id");
            entity.Property(e => e.EtatId).HasColumnName("etat_id");
            entity.Property(e => e.FormatId).HasColumnName("format_id");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .HasColumnName("nom");
            entity.Property(e => e.ResponsableId).HasColumnName("responsable_id");
            entity.Property(e => e.Bracket).HasColumnName("bracket");

            entity.HasOne(d => d.Discipline).WithMany(p => p.Tournois)
                .HasForeignKey(d => d.DisciplineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tournois_disciplines");

            entity.HasOne(d => d.Domaine).WithMany(p => p.Tournois)
                .HasForeignKey(d => d.DomaineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tournois_domaines");

            entity.HasOne(d => d.Etat).WithMany(p => p.Tournois)
                .HasForeignKey(d => d.EtatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tournois_etats");

            entity.HasOne(d => d.Format).WithMany(p => p.Tournois)
                .HasForeignKey(d => d.FormatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tournois_formats");

            entity.HasOne(d => d.Responsable).WithMany(p => p.Tournois)
                .HasForeignKey(d => d.ResponsableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tournois_utilisateurs_responsable");

            entity.HasMany(d => d.Equipes).WithMany(p => p.Tournois)
                .UsingEntity<Dictionary<string, object>>(
                    "TournoisEquipe",
                    r => r.HasOne<Equipe>().WithMany()
                        .HasForeignKey("EquipeId")
                        .HasConstraintName("fk_te_equipes"),
                    l => l.HasOne<Tournoi>().WithMany()
                        .HasForeignKey("TournoiId")
                        .HasConstraintName("fk_te_tournois"),
                    j =>
                    {
                        j.HasKey("TournoiId", "EquipeId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("tournois_equipes");
                        j.HasIndex(new[] { "EquipeId" }, "fk_te_equipes");
                        j.IndexerProperty<int>("TournoiId").HasColumnName("tournoi_id");
                        j.IndexerProperty<int>("EquipeId").HasColumnName("equipe_id");
                    });
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("utilisateurs");

            entity.HasIndex(e => e.Courriel, "courriel").IsUnique();

            entity.HasIndex(e => e.NomUtilisateur, "nom_utilisateur").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adresse)
                .HasMaxLength(255)
                .HasColumnName("adresse");
            entity.Property(e => e.Courriel)
                .HasMaxLength(100)
                .HasColumnName("courriel");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("mot_de_passe");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.NomUtilisateur)
                .HasMaxLength(100)
                .HasColumnName("nom_utilisateur");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
            entity.Property(e => e.Province)
                .HasMaxLength(255)
                .HasColumnName("province");
            entity.Property(e => e.Telephone)
                .HasMaxLength(12)
                .HasColumnName("telephone");
            entity.Property(e => e.Ville)
                .HasMaxLength(255)
                .HasColumnName("ville");
            entity.Property(e => e.EstAdmin)
                .HasConversion<bool>()
                .HasDefaultValue(false)
                .HasColumnName("est_admin");
            entity.Property(e => e.RefreshToken)
                .HasMaxLength(255)
                .HasColumnName("refresh_token");
            entity.Property(e => e.RefreshTokenExpiration)
                .HasColumnType("datetime")
                .HasColumnName("refresh_token_expiration");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
