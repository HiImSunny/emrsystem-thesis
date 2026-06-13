using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAiSuggestionConfidenceAndCandidates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CandidatesJson",
                table: "AISuggestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Confidence",
                table: "AISuggestions",
                type: "float",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 1,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 2,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 3,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 4,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 5,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 6,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 7,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 8,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 9,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 10,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 11,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 12,
                columns: new[] { "CandidatesJson", "Confidence" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CandidatesJson",
                table: "AISuggestions");

            migrationBuilder.DropColumn(
                name: "Confidence",
                table: "AISuggestions");
        }
    }
}
