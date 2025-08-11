using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAnswerToTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserAnswer",
                table: "General",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 1,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 2,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 3,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 4,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 5,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 6,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 7,
                column: "UserAnswer",
                value: null);

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 8,
                column: "UserAnswer",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserAnswer",
                table: "General");
        }
    }
}
