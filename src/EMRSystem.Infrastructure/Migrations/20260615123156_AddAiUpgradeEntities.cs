using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAiUpgradeEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DifferentialDiagnoses",
                table: "MedicalRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FollowUpPlan",
                table: "MedicalRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HistoryOfPresentIllness",
                table: "MedicalRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhysicalExamination",
                table: "MedicalRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClinicalSummary",
                table: "AISuggestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderUsed",
                table: "AISuggestions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasoningJson",
                table: "AISuggestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecommendedTests",
                table: "AISuggestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Warnings",
                table: "AISuggestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AIChatSessions",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: true),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    SessionTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProviderUsed = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessageAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIChatSessions", x => x.SessionId);
                    table.ForeignKey(
                        name: "FK_AIChatSessions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AIChatSessions_MedicalRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "RecordId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AISettings",
                columns: table => new
                {
                    SettingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SettingKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SettingValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsEncrypted = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AISettings", x => x.SettingId);
                    table.ForeignKey(
                        name: "FK_AISettings_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AIChatMessages",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContextJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIChatMessages", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_AIChatMessages_AIChatSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "AIChatSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AISettings",
                columns: new[] { "SettingId", "Description", "IsEncrypted", "SettingKey", "SettingValue", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Google Gemini API Key", true, "gemini_api_key", "<REDACTED_ENCRYPTED_API_KEY>", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6342), null },
                    { 2, "Gemini model ID", false, "gemini_model", "gemini-3.1-flash-lite", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6344), null },
                    { 3, "Ollama server URL", false, "ollama_base_url", "http://localhost:11434", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6345), null },
                    { 4, "Ollama model name", false, "ollama_model", "qwen3:8b", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6346), null },
                    { 5, "gemini_first | ollama_first | gemini_only | ollama_only", false, "provider_priority", "gemini_first", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6348), null },
                    { 6, "Cảnh báo hiển thị cho người dùng", false, "ai_disclaimer", "Kết quả chỉ mang tính tham khảo, không thay thế chẩn đoán của bác sĩ", new DateTime(2026, 6, 15, 12, 31, 54, 299, DateTimeKind.Utc).AddTicks(6349), null }
                });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 1,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 2,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 3,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 4,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 5,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 6,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 7,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 8,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 9,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 10,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 11,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 12,
                columns: new[] { "ClinicalSummary", "ProviderUsed", "ReasoningJson", "RecommendedTests", "Warnings" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 1,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 2,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 3,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 4,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 5,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 6,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 7,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 8,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 9,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 10,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 11,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 12,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 13,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 14,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 15,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 16,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 17,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 18,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 19,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 20,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 21,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 22,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 23,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 24,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 25,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 26,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 27,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 28,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 29,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 30,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 31,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 32,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 33,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 34,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 35,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 36,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 37,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 38,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 39,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 40,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 41,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 42,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 43,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 44,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 45,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 46,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 47,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 48,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 49,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 50,
                columns: new[] { "DifferentialDiagnoses", "FollowUpPlan", "HistoryOfPresentIllness", "PhysicalExamination" },
                values: new object[] { null, null, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AIChatMessages_SessionId",
                table: "AIChatMessages",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_AIChatSessions_DoctorId",
                table: "AIChatSessions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_AIChatSessions_RecordId",
                table: "AIChatSessions",
                column: "RecordId");

            migrationBuilder.CreateIndex(
                name: "IX_AISettings_SettingKey",
                table: "AISettings",
                column: "SettingKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AISettings_UpdatedBy",
                table: "AISettings",
                column: "UpdatedBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIChatMessages");

            migrationBuilder.DropTable(
                name: "AISettings");

            migrationBuilder.DropTable(
                name: "AIChatSessions");

            migrationBuilder.DropColumn(
                name: "DifferentialDiagnoses",
                table: "MedicalRecords");

            migrationBuilder.DropColumn(
                name: "FollowUpPlan",
                table: "MedicalRecords");

            migrationBuilder.DropColumn(
                name: "HistoryOfPresentIllness",
                table: "MedicalRecords");

            migrationBuilder.DropColumn(
                name: "PhysicalExamination",
                table: "MedicalRecords");

            migrationBuilder.DropColumn(
                name: "ClinicalSummary",
                table: "AISuggestions");

            migrationBuilder.DropColumn(
                name: "ProviderUsed",
                table: "AISuggestions");

            migrationBuilder.DropColumn(
                name: "ReasoningJson",
                table: "AISuggestions");

            migrationBuilder.DropColumn(
                name: "RecommendedTests",
                table: "AISuggestions");

            migrationBuilder.DropColumn(
                name: "Warnings",
                table: "AISuggestions");
        }
    }
}
