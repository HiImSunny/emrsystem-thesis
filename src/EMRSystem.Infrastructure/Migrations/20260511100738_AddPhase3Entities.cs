using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase3Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppointmentStatuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ColorCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentStatuses", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IdCard = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmergencyContact = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmergencyPhone = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BloodType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Allergies = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MedicalHistory = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientId);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    DoctorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Qualifications = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.DoctorId);
                    table.ForeignKey(
                        name: "FK_Doctors_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctors_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeSlot = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                    table.ForeignKey(
                        name: "FK_Appointments_AppointmentStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "AppointmentStatuses",
                        principalColumn: "StatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AppointmentStatuses",
                columns: new[] { "StatusId", "ColorCode", "CreatedAt", "Description", "StatusCode", "StatusName" },
                values: new object[,]
                {
                    { 1, "#FFA500", new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4447), "Lịch hẹn đang chờ xác nhận", "PENDING", "Chờ xác nhận" },
                    { 2, "#0000FF", new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4449), "Lịch hẹn đã được xác nhận", "CONFIRMED", "Đã xác nhận" },
                    { 3, "#008000", new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4450), "Đã khám xong", "COMPLETED", "Hoàn thành" },
                    { 4, "#FF0000", new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4452), "Lịch hẹn bị hủy", "CANCELLED", "Đã hủy" },
                    { 5, "#808080", new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4453), "Bệnh nhân không đến khám", "NO_SHOW", "Không đến" }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DepartmentId", "CreatedAt", "DepartmentName", "Description", "IsActive", "Location", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4419), "Khoa Nội", "Khoa Nội tổng hợp", true, "Tầng 2", "0283123456", null },
                    { 2, new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4422), "Khoa Ngoại", "Khoa Ngoại tổng hợp", true, "Tầng 3", "0283123457", null },
                    { 3, new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4423), "Khoa Nhi", "Khoa Nhi - Sơ sinh", true, "Tầng 4", "0283123458", null },
                    { 4, new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4425), "Khoa Tim mạch", "Khoa Tim mạch can thiệp", true, "Tầng 5", "0283123459", null },
                    { 5, new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4426), "Khoa Thần kinh", "Khoa Thần kinh - Tâm thần", true, "Tầng 6", "0283123460", null }
                });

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
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 11, 10, 7, 38, 598, DateTimeKind.Utc).AddTicks(4397), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v." });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId",
                table: "Appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_StatusId",
                table: "Appointments",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentStatuses_StatusCode",
                table: "AppointmentStatuses",
                column: "StatusCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments",
                column: "DepartmentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_DepartmentId",
                table: "Doctors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNumber",
                table: "Doctors",
                column: "LicenseNumber",
                unique: true,
                filter: "[LicenseNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IdCard",
                table: "Patients",
                column: "IdCard",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "AppointmentStatuses");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3722));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3724));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3725));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3728));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3609));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3611));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3612));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 11, 8, 20, 17, 899, DateTimeKind.Utc).AddTicks(3751), "$2a$11$8Z3qJ5K9X7Y6W5V4U3T2R.eH0Z1Q2W3E4R5T6Y7U8I9O0P1A2S3D4F" });
        }
    }
}
