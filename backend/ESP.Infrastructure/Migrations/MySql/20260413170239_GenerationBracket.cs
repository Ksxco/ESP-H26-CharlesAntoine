using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESP.Infrastructure.Migrations.MySql
{
    /// <inheritdoc />
    public partial class GenerationBracket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE `tournois` ADD COLUMN `bracket` json NULL;
                UPDATE `tournois` SET `bracket` = '[]' WHERE `bracket` IS NULL;
                ALTER TABLE `tournois` ADD COLUMN `isBracketGenerated` boolean NOT NULL DEFAULT false;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            DELETE FROM disciplines 
            WHERE domaine_id IN (1, 2);

            DELETE FROM domaines 
            WHERE id IN (1, 2);

            DELETE FROM formats 
            WHERE `format` IN (
                '1vs1','2vs2','3vs3','5vs5','6vs6','7vs7','8vs8','10vs10','Solo','Duo','Squad'
            );

            DELETE FROM etats 
            WHERE `etat` IN (
                'En attente de validation',
                'En cours',
                'Terminé',
                'À venir',
                'Annulé'
            );
        ");
        }
    }
}
