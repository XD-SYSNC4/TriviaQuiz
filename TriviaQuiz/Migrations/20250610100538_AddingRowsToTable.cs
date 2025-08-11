using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TriviaQuiz.Migrations
{
    /// <inheritdoc />
    public partial class AddingRowsToTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "General",
                columns: new[] { "Id", "Answer", "OptionA", "OptionB", "OptionC", "OptionD", "Question" },
                values: new object[,]
                {
                    { 3, "Carbon Dioxide", "Carbon Dioxide", "Oxygen", "Hydrogen", "Nitrogen", "WHhat do plants breathe in and humans breathe out?" },
                    { 4, "Pink", "Orange", "Pink", "Yellow", "Blue", "What do you get when you mix red and white?" },
                    { 5, "Hydrogen Peroxide", "Water", "Laughing Gas", "Hydogen Peroxide", "Hydrogen Oxide", "What is H202 commonly known as?" },
                    { 6, "Apple", "Apple", "Pineapple", "Orange", "Banana", "What fruit is known for keeping the doctor away if eaten once a day?" },
                    { 7, "72 hours", "48 hours", "76 hours", "46 hours", "72 hours", "How many hours are there in 3 days?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "General",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
