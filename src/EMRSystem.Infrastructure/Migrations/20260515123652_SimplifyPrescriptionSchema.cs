using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyPrescriptionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "FacilityAddress",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "FacilityName",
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
                name: "PatientAddress",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PatientDateOfBirth",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PatientGender",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PatientName",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PrescriberLicenseNumber",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PrescriberName",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "PrescriptionStatus",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "SignatureStatus",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "ActiveIngredientSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "DosageFormSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "MedicineNameSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "StrengthSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "UnitSnapshot",
                table: "PrescriptionDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FacilityAddress",
                table: "Prescriptions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FacilityName",
                table: "Prescriptions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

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
                name: "PatientAddress",
                table: "Prescriptions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PatientDateOfBirth",
                table: "Prescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PatientGender",
                table: "Prescriptions",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PatientName",
                table: "Prescriptions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrescriberLicenseNumber",
                table: "Prescriptions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrescriberName",
                table: "Prescriptions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionStatus",
                table: "Prescriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SignatureStatus",
                table: "Prescriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ActiveIngredientSnapshot",
                table: "PrescriptionDetails",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DosageFormSnapshot",
                table: "PrescriptionDetails",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicineNameSnapshot",
                table: "PrescriptionDetails",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StrengthSnapshot",
                table: "PrescriptionDetails",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitSnapshot",
                table: "PrescriptionDetails",
                type: "nvarchar(50)",
                maxLength: 50,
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
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 1,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Losartan potassium", "Vien nen bao phim", "Losartan", "50 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 2,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 3,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 4,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 5,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Cefuroxime", "Vien nen", "Cefuroxime", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 6,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 7,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Meloxicam", "Vien nen", "Meloxicam", "7.5 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 8,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 9,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Dien giai oresol", "Bot pha uong", "Oresol", "27.9 g", "gói" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 10,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 11,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Nitrofurantoin", "Vien nang", "Nitrofurantoin", "100 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 12,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 13,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Metformin hydrochloride", "Vien nen", "Metformin", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 14,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 15,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Losartan potassium", "Vien nen bao phim", "Losartan", "50 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 16,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 17,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 18,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Loratadine", "Vien nen", "Loratadine", "10 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 19,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Cefuroxime", "Vien nen", "Cefuroxime", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 20,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Salbutamol", "Thuoc hit khi dung", "Salbutamol", "100 mcg/lieu", "bình" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 1,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM", new DateTime(1975, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Le Van Binh", "BS-260004", "BS. Pham Duc Long", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 2,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM", new DateTime(1982, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Pham Quoc Dat", "BS-260001", "BS. Nguyen Minh An", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 3,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM", new DateTime(2001, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", "Vo My Duyen", "BS-260003", "BS. Le Thu Ha", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 4,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM", new DateTime(1968, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Dang Tuan Kiet", "BS-260002", "BS. Tran Quoc Bao", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 5,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM", new DateTime(1985, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", "Phan Nhu Quynh", "BS-260003", "BS. Le Thu Ha", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 6,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM", new DateTime(1999, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Do Minh Khoa", "BS-260001", "BS. Nguyen Minh An", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 7,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "66 Cao Thang, Phuong 4, Quan 10, TP.HCM", new DateTime(1987, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Le Anh Quan", "BS-260004", "BS. Pham Duc Long", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 8,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM", new DateTime(1959, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Pham Huu Nhan", "BS-260001", "BS. Nguyen Minh An", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 9,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM", new DateTime(1980, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Mai Thanh Son", "BS-260002", "BS. Tran Quoc Bao", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 10,
                columns: new[] { "FacilityAddress", "FacilityName", "IssuedAt", "NationalPrescriptionCode", "NationalSyncStatus", "NationalSyncedAt", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "PrescriptionStatus", "SignatureStatus" },
                values: new object[] { "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", null, null, null, null, "14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM", new DateTime(2013, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Lam Gia Bao", "BS-260001", "BS. Nguyen Minh An", "READY_FOR_SIGN", "SIGNED_INTERNAL" });

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrescriptionStatus",
                table: "Prescriptions",
                column: "PrescriptionStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_SignatureStatus",
                table: "Prescriptions",
                column: "SignatureStatus");
        }
    }
}
