/* ============================================
   EMRSystem - Physical Data Model
   Dành cho PowerDesigner 15.2 Reverse Engineering
   Target DBMS: Microsoft SQL Server
   ============================================ */

/* ---------- NHÓM 1: AUTH & SYSTEM ---------- */

CREATE TABLE [Roles] (
    [RoleId]          INT             IDENTITY(1,1) NOT NULL,
    [RoleName]        NVARCHAR(50)    NOT NULL,
    [Description]     NVARCHAR(255)   NULL,
    [CreatedAt]       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleId])
);

CREATE TABLE [Users] (
    [UserId]          INT             IDENTITY(1,1) NOT NULL,
    [Username]        VARCHAR(50)     NOT NULL,
    [PasswordHash]    VARCHAR(255)    NOT NULL,
    [FullName]        NVARCHAR(100)   NOT NULL,
    [Email]           VARCHAR(100)    NULL,
    [RoleId]          INT             NOT NULL,
    [IsActive]        BIT             NOT NULL DEFAULT 1,
    [CreatedAt]       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    [LastLoginAt]     DATETIME2       NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles]([RoleId])
);

CREATE TABLE [RefreshTokens] (
    [TokenId]    INT             IDENTITY(1,1) NOT NULL,
    [UserId]     INT             NOT NULL,
    [Token]      VARCHAR(500)    NOT NULL,
    [ExpiresAt]  DATETIME2       NOT NULL,
    [CreatedAt]  DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    [IsRevoked]  BIT             NOT NULL DEFAULT 0,
    [RevokedAt]  DATETIME2       NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([TokenId]),
    CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([UserId]) ON DELETE CASCADE
);

CREATE TABLE [LogActions] (
    [ActionId]      INT             IDENTITY(1,1) NOT NULL,
    [ActionCode]    VARCHAR(50)     NOT NULL,
    [ActionName]    NVARCHAR(100)   NOT NULL,
    [Description]   NVARCHAR(255)   NULL,
    CONSTRAINT [PK_LogActions] PRIMARY KEY ([ActionId])
);

CREATE TABLE [SystemLogs] (
    [LogId]      BIGINT          IDENTITY(1,1) NOT NULL,
    [UserId]     INT             NULL,
    [ActionId]   INT             NOT NULL,
    [TableName]  NVARCHAR(100)   NULL,
    [RecordId]   INT             NULL,
    [OldValue]   NVARCHAR(MAX)   NULL,
    [NewValue]   NVARCHAR(MAX)   NULL,
    [IpAddress]  VARCHAR(50)     NULL,
    [CreatedAt]  DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_SystemLogs] PRIMARY KEY ([LogId]),
    CONSTRAINT [FK_SystemLogs_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([UserId]),
    CONSTRAINT [FK_SystemLogs_LogActions] FOREIGN KEY ([ActionId]) REFERENCES [LogActions]([ActionId])
);

/* ---------- NHÓM 2: CLINICAL ---------- */

CREATE TABLE [Departments] (
    [DepartmentId]   INT             IDENTITY(1,1) NOT NULL,
    [DepartmentName] NVARCHAR(100)   NOT NULL,
    [Description]    NVARCHAR(500)   NULL,
    [IsActive]       BIT             NOT NULL DEFAULT 1,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId])
);

CREATE TABLE [Doctors] (
    [DoctorId]       INT             IDENTITY(1,1) NOT NULL,
    [DoctorCode]     VARCHAR(10)     NOT NULL,
    [UserId]         INT             NULL,
    [DepartmentId]   INT             NOT NULL,
    [Specialty]      NVARCHAR(100)   NOT NULL,
    [LicenseNumber]  VARCHAR(50)     NULL,
    [IsActive]       BIT             NOT NULL DEFAULT 1,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([DoctorId]),
    CONSTRAINT [FK_Doctors_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([UserId]),
    CONSTRAINT [FK_Doctors_Departments] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments]([DepartmentId])
);

CREATE TABLE [Patients] (
    [PatientId]      INT             IDENTITY(1,1) NOT NULL,
    [PatientCode]    VARCHAR(10)     NOT NULL,
    [FullName]       NVARCHAR(100)   NOT NULL,
    [DateOfBirth]    DATE            NOT NULL,
    [Gender]         NVARCHAR(10)    NOT NULL,
    [IdCard]         VARCHAR(255)    NULL,
    [Phone]          VARCHAR(255)    NULL,
    [Address]        NVARCHAR(255)   NULL,
    [Allergies]      NVARCHAR(500)   NULL,
    [MedicalHistory] NVARCHAR(MAX)   NULL,
    [IsActive]       BIT             NOT NULL DEFAULT 1,
    [CreatedAt]      DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_Patients] PRIMARY KEY ([PatientId])
);

CREATE TABLE [AppointmentStatuses] (
    [StatusId]   INT            IDENTITY(1,1) NOT NULL,
    [StatusCode] VARCHAR(30)    NOT NULL,
    [StatusName] NVARCHAR(50)   NOT NULL,
    [SortOrder]  INT            NOT NULL DEFAULT 0,
    CONSTRAINT [PK_AppointmentStatuses] PRIMARY KEY ([StatusId])
);

CREATE TABLE [Appointments] (
    [AppointmentId]   INT             IDENTITY(1,1) NOT NULL,
    [PatientId]       INT             NOT NULL,
    [DoctorId]        INT             NOT NULL,
    [AppointmentDate] DATETIME        NOT NULL,
    [StatusId]        INT             NOT NULL DEFAULT 1,
    [Reason]          NVARCHAR(500)   NULL,
    [Note]            NVARCHAR(500)   NULL,
    [CreatedAt]       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_Appointments] PRIMARY KEY ([AppointmentId]),
    CONSTRAINT [FK_Appointments_Patients] FOREIGN KEY ([PatientId]) REFERENCES [Patients]([PatientId]),
    CONSTRAINT [FK_Appointments_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([DoctorId]),
    CONSTRAINT [FK_Appointments_AppointmentStatuses] FOREIGN KEY ([StatusId]) REFERENCES [AppointmentStatuses]([StatusId])
);

CREATE TABLE [MedicalRecordStatuses] (
    [StatusId]   INT            IDENTITY(1,1) NOT NULL,
    [StatusCode] VARCHAR(30)    NOT NULL,
    [StatusName] NVARCHAR(50)   NOT NULL,
    [SortOrder]  INT            NOT NULL DEFAULT 0,
    CONSTRAINT [PK_MedicalRecordStatuses] PRIMARY KEY ([StatusId])
);

CREATE TABLE [Diseases] (
    [DiseaseId]      INT             IDENTITY(1,1) NOT NULL,
    [Icd10Code]      VARCHAR(10)     NOT NULL,
    [DiseaseName]    NVARCHAR(300)   NOT NULL,
    [DiseaseNameEn]  NVARCHAR(250)   NULL,
    [Category]       NVARCHAR(250)   NULL,
    [Description]    NVARCHAR(MAX)   NULL,
    CONSTRAINT [PK_Diseases] PRIMARY KEY ([DiseaseId])
);

CREATE TABLE [MedicalRecords] (
    [RecordId]                INT             IDENTITY(1,1) NOT NULL,
    [RecordCode]              VARCHAR(20)     NOT NULL,
    [PatientId]               INT             NOT NULL,
    [DoctorId]                INT             NOT NULL,
    [UserId]                  INT             NOT NULL,
    [VisitDate]               DATE            NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    [ChiefComplaint]          NVARCHAR(500)   NOT NULL,
    [VitalSigns]              NVARCHAR(MAX)   NULL,
    [ClinicalNotes]           NVARCHAR(MAX)   NULL,
    [DiseaseId]               INT             NULL,
    [DiagnosisText]           NVARCHAR(500)   NULL,
    [TreatmentPlan]           NVARCHAR(MAX)   NULL,
    [HistoryOfPresentIllness] NVARCHAR(MAX)   NULL,
    [PhysicalExamination]     NVARCHAR(MAX)   NULL,
    [DifferentialDiagnoses]   NVARCHAR(MAX)   NULL,
    [FollowUpPlan]            NVARCHAR(MAX)   NULL,
    [StatusId]                INT             NOT NULL DEFAULT 1,
    [CreatedAt]               DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_MedicalRecords] PRIMARY KEY ([RecordId]),
    CONSTRAINT [FK_MR_Patients] FOREIGN KEY ([PatientId]) REFERENCES [Patients]([PatientId]),
    CONSTRAINT [FK_MR_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([DoctorId]),
    CONSTRAINT [FK_MR_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([UserId]),
    CONSTRAINT [FK_MR_Diseases] FOREIGN KEY ([DiseaseId]) REFERENCES [Diseases]([DiseaseId]),
    CONSTRAINT [FK_MR_Statuses] FOREIGN KEY ([StatusId]) REFERENCES [MedicalRecordStatuses]([StatusId])
);

CREATE TABLE [Symptoms] (
    [SymptomId]    INT             IDENTITY(1,1) NOT NULL,
    [SymptomName]  NVARCHAR(200)   NOT NULL,
    [SymptomCode]  VARCHAR(20)     NULL,
    [Description]  NVARCHAR(500)   NULL,
    CONSTRAINT [PK_Symptoms] PRIMARY KEY ([SymptomId])
);

CREATE TABLE [RecordSymptoms] (
    [Id]         INT             IDENTITY(1,1) NOT NULL,
    [RecordId]   INT             NOT NULL,
    [SymptomId]  INT             NOT NULL,
    [Note]       NVARCHAR(255)   NULL,
    [AddedAt]    DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_RecordSymptoms] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RS_MedicalRecords] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords]([RecordId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RS_Symptoms] FOREIGN KEY ([SymptomId]) REFERENCES [Symptoms]([SymptomId])
);

/* ---------- NHÓM 3: PRESCRIPTION ---------- */

CREATE TABLE [Medicines] (
    [MedicineId]       INT             IDENTITY(1,1) NOT NULL,
    [MedicineCode]     VARCHAR(20)     NOT NULL,
    [MedicineName]     NVARCHAR(200)   NOT NULL,
    [ActiveIngredient] NVARCHAR(200)   NULL,
    [Unit]             NVARCHAR(50)    NOT NULL,
    [Manufacturer]     NVARCHAR(200)   NULL,
    [IsActive]         BIT             NOT NULL DEFAULT 1,
    CONSTRAINT [PK_Medicines] PRIMARY KEY ([MedicineId])
);

CREATE TABLE [Prescriptions] (
    [PrescriptionId]   INT             IDENTITY(1,1) NOT NULL,
    [PrescriptionCode] VARCHAR(20)     NOT NULL,
    [RecordId]         INT             NOT NULL,
    [DoctorId]         INT             NOT NULL,
    [Notes]            NVARCHAR(MAX)   NULL,
    [CreatedAt]        DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([PrescriptionId]),
    CONSTRAINT [FK_Prescriptions_MedicalRecords] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords]([RecordId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Prescriptions_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([DoctorId])
);

CREATE TABLE [PrescriptionDetails] (
    [DetailId]       INT             IDENTITY(1,1) NOT NULL,
    [PrescriptionId] INT             NOT NULL,
    [MedicineId]     INT             NOT NULL,
    [Dosage]         NVARCHAR(100)   NOT NULL,
    [Frequency]      NVARCHAR(100)   NOT NULL,
    [Duration]       NVARCHAR(100)   NOT NULL,
    [Note]           NVARCHAR(255)   NULL,
    CONSTRAINT [PK_PrescriptionDetails] PRIMARY KEY ([DetailId]),
    CONSTRAINT [FK_PD_Prescriptions] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescriptions]([PrescriptionId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PD_Medicines] FOREIGN KEY ([MedicineId]) REFERENCES [Medicines]([MedicineId])
);

/* ---------- NHÓM 4: AI ---------- */

CREATE TABLE [AISuggestions] (
    [SuggestionId]       INT             IDENTITY(1,1) NOT NULL,
    [RecordId]           INT             NOT NULL,
    [SuggestedDiagnosis] NVARCHAR(MAX)   NOT NULL,
    [ModelVersion]       VARCHAR(50)     NOT NULL,
    [Confidence]         FLOAT           NULL,
    [CandidatesJson]     NVARCHAR(MAX)   NULL,
    [ClinicalSummary]    NVARCHAR(MAX)   NULL,
    [ProviderUsed]       VARCHAR(50)     NULL,
    [ReasoningJson]      NVARCHAR(MAX)   NULL,
    [RecommendedTests]   NVARCHAR(MAX)   NULL,
    [Warnings]           NVARCHAR(MAX)   NULL,
    [CreatedAt]          DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_AISuggestions] PRIMARY KEY ([SuggestionId]),
    CONSTRAINT [FK_AISuggestions_MedicalRecords] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords]([RecordId]) ON DELETE CASCADE
);

CREATE TABLE [AIFeedbacks] (
    [FeedbackId]      INT             IDENTITY(1,1) NOT NULL,
    [SuggestionId]    INT             NOT NULL,
    [DoctorId]        INT             NOT NULL,
    [IsAccepted]      BIT             NULL,
    [ActualDiseaseId] INT             NULL,
    [Comment]         NVARCHAR(500)   NULL,
    [FeedbackAt]      DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_AIFeedbacks] PRIMARY KEY ([FeedbackId]),
    CONSTRAINT [FK_AIFeedbacks_AISuggestions] FOREIGN KEY ([SuggestionId]) REFERENCES [AISuggestions]([SuggestionId]) ON DELETE CASCADE,
    CONSTRAINT [FK_AIFeedbacks_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([DoctorId]),
    CONSTRAINT [FK_AIFeedbacks_Diseases] FOREIGN KEY ([ActualDiseaseId]) REFERENCES [Diseases]([DiseaseId])
);

CREATE TABLE [AISettings] (
    [SettingId]    INT             IDENTITY(1,1) NOT NULL,
    [SettingKey]   NVARCHAR(100)   NOT NULL,
    [SettingValue] NVARCHAR(MAX)   NOT NULL,
    [IsEncrypted]  BIT             NOT NULL DEFAULT 0,
    [Description]  NVARCHAR(500)   NULL,
    [UpdatedAt]    DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedBy]    INT             NULL,
    CONSTRAINT [PK_AISettings] PRIMARY KEY ([SettingId]),
    CONSTRAINT [FK_AISettings_Users] FOREIGN KEY ([UpdatedBy]) REFERENCES [Users]([UserId]) ON DELETE SET NULL
);

CREATE TABLE [AIChatSessions] (
    [SessionId]     INT             IDENTITY(1,1) NOT NULL,
    [RecordId]      INT             NULL,
    [DoctorId]      INT             NOT NULL,
    [SessionTitle]  NVARCHAR(200)   NOT NULL DEFAULT N'Phiên tư vấn mới',
    [ProviderUsed]  VARCHAR(50)     NOT NULL DEFAULT 'gemini',
    [CreatedAt]     DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    [LastMessageAt] DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    [IsActive]      BIT             NOT NULL DEFAULT 1,
    CONSTRAINT [PK_AIChatSessions] PRIMARY KEY ([SessionId]),
    CONSTRAINT [FK_AICS_MedicalRecords] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords]([RecordId]) ON DELETE SET NULL,
    CONSTRAINT [FK_AICS_Doctors] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors]([DoctorId])
);

CREATE TABLE [AIChatMessages] (
    [MessageId]   INT             IDENTITY(1,1) NOT NULL,
    [SessionId]   INT             NOT NULL,
    [Role]        VARCHAR(20)     NOT NULL,
    [Content]     NVARCHAR(MAX)   NOT NULL,
    [ContextJson] NVARCHAR(MAX)   NULL,
    [CreatedAt]   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_AIChatMessages] PRIMARY KEY ([MessageId]),
    CONSTRAINT [FK_AICM_AIChatSessions] FOREIGN KEY ([SessionId]) REFERENCES [AIChatSessions]([SessionId]) ON DELETE CASCADE
);

/* ---------- UNIQUE CONSTRAINTS ---------- */
CREATE UNIQUE INDEX [UQ_Users_Username] ON [Users]([Username]);
CREATE UNIQUE INDEX [UQ_Users_Email] ON [Users]([Email]) WHERE [Email] IS NOT NULL;
CREATE UNIQUE INDEX [UQ_Patients_PatientCode] ON [Patients]([PatientCode]);
CREATE UNIQUE INDEX [UQ_Patients_IdCard] ON [Patients]([IdCard]) WHERE [IdCard] IS NOT NULL;
CREATE UNIQUE INDEX [UQ_Doctors_DoctorCode] ON [Doctors]([DoctorCode]);
CREATE UNIQUE INDEX [UQ_Doctors_UserId] ON [Doctors]([UserId]) WHERE [UserId] IS NOT NULL;
CREATE UNIQUE INDEX [UQ_Doctors_LicenseNumber] ON [Doctors]([LicenseNumber]) WHERE [LicenseNumber] IS NOT NULL;
CREATE UNIQUE INDEX [UQ_Diseases_Icd10Code] ON [Diseases]([Icd10Code]);
CREATE UNIQUE INDEX [UQ_MedicalRecords_RecordCode] ON [MedicalRecords]([RecordCode]);
CREATE UNIQUE INDEX [UQ_Symptoms_SymptomName] ON [Symptoms]([SymptomName]);
CREATE UNIQUE INDEX [UQ_Medicines_MedicineCode] ON [Medicines]([MedicineCode]);
CREATE UNIQUE INDEX [UQ_Prescriptions_PrescriptionCode] ON [Prescriptions]([PrescriptionCode]);
CREATE UNIQUE INDEX [UQ_AISettings_SettingKey] ON [AISettings]([SettingKey]);
CREATE UNIQUE INDEX [UQ_RecordSymptoms] ON [RecordSymptoms]([RecordId], [SymptomId]);
CREATE UNIQUE INDEX [UQ_PrescriptionDetails] ON [PrescriptionDetails]([PrescriptionId], [MedicineId]);
CREATE UNIQUE INDEX [UQ_AISuggestions_RecordId] ON [AISuggestions]([RecordId]);
CREATE UNIQUE INDEX [UQ_AIFeedbacks_SuggestionId] ON [AIFeedbacks]([SuggestionId]);
CREATE UNIQUE INDEX [UQ_Prescriptions_RecordId] ON [Prescriptions]([RecordId]);

/* ---------- INDEXES ---------- */
CREATE INDEX [IX_Users_RoleId] ON [Users]([RoleId]);
CREATE INDEX [IX_Doctors_DepartmentId] ON [Doctors]([DepartmentId]);
CREATE INDEX [IX_Appointments_PatientId] ON [Appointments]([PatientId]);
CREATE INDEX [IX_Appointments_DoctorId] ON [Appointments]([DoctorId]);
CREATE INDEX [IX_Appointments_AppointmentDate] ON [Appointments]([AppointmentDate]);
CREATE INDEX [IX_MedicalRecords_VisitDate] ON [MedicalRecords]([VisitDate]);
CREATE INDEX [IX_SystemLogs_CreatedAt] ON [SystemLogs]([CreatedAt]);
CREATE INDEX [IX_AIChatSessions_DoctorId] ON [AIChatSessions]([DoctorId]);
CREATE INDEX [IX_AIChatSessions_RecordId] ON [AIChatSessions]([RecordId]);
CREATE INDEX [IX_AIChatMessages_SessionId] ON [AIChatMessages]([SessionId]);
CREATE INDEX [IX_AISettings_UpdatedBy] ON [AISettings]([UpdatedBy]);
CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens]([UserId]);
