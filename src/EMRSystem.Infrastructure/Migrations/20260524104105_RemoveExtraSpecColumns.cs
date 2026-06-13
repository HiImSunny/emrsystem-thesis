using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExtraSpecColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DigitalSignature",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "SignatureAlgorithm",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "SignedAt",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "DosageForm",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "Strength",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LogActions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DigitalSignature",
                table: "Prescriptions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignatureAlgorithm",
                table: "Prescriptions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "Prescriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "PrescriptionDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DosageForm",
                table: "Medicines",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Strength",
                table: "Medicines",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LogActions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 30, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 33, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 36, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 39, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 42, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 5, 1, 45, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 1,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 2,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang cung", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 3,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "50 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 4,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 5,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang", "20 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 6,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Thuoc hit khi dung", "100 mcg/lieu" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 7,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 8,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "10 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 9,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Bot pha uong", "27.9 g" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 10,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "7.5 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 11,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "20 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 12,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang", "100 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 13,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "5 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 14,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "5 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 15,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "5 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 16,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "75 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 17,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao tan ruot", "81 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 18,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "40 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 19,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "25 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 20,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "But tiem", "100 IU/ml" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 21,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien phong thich keo dai", "30 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 22,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao tan ruot", "40 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 23,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Hon dich uong", "1 g" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 24,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "10 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 25,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "20 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 26,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 27,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 28,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang", "200 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 29,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Bot pha uong", "200 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 30,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Siro", "15 mg/5 ml" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 31,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "10 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 32,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "4 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 33,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "16 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 34,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Kem boi da", "1%" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 35,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Kem boi da", "1%" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 36,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Dung dich boi da", "100 ml" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 37,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Gel boi ngoai da", "1%" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 38,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "50 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 39,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nhai", "500 mg + 200 IU" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 40,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang", "305 mg + 1 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 41,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen", "100 mg + 200 mg + 200 mcg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 42,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Dung dich tiem truyen", "0.9%" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 43,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Bot pha tiem", "1 g" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 44,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Dung dich tiem", "80 mg/2 ml" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 45,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nen bao phim", "250 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 46,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nhai", "500 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 47,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Vien nang", "2 mg" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 48,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Siro", "10 g/15 ml" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 49,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Thuoc hit", "200 mcg/lieu" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 50,
                columns: new[] { "DosageForm", "Strength" },
                values: new object[] { "Dung dich nho mui", "0.9%" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 1,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 2,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 3,
                column: "Quantity",
                value: 14);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 4,
                column: "Quantity",
                value: 5);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 5,
                column: "Quantity",
                value: 7);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 6,
                column: "Quantity",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 7,
                column: "Quantity",
                value: 10);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 8,
                column: "Quantity",
                value: 10);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 9,
                column: "Quantity",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 10,
                column: "Quantity",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 11,
                column: "Quantity",
                value: 5);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 12,
                column: "Quantity",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 13,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 14,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 15,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 16,
                column: "Quantity",
                value: 30);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 17,
                column: "Quantity",
                value: 14);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 18,
                column: "Quantity",
                value: 7);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 19,
                column: "Quantity",
                value: 7);

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 20,
                column: "Quantity",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 1,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-001", "HMACSHA256", new DateTime(2026, 3, 12, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 2,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-002", "HMACSHA256", new DateTime(2026, 3, 13, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 3,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-003", "HMACSHA256", new DateTime(2026, 3, 14, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 4,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-004", "HMACSHA256", new DateTime(2026, 3, 15, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 5,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-005", "HMACSHA256", new DateTime(2026, 3, 16, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 6,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-006", "HMACSHA256", new DateTime(2026, 3, 17, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 7,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-007", "HMACSHA256", new DateTime(2026, 3, 18, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 8,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-008", "HMACSHA256", new DateTime(2026, 3, 19, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 9,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-009", "HMACSHA256", new DateTime(2026, 3, 20, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 10,
                columns: new[] { "DigitalSignature", "SignatureAlgorithm", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-010", "HMACSHA256", new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc) });
        }
    }
}
