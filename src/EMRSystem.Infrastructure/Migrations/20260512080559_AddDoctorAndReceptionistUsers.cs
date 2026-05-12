using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorAndReceptionistUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4555));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4557));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4558));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4560));

            migrationBuilder.UpdateData(
                table: "AppointmentStatuses",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4561));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4493));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4495));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4497));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4499));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4501));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4411));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4413));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4414));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4415));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4416));

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4418));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4199));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4201));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4202));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4446));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FullName", "IsActive", "LastLoginAt", "PasswordHash", "RoleId", "Username" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4463), "nguyen.doctor@emr.vn", "BS. Nguyễn Văn An", true, null, "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 2, "doctor_nguyen" },
                    { 3, new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4465), "tran.receptionist@emr.vn", "Trần Thị Bình", true, null, "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_tran" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "CreatedAt", "DepartmentId", "Email", "FullName", "IsActive", "LicenseNumber", "Phone", "Qualifications", "Specialization", "UpdatedAt", "UserId", "YearsOfExperience" },
                values: new object[] { 1, new DateTime(2026, 5, 12, 8, 5, 57, 796, DateTimeKind.Utc).AddTicks(4530), 1, null, "", true, "BS-12345", "0901234567", null, "Nội khoa tổng quát", null, 2, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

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
        }
    }
}
