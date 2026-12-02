using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediaLib.Loans.Api.Migrations
{
    /// <inheritdoc />
    public partial class AjoutNomUtilisateur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UtilisateurEmail",
                table: "Emprunts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UtilisateurNom",
                table: "Emprunts",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UtilisateurEmail",
                table: "Emprunts");

            migrationBuilder.DropColumn(
                name: "UtilisateurNom",
                table: "Emprunts");
        }
    }
}
