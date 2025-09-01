using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dialy_Dairy.Migrations
{
    /// <inheritdoc />
    public partial class AddDiaryEntryTable : Migration
    {
        /// <inheritdoc /> 
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiaryEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiaryEntries", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "CreatedOn", "Title" },
                values: new object[,]
                {
                    { 1, "learned new things", new DateTime(2025, 8, 30, 16, 5, 11, 657, DateTimeKind.Local).AddTicks(838), "went hiking" },
                    { 2, "Finished reading C# in Depth", new DateTime(2025, 8, 30, 16, 5, 11, 658, DateTimeKind.Local).AddTicks(3869), "Read a book" },
                    { 3, "Tried a new pasta recipe", new DateTime(2025, 8, 30, 16, 5, 11, 658, DateTimeKind.Local).AddTicks(3880), "Cooked dinner" },
                    { 4, "Watched Inception and loved it", new DateTime(2025, 8, 30, 16, 5, 11, 658, DateTimeKind.Local).AddTicks(3882), "Watched a movie" },
                    { 5, "Completed a 1-hour workout", new DateTime(2025, 8, 30, 16, 5, 11, 658, DateTimeKind.Local).AddTicks(3883), "Gym session" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiaryEntries");
        }
    }
}
