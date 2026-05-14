using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddElectronicPrescriptionCompliance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DigitalSignature",
                table: "Prescriptions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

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
                name: "SignatureAlgorithm",
                table: "Prescriptions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignatureStatus",
                table: "Prescriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "Prescriptions",
                type: "datetime2",
                nullable: true);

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

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "PrescriptionDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 1,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen", "Paracetamol", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 2,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nang cung", "Amoxicillin", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 3,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen bao phim", "Losartan", "50 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 4,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen", "Metformin", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 5,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nang", "Omeprazole", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 6,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Thuoc hit khi dung", "Salbutamol", "100 mcg/lieu", "bình" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 7,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen", "Cefuroxime", "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 8,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen", "Loratadine", "10 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 9,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Bot pha uong", "Oresol", "27.9 g", "gói" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 10,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen", "Meloxicam", "7.5 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 11,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nen bao phim", "Atorvastatin", "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 12,
                columns: new[] { "DosageForm", "MedicineName", "Strength", "Unit" },
                values: new object[] { "Vien nang", "Nitrofurantoin", "100 mg", "viên" });

            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "MedicineId", "ActiveIngredient", "DosageForm", "IsActive", "Manufacturer", "MedicineCode", "MedicineName", "Strength", "Unit" },
                values: new object[,]
                {
                    { 13, "Amlodipine", "Vien nen", true, "Hataphar", "MED013", "Amlodipine", "5 mg", "viên" },
                    { 14, "Perindopril arginine", "Vien nen", true, "Servier", "MED014", "Perindopril", "5 mg", "viên" },
                    { 15, "Bisoprolol fumarate", "Vien nen bao phim", true, "Hasan", "MED015", "Bisoprolol", "5 mg", "viên" },
                    { 16, "Clopidogrel", "Vien nen bao phim", true, "Stellapharm", "MED016", "Clopidogrel", "75 mg", "viên" },
                    { 17, "Acetylsalicylic acid", "Vien nen bao tan ruot", true, "Bayer", "MED017", "Aspirin", "81 mg", "viên" },
                    { 18, "Furosemide", "Vien nen", true, "Mekophar", "MED018", "Furosemide", "40 mg", "viên" },
                    { 19, "Spironolactone", "Vien nen", true, "Sanofi", "MED019", "Spironolactone", "25 mg", "viên" },
                    { 20, "Insulin glargine", "But tiem", true, "Sanofi", "MED020", "Insulin glargine", "100 IU/ml", "bút" },
                    { 21, "Gliclazide", "Vien phong thich keo dai", true, "Servier", "MED021", "Gliclazide MR", "30 mg", "viên" },
                    { 22, "Pantoprazole", "Vien nen bao tan ruot", true, "Meyer-BPC", "MED022", "Pantoprazole", "40 mg", "viên" },
                    { 23, "Sucralfate", "Hon dich uong", true, "United Pharma", "MED023", "Sucralfate", "1 g", "gói" },
                    { 24, "Domperidone", "Vien nen", true, "OPV", "MED024", "Domperidone", "10 mg", "viên" },
                    { 25, "Zinc sulfate", "Vien nen", true, "Nam Ha Pharma", "MED025", "Zinc sulfate", "20 mg", "viên" },
                    { 26, "Azithromycin", "Vien nen bao phim", true, "Domesco", "MED026", "Azithromycin", "500 mg", "viên" },
                    { 27, "Levofloxacin", "Vien nen bao phim", true, "CPC1", "MED027", "Levofloxacin", "500 mg", "viên" },
                    { 28, "Cefixime", "Vien nang", true, "TV Pharm", "MED028", "Cefixime", "200 mg", "viên" },
                    { 29, "Acetylcysteine", "Bot pha uong", true, "DHG Pharma", "MED029", "Acetylcysteine", "200 mg", "gói" },
                    { 30, "Dextromethorphan hydrobromide", "Siro", true, "OPV", "MED030", "Dextromethorphan", "15 mg/5 ml", "chai" },
                    { 31, "Cetirizine", "Vien nen bao phim", true, "US Pharma USA", "MED031", "Cetirizine", "10 mg", "viên" },
                    { 32, "Chlorpheniramine maleate", "Vien nen", true, "Mekophar", "MED032", "Chlorpheniramine", "4 mg", "viên" },
                    { 33, "Methylprednisolone", "Vien nen", true, "Pfizer", "MED033", "Methylprednisolone", "16 mg", "viên" },
                    { 34, "Hydrocortisone", "Kem boi da", true, "Mekophar", "MED034", "Hydrocortisone", "1%", "tuýp" },
                    { 35, "Clotrimazole", "Kem boi da", true, "Bayer", "MED035", "Clotrimazole", "1%", "tuýp" },
                    { 36, "Calamine", "Dung dich boi da", true, "Rohto", "MED036", "Calamine lotion", "100 ml", "chai" },
                    { 37, "Diclofenac diethylamine", "Gel boi ngoai da", true, "Novartis", "MED037", "Diclofenac gel", "1%", "tuýp" },
                    { 38, "Eperisone hydrochloride", "Vien nen bao phim", true, "Abbott", "MED038", "Eperisone", "50 mg", "viên" },
                    { 39, "Calcium carbonate + Vitamin D3", "Vien nhai", true, "Sanofi", "MED039", "Calcium D3", "500 mg + 200 IU", "viên" },
                    { 40, "Ferrous fumarate + Folic acid", "Vien nang", true, "Phil Inter Pharma", "MED040", "Sat + Acid folic", "305 mg + 1 mg", "viên" },
                    { 41, "Vitamin B1 + B6 + B12", "Vien nen", true, "Mekophar", "MED041", "Vitamin B complex", "100 mg + 200 mg + 200 mcg", "viên" },
                    { 42, "Sodium chloride", "Dung dich tiem truyen", true, "B.Braun", "MED042", "Natri clorid", "0.9%", "chai" },
                    { 43, "Ceftriaxone", "Bot pha tiem", true, "Bidiphar", "MED043", "Ceftriaxone", "1 g", "lọ" },
                    { 44, "Gentamicin", "Dung dich tiem", true, "Mekophar", "MED044", "Gentamicin", "80 mg/2 ml", "ống" },
                    { 45, "Metronidazole", "Vien nen bao phim", true, "Imexpharm", "MED045", "Metronidazole", "250 mg", "viên" },
                    { 46, "Mebendazole", "Vien nhai", true, "Mebiphar", "MED046", "Mebendazole", "500 mg", "viên" },
                    { 47, "Loperamide hydrochloride", "Vien nang", true, "Boston Pharma", "MED047", "Loperamide", "2 mg", "viên" },
                    { 48, "Lactulose", "Siro", true, "Fresenius Kabi", "MED048", "Lactulose", "10 g/15 ml", "chai" },
                    { 49, "Budesonide", "Thuoc hit", true, "AstraZeneca", "MED049", "Budesonide", "200 mcg/lieu", "bình" },
                    { 50, "Sodium chloride", "Dung dich nho mui", true, "Vinh Phuc Pharma", "MED050", "Nuoc muoi sinh ly", "0.9%", "chai" }
                });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 1,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Losartan potassium", "Vien nen bao phim", "Losartan", 30, "50 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 2,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", 30, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 3,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", 14, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 4,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", 5, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 5,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Cefuroxime", "Vien nen", "Cefuroxime", 7, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 6,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", 3, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 7,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Meloxicam", "Vien nen", "Meloxicam", 10, "7.5 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 8,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", 10, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 9,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Dien giai oresol", "Bot pha uong", "Oresol", 3, "27.9 g", "gói" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 10,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", 3, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 11,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Nitrofurantoin", "Vien nang", "Nitrofurantoin", 5, "100 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 12,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Paracetamol", "Vien nen", "Paracetamol", 3, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 13,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Metformin hydrochloride", "Vien nen", "Metformin", 30, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 14,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", 30, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 15,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Losartan potassium", "Vien nen bao phim", "Losartan", 30, "50 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 16,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Atorvastatin", "Vien nen bao phim", "Atorvastatin", 30, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 17,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Omeprazole", "Vien nang", "Omeprazole", 14, "20 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 18,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Loratadine", "Vien nen", "Loratadine", 7, "10 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 19,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Cefuroxime", "Vien nen", "Cefuroxime", 7, "500 mg", "viên" });

            migrationBuilder.UpdateData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 20,
                columns: new[] { "ActiveIngredientSnapshot", "DosageFormSnapshot", "MedicineNameSnapshot", "Quantity", "StrengthSnapshot", "UnitSnapshot" },
                values: new object[] { "Salbutamol", "Thuoc hit khi dung", "Salbutamol", 5, "100 mcg/lieu", "bình" });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 1,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-001", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM", new DateTime(1975, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Le Van Binh", "BS-260004", "BS. Pham Duc Long", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 12, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 2,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-002", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM", new DateTime(1982, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Pham Quoc Dat", "BS-260001", "BS. Nguyen Minh An", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 13, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 3,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-003", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM", new DateTime(2001, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", "Vo My Duyen", "BS-260003", "BS. Le Thu Ha", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 14, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 4,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-004", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM", new DateTime(1968, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Dang Tuan Kiet", "BS-260002", "BS. Tran Quoc Bao", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 15, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 5,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-005", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM", new DateTime(1985, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", "Phan Nhu Quynh", "BS-260003", "BS. Le Thu Ha", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 16, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 6,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-006", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM", new DateTime(1999, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Do Minh Khoa", "BS-260001", "BS. Nguyen Minh An", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 17, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 7,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-007", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "66 Cao Thang, Phuong 4, Quan 10, TP.HCM", new DateTime(1987, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Le Anh Quan", "BS-260004", "BS. Pham Duc Long", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 18, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 8,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-008", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM", new DateTime(1959, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Pham Huu Nhan", "BS-260001", "BS. Nguyen Minh An", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 19, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 9,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-009", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM", new DateTime(1980, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Mai Thanh Son", "BS-260002", "BS. Tran Quoc Bao", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 20, 2, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 10,
                columns: new[] { "DigitalSignature", "FacilityAddress", "FacilityName", "PatientAddress", "PatientDateOfBirth", "PatientGender", "PatientName", "PrescriberLicenseNumber", "PrescriberName", "SignatureAlgorithm", "SignatureStatus", "SignedAt" },
                values: new object[] { "LEGACY-SIGN-010", "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh", "Phong kham Da khoa EMR System", "14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM", new DateTime(2013, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "Lam Gia Bao", "BS-260001", "BS. Nguyen Minh An", "HMACSHA256", "SIGNED_INTERNAL", new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 50);

            migrationBuilder.DropColumn(
                name: "DigitalSignature",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "FacilityAddress",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "FacilityName",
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
                name: "SignatureAlgorithm",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "SignatureStatus",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "SignedAt",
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
                name: "Quantity",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "StrengthSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "UnitSnapshot",
                table: "PrescriptionDetails");

            migrationBuilder.DropColumn(
                name: "DosageForm",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "Strength",
                table: "Medicines");

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 1,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Paracetamol 500mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 2,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Amoxicillin 500mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 3,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Losartan 50mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 4,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Metformin 500mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 5,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Omeprazole 20mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 6,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Salbutamol xit", "Binh" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 7,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Cefuroxime 500mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 8,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Loratadine 10mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 9,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "ORS", "Goi" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 10,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Meloxicam 7.5mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 11,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Atorvastatin 20mg", "Vien" });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 12,
                columns: new[] { "MedicineName", "Unit" },
                values: new object[] { "Nitrofurantoin 100mg", "Vien" });
        }
    }
}
