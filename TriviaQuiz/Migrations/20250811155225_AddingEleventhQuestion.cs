using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddingEleventhQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "General",
                columns: new[] { "Id", "Answer", "OptionA", "OptionB", "OptionC", "OptionD", "Question", "UserAnswer" },
                values: new object[] { 11, "7", "6", "7", "5", "8", "How manyt colours does the rainbow have?", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
