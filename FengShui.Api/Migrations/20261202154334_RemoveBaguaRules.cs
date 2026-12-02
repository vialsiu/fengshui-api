using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FengShui.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBaguaRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rules",
                keyColumn: "Id",
                keyValue: 13);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Rules",
                columns: new[] { "Id", "Category", "Code", "RoomKind", "Severity", "Title", "Why" },
                values: new object[,]
                {
                    { 7, "Room", "desk_knowledge", "Study", "Tip", "Desk in the knowledge area", "The knowledge area of the bagua is about study and self growth, the best place to learn." },
                    { 13, "General", "plant_wealth", null, "Tip", "A plant in the wealth area", "Healthy plants are wood energy, and wood feeds growth in the wealth corner." }
                });
        }
    }
}
