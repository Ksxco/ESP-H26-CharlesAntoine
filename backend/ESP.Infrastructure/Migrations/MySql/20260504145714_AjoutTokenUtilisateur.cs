using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESP.Infrastructure.Migrations.MySql
{
    /// <inheritdoc />
    public partial class AjoutTokenUtilisateur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE utilisateurs
                ADD COLUMN refreshToken VARCHAR(255) NULL;
                CREATE INDEX idx_refresh_token ON utilisateurs (refreshToken);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE utilisateurs
                DROP COLUMN refreshToken;
                DROP INDEX idx_refresh_token ON utilisateurs;
            ");
        }
    }
}
