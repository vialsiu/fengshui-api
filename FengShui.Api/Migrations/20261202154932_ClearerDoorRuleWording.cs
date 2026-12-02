using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FengShui.Api.Migrations
{
    /// <inheritdoc />
    public partial class ClearerDoorRuleWording : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Title", "Why" },
                values: new object[] { "Face the door when you sit at the desk", "Turn the desk so the side you sit at faces the door. With your back to the door part of you stays on alert, so it's harder to focus." });

            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Title", "Why" },
                values: new object[] { "Face the door when you sit on the sofa", "Turn the sofa so you can see the door from it. Seeing who comes in lets you relax properly." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Title", "Why" },
                values: new object[] { "The desk can see the door", "Sitting with your back to the door keeps part of you on alert, so it's harder to focus." });

            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Title", "Why" },
                values: new object[] { "The sofa can see the door", "The command position works for the main seat in a living room too." });
        }
    }
}
