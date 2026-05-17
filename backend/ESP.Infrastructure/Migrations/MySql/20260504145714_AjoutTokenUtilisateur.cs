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
                ADD COLUMN refresh_token VARCHAR(255) NULL;
                ADD COLUMN refresh_token_expiration DATETIME NULL;
                CREATE INDEX idx_refresh_token ON utilisateurs (refresh_token);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE utilisateurs
                DROP COLUMN refresh_token;
                DROP COLUMN refresh_token_expiration;
                DROP INDEX idx_refresh_token ON utilisateurs;
            ");
        }
    }
}
