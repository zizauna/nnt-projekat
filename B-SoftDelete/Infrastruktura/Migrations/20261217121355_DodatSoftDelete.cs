using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class DodatSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Clanovi",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "Clanovi",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Clanovi",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Clanovi");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Clanovi");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Clanovi");
        }
    }
}
