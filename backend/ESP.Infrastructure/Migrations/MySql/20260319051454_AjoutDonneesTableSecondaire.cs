using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESP.Infrastructure.Migrations.MySql
{
    /// <inheritdoc />
    public partial class AjoutDonneesTableSecondaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO domaines (`domaine`) VALUES
                ('Jeux Vidéo'),
                ('Sports');
                INSERT INTO disciplines (discipline, domaine_id) VALUES
                ('League of Legends', 1),
                ('Dota 2', 1),
                ('Counter-Strike 2', 1),
                ('Valorant', 1),
                ('Fortnite', 1),
                ('Call of Duty', 1),
                ('Overwatch 2', 1),
                ('Rainbow Six Siege', 1),
                ('Rocket League', 1),
                ('Apex Legends', 1),
                ('StarCraft II', 1),
                ('Warcraft III', 1),
                ('Teamfight Tactics', 1),
                ('Super Smash Bros. Ultimate', 1),
                ('FIFA', 1);
                INSERT INTO disciplines (discipline, domaine_id) VALUES
                ('Football', 2),
                ('Basketball', 2),
                ('Hockey sur glace', 2),
                ('Tennis', 2),
                ('Baseball', 2),
                ('Volleyball', 2),
                ('Handball', 2),
                ('Badminton', 2),
                ('Tennis de table', 2),
                ('Natation', 2),
                ('Athlétisme', 2),
                ('Boxe', 2),
                ('MMA', 2),
                ('Golf', 2);
                INSERT INTO formats (`format`) VALUES
                ('1vs1'),
                ('2vs2'),
                ('3vs3'),
                ('5vs5'),
                ('6vs6'),
                ('7vs7'),
                ('8vs8'),
                ('10vs10'),
                ('Solo'),
                ('Duo'),
                ('Squad');
                INSERT INTO etats (`etat`) VALUES
                ('En attente de validation'),
                ('En cours'),
                ('Terminé'),
                ('À venir'),
                ('Annulé');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM disciplines WHERE discipline IN ('League of Legends', 'Dota 2', 'Counter-Strike 2', 'Valorant', 'Fortnite', 'Call of Duty', 'Overwatch 2', 'Rainbow Six Siege', 'Rocket League', 'Apex Legends', 'StarCraft II', 'Warcraft III', 'Teamfight Tactics', 'Super Smash Bros. Ultimate', 'FIFA');
                DELETE FROM disciplines WHERE discipline IN ('Football', 'Basketball', 'Hockey sur glace', 'Tennis', 'Baseball', 'Volleyball', 'Handball', 'Badminton', 'Tennis de table', 'Natation', 'Athlétisme', 'Boxe', 'MMA', 'Golf');
                DELETE FROM domaines WHERE domaine IN ('Jeux Vidéo', 'Sports');
                DELETE FROM formats WHERE format IN ('1vs1', '2vs2', '3vs3', '5vs5', '6vs6', '7vs7', '8vs8', '10vs10', 'Solo', 'Duo', 'Squad');
                DELETE FROM etats WHERE etat IN ('En attente de validation', 'En cours', 'Terminé', 'À venir', 'Annulé');
            ");
        }
    }
}
