using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreOptionColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OptionA",
                table: "General",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OptionB",
                table: "General",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OptionC",
                table: "General",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OptionD",
                table: "General",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD" },
                values: new object[] { "Abuja", "Lagos", "Ekiti", "Abia" });

            migrationBuilder.UpdateData(
                table: "General",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD" },
                values: new object[] { "Peter Obi", "Goodluck Jonathan", "Bola Ahmedd Tinubu", "Muhammadu Buhari" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OptionA",
                table: "General");

            migrationBuilder.DropColumn(
                name: "OptionB",
                table: "General");

            migrationBuilder.DropColumn(
                name: "OptionC",
                table: "General");

            migrationBuilder.DropColumn(
                name: "OptionD",
                table: "General");
        }
    }
}
