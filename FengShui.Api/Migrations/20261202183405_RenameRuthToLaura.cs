using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FengShui.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameRuthToLaura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Laura Byrne");

            migrationBuilder.UpdateData(
                table: "Layouts",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "The Byrne living room as it is");

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "The Byrne living room");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Ruth Okafor");

            migrationBuilder.UpdateData(
                table: "Layouts",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "The Okafor living room as it is");

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "The Okafor living room");
        }
    }
}
