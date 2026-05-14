using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemSettingsAndPrescriptionWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "IssuedAt",
                table: "Prescriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalPrescriptionCode",
                table: "Prescriptions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalSyncStatus",
                table: "Prescriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NationalSyncedAt",
                table: "Prescriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionStatus",
                table: "Prescriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    SettingKey = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SettingValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.SettingKey);
                });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 1,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 2,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 3,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 4,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 5,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 6,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 7,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 8,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 9,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 10,
                columns: new[] { "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PrescriptionStatus" },
                values: new object[] { null, null, null, null, "READY_FOR_SIGN" });

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrescriptionStatus",
                table: "Prescriptions",
                column: "PrescriptionStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_SignatureStatus",
                table: "Prescriptions",
                column: "SignatureStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropIndex(
                name: "IX_Prescriptions_PrescriptionStatus",
                table: "Prescriptions");

            migrationBuilder.DropIndex(
                name: "IX_Prescriptions_SignatureStatus",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "IssuedAt",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "NationalPrescriptionCode",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "NationalSyncStatus",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "NationalSyncedAt",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PrescriptionStatus",
                table: "Prescriptions");
        }
    }
}
