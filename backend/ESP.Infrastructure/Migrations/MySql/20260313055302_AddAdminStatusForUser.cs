using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESP.Infrastructure.Migrations.MySql
{
    /// <inheritdoc />
    public partial class AddAdminStatusForUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "est_admin",
                table: "utilisateurs",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "est_admin",
                table: "utilisateurs");
        }
    }
}
