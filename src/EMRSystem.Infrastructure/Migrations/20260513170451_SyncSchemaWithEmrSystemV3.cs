using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchemaWithEmrSystemV3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP INDEX IF EXISTS [IX_Doctors_LicenseNumber] ON [dbo].[Doctors];
                DROP INDEX IF EXISTS [IX_Doctors_UserId] ON [dbo].[Doctors];
                DROP INDEX IF EXISTS [IX_Patients_IdCard] ON [dbo].[Patients];
                DROP INDEX IF EXISTS [IX_Users_Email] ON [dbo].[Users];
                DROP INDEX IF EXISTS [IX_Appointments_CreatedBy] ON [dbo].[Appointments];
                DROP INDEX IF EXISTS [IX_Appointments_UpdatedBy] ON [dbo].[Appointments];

                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Appointments_Users_CreatedBy' AND parent_object_id = OBJECT_ID(N'dbo.Appointments'))
                    ALTER TABLE [dbo].[Appointments] DROP CONSTRAINT [FK_Appointments_Users_CreatedBy];

                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Appointments_Users_UpdatedBy' AND parent_object_id = OBJECT_ID(N'dbo.Appointments'))
                    ALTER TABLE [dbo].[Appointments] DROP CONSTRAINT [FK_Appointments_Users_UpdatedBy];
                """);

            migrationBuilder.AddColumn<string>(
                name: "PatientCode",
                table: "Patients",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoctorCode",
                table: "Doctors",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "AppointmentStatuses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Appointments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.Sql(
                """
                ;WITH NumberedPatients AS (
                    SELECT
                        PatientId,
                        ROW_NUMBER() OVER (ORDER BY PatientId) AS RowNum
                    FROM dbo.Patients
                )
                UPDATE p
                SET p.PatientCode = CONCAT('BN', YEAR(GETDATE()), RIGHT('0000' + CAST(np.RowNum AS varchar(4)), 4))
                FROM dbo.Patients p
                INNER JOIN NumberedPatients np ON np.PatientId = p.PatientId
                WHERE p.PatientCode IS NULL OR LTRIM(RTRIM(p.PatientCode)) = '';

                ;WITH NumberedDoctors AS (
                    SELECT
                        DoctorId,
                        ROW_NUMBER() OVER (ORDER BY DoctorId) AS RowNum
                    FROM dbo.Doctors
                )
                UPDATE d
                SET
                    d.DoctorCode = CONCAT('BS', RIGHT('000000' + CAST(nd.RowNum AS varchar(6)), 6)),
                    d.FullName = COALESCE(NULLIF(u.FullName, N''), NULLIF(d.FullName, N''), N'Chua cap nhat'),
                    d.Specialty = COALESCE(NULLIF(d.Specialization, N''), N'Chua cap nhat')
                FROM dbo.Doctors d
                INNER JOIN NumberedDoctors nd ON nd.DoctorId = d.DoctorId
                LEFT JOIN dbo.Users u ON u.UserId = d.UserId
                WHERE d.DoctorCode IS NULL
                   OR LTRIM(RTRIM(d.DoctorCode)) = ''
                   OR d.Specialty IS NULL
                   OR LTRIM(RTRIM(d.Specialty)) = ''
                   OR d.FullName IS NULL
                   OR LTRIM(RTRIM(d.FullName)) = '';

                UPDATE s
                SET s.SortOrder = CASE
                    WHEN s.StatusCode = 'PENDING' THEN 1
                    WHEN s.StatusCode = 'CONFIRMED' THEN 2
                    WHEN s.StatusCode = 'COMPLETED' THEN 3
                    WHEN s.StatusCode = 'CANCELLED' THEN 4
                    WHEN s.StatusCode = 'NO_SHOW' THEN 5
                    ELSE s.StatusId
                END
                FROM dbo.AppointmentStatuses s;

                UPDATE a
                SET
                    a.Note = CASE
                        WHEN a.Notes IS NULL THEN NULL
                        ELSE LEFT(a.Notes, 500)
                    END,
                    a.AppointmentDate = CASE
                        WHEN TRY_CONVERT(time(0), NULLIF(a.TimeSlot, '')) IS NULL THEN a.AppointmentDate
                        ELSE DATEADD(
                            SECOND,
                            DATEDIFF(SECOND, CAST('00:00:00' AS time), TRY_CONVERT(time(0), a.TimeSlot)),
                            CAST(CAST(a.AppointmentDate AS date) AS datetime)
                        )
                    END
                FROM dbo.Appointments a;
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.SystemLogs', N'U') IS NOT NULL
                BEGIN
                    CREATE TABLE [dbo].[SystemLogs_Parity] (
                        [LogId] BIGINT IDENTITY(1,1) NOT NULL,
                        [UserId] INT NULL,
                        [ActionId] INT NOT NULL,
                        [TableName] NVARCHAR(100) NULL,
                        [RecordId] INT NULL,
                        [OldValue] NVARCHAR(MAX) NULL,
                        [NewValue] NVARCHAR(MAX) NULL,
                        [IpAddress] VARCHAR(50) NULL,
                        [CreatedAt] DATETIME NOT NULL,
                        CONSTRAINT [PK_SystemLogs_Parity] PRIMARY KEY CLUSTERED ([LogId])
                    );

                    SET IDENTITY_INSERT [dbo].[SystemLogs_Parity] ON;

                    INSERT INTO [dbo].[SystemLogs_Parity] ([LogId], [UserId], [ActionId], [TableName], [RecordId], [OldValue], [NewValue], [IpAddress], [CreatedAt])
                    SELECT
                        CAST([LogId] AS BIGINT),
                        [UserId],
                        [ActionId],
                        [TableName],
                        [RecordId],
                        [OldValue],
                        [NewValue],
                        [IpAddress],
                        [CreatedAt]
                    FROM [dbo].[SystemLogs];

                    SET IDENTITY_INSERT [dbo].[SystemLogs_Parity] OFF;

                    DROP TABLE [dbo].[SystemLogs];
                    EXEC sp_rename N'dbo.SystemLogs_Parity', N'SystemLogs';

                    ALTER TABLE [dbo].[SystemLogs] WITH CHECK
                    ADD CONSTRAINT [FK_SystemLogs_Users_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]);

                    ALTER TABLE [dbo].[SystemLogs] WITH CHECK
                    ADD CONSTRAINT [FK_SystemLogs_LogActions_ActionId]
                    FOREIGN KEY ([ActionId]) REFERENCES [dbo].[LogActions] ([ActionId]);
                END
                """);

            migrationBuilder.DropColumn(
                name: "BloodType",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "EmergencyContact",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "EmergencyPhone",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Qualifications",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "YearsOfExperience",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "ColorCode",
                table: "AppointmentStatuses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AppointmentStatuses");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "AppointmentStatuses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "TimeSlot",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Appointments");

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "Users",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastLoginAt",
                table: "Users",
                type: "datetime",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Patients",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MedicalHistory",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdCard",
                table: "Patients",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Patients",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Patients",
                type: "datetime",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Allergies",
                table: "Patients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Patients",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PatientCode",
                table: "Patients",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Doctors",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "LicenseNumber",
                table: "Doctors",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DoctorCode",
                table: "Doctors",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StatusName",
                table: "AppointmentStatuses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "StatusCode",
                table: "AppointmentStatuses",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "Appointments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Appointments",
                type: "datetime",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.Sql(
                """
                DROP INDEX IF EXISTS [IX_Appointments_AppointmentDate] ON [dbo].[Appointments];
                DROP INDEX IF EXISTS [IX_Appointments_DoctorId_AppointmentDate] ON [dbo].[Appointments];
                DROP INDEX IF EXISTS [IX_Appointments_PatientId_AppointmentDate] ON [dbo].[Appointments];
                ALTER TABLE [dbo].[Appointments] ALTER COLUMN [AppointmentDate] datetime NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_PatientCode",
                table: "Patients",
                column: "PatientCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IdCard",
                table: "Patients",
                column: "IdCard",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_FullName",
                table: "Patients",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_DoctorCode",
                table: "Doctors",
                column: "DoctorCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNumber",
                table: "Doctors",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId",
                unique: true);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_AppointmentDate' AND object_id = OBJECT_ID(N'dbo.Appointments'))
                    CREATE NONCLUSTERED INDEX [IX_Appointments_AppointmentDate] ON [dbo].[Appointments] ([AppointmentDate] DESC);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_DoctorId_AppointmentDate' AND object_id = OBJECT_ID(N'dbo.Appointments'))
                    CREATE NONCLUSTERED INDEX [IX_Appointments_DoctorId_AppointmentDate] ON [dbo].[Appointments] ([DoctorId], [AppointmentDate] DESC);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_PatientId_AppointmentDate' AND object_id = OBJECT_ID(N'dbo.Appointments'))
                    CREATE NONCLUSTERED INDEX [IX_Appointments_PatientId_AppointmentDate] ON [dbo].[Appointments] ([PatientId], [AppointmentDate] DESC);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SystemLogs_UserId' AND object_id = OBJECT_ID(N'dbo.SystemLogs'))
                    CREATE NONCLUSTERED INDEX [IX_SystemLogs_UserId] ON [dbo].[SystemLogs] ([UserId]);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SystemLogs_ActionId' AND object_id = OBJECT_ID(N'dbo.SystemLogs'))
                    CREATE NONCLUSTERED INDEX [IX_SystemLogs_ActionId] ON [dbo].[SystemLogs] ([ActionId]);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SystemLogs_CreatedAt' AND object_id = OBJECT_ID(N'dbo.SystemLogs'))
                    CREATE NONCLUSTERED INDEX [IX_SystemLogs_CreatedAt] ON [dbo].[SystemLogs] ([CreatedAt] DESC);

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SystemLogs_UserId_CreatedAt' AND object_id = OBJECT_ID(N'dbo.SystemLogs'))
                    CREATE NONCLUSTERED INDEX [IX_SystemLogs_UserId_CreatedAt] ON [dbo].[SystemLogs] ([UserId], [CreatedAt] DESC);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP INDEX IF EXISTS [IX_SystemLogs_UserId_CreatedAt] ON [dbo].[SystemLogs];
                DROP INDEX IF EXISTS [IX_SystemLogs_CreatedAt] ON [dbo].[SystemLogs];
                DROP INDEX IF EXISTS [IX_SystemLogs_ActionId] ON [dbo].[SystemLogs];
                DROP INDEX IF EXISTS [IX_SystemLogs_UserId] ON [dbo].[SystemLogs];
                DROP INDEX IF EXISTS [IX_Appointments_PatientId_AppointmentDate] ON [dbo].[Appointments];
                DROP INDEX IF EXISTS [IX_Appointments_DoctorId_AppointmentDate] ON [dbo].[Appointments];
                DROP INDEX IF EXISTS [IX_Appointments_AppointmentDate] ON [dbo].[Appointments];
                """);

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Patients_PatientCode",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patients_IdCard",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patients_FullName",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_DoctorCode",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_LicenseNumber",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors");

            migrationBuilder.AddColumn<string>(
                name: "BloodType",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Patients",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContact",
                table: "Patients",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyPhone",
                table: "Patients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Patients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Doctors",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Doctors",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Doctors",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Qualifications",
                table: "Doctors",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Doctors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearsOfExperience",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Departments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Departments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Departments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Departments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColorCode",
                table: "AppointmentStatuses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AppointmentStatuses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "AppointmentStatuses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Appointments",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeSlot",
                table: "Appointments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Appointments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE d
                SET d.Specialization = d.Specialty
                FROM dbo.Doctors d;

                UPDATE a
                SET
                    a.Notes = a.Note,
                    a.TimeSlot = CONVERT(varchar(5), CAST(a.AppointmentDate AS time), 108)
                FROM dbo.Appointments a;
                """);

            migrationBuilder.DropColumn(
                name: "PatientCode",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "DoctorCode",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "AppointmentStatuses");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Appointments");

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.SystemLogs', N'U') IS NOT NULL
                BEGIN
                    CREATE TABLE [dbo].[SystemLogs_Legacy] (
                        [LogId] INT IDENTITY(1,1) NOT NULL,
                        [UserId] INT NOT NULL,
                        [ActionId] INT NOT NULL,
                        [TableName] NVARCHAR(100) NULL,
                        [RecordId] INT NULL,
                        [OldValue] NVARCHAR(MAX) NULL,
                        [NewValue] NVARCHAR(MAX) NULL,
                        [IpAddress] NVARCHAR(50) NULL,
                        [CreatedAt] DATETIME2 NOT NULL,
                        CONSTRAINT [PK_SystemLogs_Legacy] PRIMARY KEY CLUSTERED ([LogId])
                    );

                    SET IDENTITY_INSERT [dbo].[SystemLogs_Legacy] ON;

                    INSERT INTO [dbo].[SystemLogs_Legacy] ([LogId], [UserId], [ActionId], [TableName], [RecordId], [OldValue], [NewValue], [IpAddress], [CreatedAt])
                    SELECT
                        CAST([LogId] AS INT),
                        COALESCE([UserId], 1),
                        [ActionId],
                        [TableName],
                        [RecordId],
                        [OldValue],
                        [NewValue],
                        CAST([IpAddress] AS nvarchar(50)),
                        [CreatedAt]
                    FROM [dbo].[SystemLogs];

                    SET IDENTITY_INSERT [dbo].[SystemLogs_Legacy] OFF;

                    DROP TABLE [dbo].[SystemLogs];
                    EXEC sp_rename N'dbo.SystemLogs_Legacy', N'SystemLogs';

                    ALTER TABLE [dbo].[SystemLogs] WITH CHECK
                    ADD CONSTRAINT [FK_SystemLogs_Users_UserId]
                    FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]);

                    ALTER TABLE [dbo].[SystemLogs] WITH CHECK
                    ADD CONSTRAINT [FK_SystemLogs_LogActions_ActionId]
                    FOREIGN KEY ([ActionId]) REFERENCES [dbo].[LogActions] ([ActionId]);
                END
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastLoginAt",
                table: "Users",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Patients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MedicalHistory",
                table: "Patients",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IdCard",
                table: "Patients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime");

            migrationBuilder.AlterColumn<string>(
                name: "Allergies",
                table: "Patients",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Patients",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LicenseNumber",
                table: "Doctors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StatusName",
                table: "AppointmentStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "StatusCode",
                table: "AppointmentStatuses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "Appointments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Appointments",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "AppointmentDate",
                table: "Appointments",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IdCard",
                table: "Patients",
                column: "IdCard",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNumber",
                table: "Doctors",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CreatedBy",
                table: "Appointments",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UpdatedBy",
                table: "Appointments",
                column: "UpdatedBy");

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
    }
}
