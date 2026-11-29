using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FengShui.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveKua : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DropColumn(
                name: "BirthYear",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "KuaFormula",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "BirthYear",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "KuaFormula",
                table: "Clients");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BirthYear",
                table: "Players",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KuaFormula",
                table: "Players",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BirthYear",
                table: "Clients",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "KuaFormula",
                table: "Clients",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BirthYear", "KuaFormula" },
                values: new object[] { 1992, "Female" });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BirthYear", "KuaFormula" },
                values: new object[] { 1985, "Female" });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BirthYear", "KuaFormula" },
                values: new object[] { 2004, "Male" });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BirthYear", "KuaFormula" },
                values: new object[] { 1974, "Male" });

            migrationBuilder.InsertData(
                table: "Rules",
                columns: new[] { "Id", "Category", "Code", "RoomKind", "Severity", "Title", "Why" },
                values: new object[,]
                {
                    { 14, "Personal", "kua_bed", "Bedroom", "Suggestion", "Head points a good direction", "Everyone has four lucky directions from their kua number. Sleeping with your head towards one helps you rest." },
                    { 15, "Personal", "kua_desk", "Study", "Tip", "Facing a good direction at the desk", "Facing one of your lucky directions while you work is said to help success and focus." }
                });
        }
    }
}
