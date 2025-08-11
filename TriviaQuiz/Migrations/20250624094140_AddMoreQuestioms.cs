using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreQuestioms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "General",
                columns: new[] { "Id", "Answer", "OptionA", "OptionB", "OptionC", "OptionD", "Question", "UserAnswer" },
                values: new object[,]
                {
                    { 9, "Purple", "Red", "Purple", "Blue", "Yellow", "Which of the following colours is not a primary colour?", null },
                    { 10, "Mac", "Mac", "C#", "Java", "Go", "Which of these is not a Programming Language?", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
