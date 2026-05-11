using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase4Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Diseases",
                columns: table => new
                {
                    DiseaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Icd10Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DiseaseName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DiseaseNameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diseases", x => x.DiseaseId);
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecordStatuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecordStatuses", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Medicines",
                columns: table => new
                {
                    MedicineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicineCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MedicineName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActiveIngredient = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicines", x => x.MedicineId);
                });

            migrationBuilder.CreateTable(
                name: "Symptoms",
                columns: table => new
                {
                    SymptomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SymptomName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SymptomCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Symptoms", x => x.SymptomId);
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecords",
                columns: table => new
                {
                    RecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VitalSigns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClinicalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiseaseId = table.Column<int>(type: "int", nullable: true),
                    DiagnosisText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TreatmentPlan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecords", x => x.RecordId);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Diseases_DiseaseId",
                        column: x => x.DiseaseId,
                        principalTable: "Diseases",
                        principalColumn: "DiseaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_MedicalRecordStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "MedicalRecordStatuses",
                        principalColumn: "StatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AISuggestions",
                columns: table => new
                {
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    SuggestedDiagnosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModelVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AISuggestions", x => x.SuggestionId);
                    table.ForeignKey(
                        name: "FK_AISuggestions_MedicalRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "RecordId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    PrescriptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrescriptionCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_MedicalRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "RecordId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecordSymptoms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    SymptomId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordSymptoms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecordSymptoms_MedicalRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "RecordId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecordSymptoms_Symptoms_SymptomId",
                        column: x => x.SymptomId,
                        principalTable: "Symptoms",
                        principalColumn: "SymptomId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AIFeedbacks",
                columns: table => new
                {
                    FeedbackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SuggestionId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    IsAccepted = table.Column<bool>(type: "bit", nullable: true),
                    ActualDiseaseId = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FeedbackAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIFeedbacks", x => x.FeedbackId);
                    table.ForeignKey(
                        name: "FK_AIFeedbacks_AISuggestions_SuggestionId",
                        column: x => x.SuggestionId,
                        principalTable: "AISuggestions",
                        principalColumn: "SuggestionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AIFeedbacks_Diseases_ActualDiseaseId",
                        column: x => x.ActualDiseaseId,
                        principalTable: "Diseases",
                        principalColumn: "DiseaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AIFeedbacks_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionDetails",
                columns: table => new
                {
                    DetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrescriptionId = table.Column<int>(type: "int", nullable: false),
                    MedicineId = table.Column<int>(type: "int", nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionDetails", x => x.DetailId);
                    table.ForeignKey(
                        name: "FK_PrescriptionDetails_Medicines_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicines",
                        principalColumn: "MedicineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrescriptionDetails_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "PrescriptionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5193));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5195));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5196));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5198));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5226));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5162));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5165));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5098));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5100));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5102));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5104));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5105));

            migrationBuilder.InsertData(
                table: "MedicalRecordStatuses",
                columns: new[] { "StatusId", "SortOrder", "StatusCode", "StatusName" },
                values: new object[,]
                {
                    { 1, 1, "DRAFT", "Nháp" },
                    { 2, 2, "IN_PROGRESS", "Đang khám" },
                    { 3, 3, "COMPLETED", "Hoàn thành" },
                    { 4, 4, "ARCHIVED", "Lưu trữ" }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(4957));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(4959));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(4960));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 18, 49, 36, 197, DateTimeKind.Utc).AddTicks(5131));

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CreatedBy",
                table: "Appointments",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UpdatedBy",
                table: "Appointments",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AIFeedbacks_ActualDiseaseId",
                table: "AIFeedbacks",
                column: "ActualDiseaseId");

            migrationBuilder.CreateIndex(
                name: "IX_AIFeedbacks_DoctorId",
                table: "AIFeedbacks",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_AIFeedbacks_SuggestionId",
                table: "AIFeedbacks",
                column: "SuggestionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AISuggestions_RecordId",
                table: "AISuggestions",
                column: "RecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Diseases_Icd10Code",
                table: "Diseases",
                column: "Icd10Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_DiseaseId",
                table: "MedicalRecords",
                column: "DiseaseId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_DoctorId",
                table: "MedicalRecords",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_PatientId",
                table: "MedicalRecords",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_RecordCode",
                table: "MedicalRecords",
                column: "RecordCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_StatusId",
                table: "MedicalRecords",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_UserId",
                table: "MedicalRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordStatuses_StatusCode",
                table: "MedicalRecordStatuses",
                column: "StatusCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_MedicineCode",
                table: "Medicines",
                column: "MedicineCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDetails_MedicineId",
                table: "PrescriptionDetails",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDetails_PrescriptionId_MedicineId",
                table: "PrescriptionDetails",
                columns: new[] { "PrescriptionId", "MedicineId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrescriptionCode",
                table: "Prescriptions",
                column: "PrescriptionCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_RecordId",
                table: "Prescriptions",
                column: "RecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecordSymptoms_RecordId_SymptomId",
                table: "RecordSymptoms",
                columns: new[] { "RecordId", "SymptomId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecordSymptoms_SymptomId",
                table: "RecordSymptoms",
                column: "SymptomId");

            migrationBuilder.CreateIndex(
                name: "IX_Symptoms_SymptomCode",
                table: "Symptoms",
                column: "SymptomCode",
                unique: true,
                filter: "[SymptomCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Symptoms_SymptomName",
                table: "Symptoms",
                column: "SymptomName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Users_CreatedBy",
                table: "Appointments",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Users_UpdatedBy",
                table: "Appointments",
                column: "UpdatedBy",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Users_CreatedBy",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Users_UpdatedBy",
                table: "Appointments");

            migrationBuilder.DropTable(
                name: "AIFeedbacks");

            migrationBuilder.DropTable(
                name: "PrescriptionDetails");

            migrationBuilder.DropTable(
                name: "RecordSymptoms");

            migrationBuilder.DropTable(
                name: "AISuggestions");

            migrationBuilder.DropTable(
                name: "Medicines");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "Symptoms");

            migrationBuilder.DropTable(
                name: "MedicalRecords");

            migrationBuilder.DropTable(
                name: "Diseases");

            migrationBuilder.DropTable(
                name: "MedicalRecordStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CreatedBy",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_UpdatedBy",
                table: "Appointments");

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4447));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4449));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4450));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4452));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4453));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4419));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4422));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4423));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4425));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4426));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4365));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4367));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4368));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4369));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4371));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4251));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4252));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4254));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4397));
        }
    }
}
