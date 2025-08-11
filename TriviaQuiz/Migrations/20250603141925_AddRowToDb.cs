using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddRowToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "General",
                columns: new[] { "Id", "Answer", "Question" },
                values: new object[] { 1, "Abuja", "What is the Capital of Nigeria?" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
