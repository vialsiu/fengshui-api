using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FengShui.Api.Migrations
{
    /// <inheritdoc />
    public partial class DeskRuleJudgesTheChair : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 6,
                column: "Why",
                value: "Turn the desk chair so you face the door while you work. With your back to the door part of you stays on alert, so it's harder to focus.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 6,
                column: "Why",
                value: "Turn the desk so the side you sit at faces the door. With your back to the door part of you stays on alert, so it's harder to focus.");
        }
    }
}
