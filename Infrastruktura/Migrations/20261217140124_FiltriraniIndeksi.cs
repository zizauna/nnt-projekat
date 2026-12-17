using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class FiltriraniIndeksi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clanovi_BrojKartice",
                table: "Clanovi");

            migrationBuilder.DropIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_BrojKartice",
                table: "Clanovi",
                column: "BrojKartice",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clanovi_BrojKartice",
                table: "Clanovi");

            migrationBuilder.DropIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_BrojKartice",
                table: "Clanovi",
                column: "BrojKartice",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi",
                column: "Email",
                unique: true);
        }
    }
}
