CREATE TABLE [AppointmentStatuses] (
    [StatusId] int NOT NULL IDENTITY,
    [StatusCode] varchar(30) NOT NULL,
    [StatusName] nvarchar(50) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_AppointmentStatuses] PRIMARY KEY ([StatusId])
);
GO


CREATE TABLE [Departments] (
    [DepartmentId] int NOT NULL IDENTITY,
    [DepartmentName] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId])
);
GO


CREATE TABLE [Diseases] (
    [DiseaseId] int NOT NULL IDENTITY,
    [Icd10Code] nvarchar(10) NOT NULL,
    [DiseaseName] nvarchar(300) NOT NULL,
    [DiseaseNameEn] nvarchar(250) NULL,
    [Category] nvarchar(250) NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_Diseases] PRIMARY KEY ([DiseaseId])
);
GO


CREATE TABLE [LogActions] (
    [ActionId] int NOT NULL IDENTITY,
    [ActionCode] nvarchar(50) NOT NULL,
    [ActionName] nvarchar(100) NOT NULL,
    [Description] nvarchar(255) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_LogActions] PRIMARY KEY ([ActionId])
);
GO


CREATE TABLE [MedicalRecordStatuses] (
    [StatusId] int NOT NULL IDENTITY,
    [StatusCode] nvarchar(30) NOT NULL,
    [StatusName] nvarchar(50) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_MedicalRecordStatuses] PRIMARY KEY ([StatusId])
);
GO


CREATE TABLE [Medicines] (
    [MedicineId] int NOT NULL IDENTITY,
    [MedicineCode] nvarchar(20) NOT NULL,
    [MedicineName] nvarchar(200) NOT NULL,
    [ActiveIngredient] nvarchar(200) NULL,
    [Strength] nvarchar(100) NULL,
    [DosageForm] nvarchar(100) NULL,
    [Unit] nvarchar(50) NOT NULL,
    [Manufacturer] nvarchar(200) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Medicines] PRIMARY KEY ([MedicineId])
);
GO


CREATE TABLE [Patients] (
    [PatientId] int NOT NULL IDENTITY,
    [PatientCode] varchar(10) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [DateOfBirth] date NOT NULL,
    [Gender] nvarchar(10) NOT NULL,
    [IdCard] varchar(255) NULL,
    [Phone] varchar(255) NULL,
    [Address] nvarchar(255) NULL,
    [Allergies] nvarchar(500) NULL,
    [MedicalHistory] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime NOT NULL,
    CONSTRAINT [PK_Patients] PRIMARY KEY ([PatientId])
);
GO


CREATE TABLE [Roles] (
    [RoleId] int NOT NULL IDENTITY,
    [RoleName] nvarchar(50) NOT NULL,
    [Description] nvarchar(255) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleId])
);
GO


CREATE TABLE [Symptoms] (
    [SymptomId] int NOT NULL IDENTITY,
    [SymptomName] nvarchar(200) NOT NULL,
    [SymptomCode] nvarchar(20) NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_Symptoms] PRIMARY KEY ([SymptomId])
);
GO


CREATE TABLE [SystemSettings] (
    [SettingKey] varchar(100) NOT NULL,
    [SettingValue] nvarchar(max) NULL,
    [UpdatedAt] datetime NOT NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([SettingKey])
);
GO


CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Username] varchar(50) NOT NULL,
    [PasswordHash] varchar(255) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Email] varchar(100) NULL,
    [RoleId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime NOT NULL,
    [LastLoginAt] datetime NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([RoleId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Doctors] (
    [DoctorId] int NOT NULL IDENTITY,
    [DoctorCode] varchar(10) NOT NULL,
    [UserId] int NULL,
    [DepartmentId] int NOT NULL,
    [Specialty] nvarchar(100) NOT NULL,
    [LicenseNumber] varchar(50) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([DoctorId]),
    CONSTRAINT [FK_Doctors_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([DepartmentId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Doctors_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [RefreshTokens] (
    [TokenId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Token] nvarchar(500) NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsRevoked] bit NOT NULL,
    [RevokedAt] datetime2 NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([TokenId]),
    CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO


CREATE TABLE [SystemLogs] (
    [LogId] bigint NOT NULL IDENTITY,
    [UserId] int NULL,
    [ActionId] int NOT NULL,
    [TableName] nvarchar(100) NULL,
    [RecordId] int NULL,
    [OldValue] nvarchar(max) NULL,
    [NewValue] nvarchar(max) NULL,
    [IpAddress] varchar(50) NULL,
    [CreatedAt] datetime NOT NULL,
    CONSTRAINT [PK_SystemLogs] PRIMARY KEY ([LogId]),
    CONSTRAINT [FK_SystemLogs_LogActions_ActionId] FOREIGN KEY ([ActionId]) REFERENCES [LogActions] ([ActionId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SystemLogs_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Appointments] (
    [AppointmentId] int NOT NULL IDENTITY,
    [PatientId] int NOT NULL,
    [DoctorId] int NOT NULL,
    [StatusId] int NOT NULL,
    [AppointmentDate] datetime NOT NULL,
    [Reason] nvarchar(500) NULL,
    [Note] nvarchar(500) NULL,
    [CreatedAt] datetime NOT NULL,
    CONSTRAINT [PK_Appointments] PRIMARY KEY ([AppointmentId]),
    CONSTRAINT [FK_Appointments_AppointmentStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [AppointmentStatuses] ([StatusId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Appointments_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([DoctorId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Appointments_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([PatientId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [MedicalRecords] (
    [RecordId] int NOT NULL IDENTITY,
    [RecordCode] nvarchar(20) NOT NULL,
    [PatientId] int NOT NULL,
    [DoctorId] int NOT NULL,
    [UserId] int NOT NULL,
    [VisitDate] datetime2 NOT NULL,
    [ChiefComplaint] nvarchar(500) NOT NULL,
    [VitalSigns] nvarchar(max) NULL,
    [ClinicalNotes] nvarchar(max) NULL,
    [DiseaseId] int NULL,
    [DiagnosisText] nvarchar(500) NULL,
    [TreatmentPlan] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_MedicalRecords] PRIMARY KEY ([RecordId]),
    CONSTRAINT [FK_MedicalRecords_Diseases_DiseaseId] FOREIGN KEY ([DiseaseId]) REFERENCES [Diseases] ([DiseaseId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MedicalRecords_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([DoctorId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MedicalRecords_MedicalRecordStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [MedicalRecordStatuses] ([StatusId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MedicalRecords_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([PatientId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MedicalRecords_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [AISuggestions] (
    [SuggestionId] int NOT NULL IDENTITY,
    [RecordId] int NOT NULL,
    [SuggestedDiagnosis] nvarchar(max) NOT NULL,
    [ModelVersion] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AISuggestions] PRIMARY KEY ([SuggestionId]),
    CONSTRAINT [FK_AISuggestions_MedicalRecords_RecordId] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords] ([RecordId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Prescriptions] (
    [PrescriptionId] int NOT NULL IDENTITY,
    [PrescriptionCode] nvarchar(20) NOT NULL,
    [RecordId] int NOT NULL,
    [DoctorId] int NOT NULL,
    [FacilityName] nvarchar(200) NOT NULL,
    [FacilityAddress] nvarchar(255) NOT NULL,
    [PrescriberName] nvarchar(100) NOT NULL,
    [PrescriberLicenseNumber] nvarchar(50) NULL,
    [PatientName] nvarchar(100) NOT NULL,
    [PatientDateOfBirth] datetime2 NOT NULL,
    [PatientGender] nvarchar(10) NOT NULL,
    [PatientAddress] nvarchar(255) NULL,
    [Notes] nvarchar(max) NULL,
    [SignatureStatus] nvarchar(30) NOT NULL,
    [PrescriptionStatus] nvarchar(30) NOT NULL,
    [SignatureAlgorithm] nvarchar(100) NULL,
    [DigitalSignature] nvarchar(500) NULL,
    [SignedAt] datetime2 NULL,
    [IssuedAt] datetime2 NULL,
    [NationalPrescriptionCode] nvarchar(50) NULL,
    [NationalSyncStatus] nvarchar(30) NULL,
    [NationalSyncedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([PrescriptionId]),
    CONSTRAINT [FK_Prescriptions_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([DoctorId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Prescriptions_MedicalRecords_RecordId] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords] ([RecordId]) ON DELETE CASCADE
);
GO


CREATE TABLE [RecordSymptoms] (
    [Id] int NOT NULL IDENTITY,
    [RecordId] int NOT NULL,
    [SymptomId] int NOT NULL,
    [Note] nvarchar(255) NULL,
    [AddedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_RecordSymptoms] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RecordSymptoms_MedicalRecords_RecordId] FOREIGN KEY ([RecordId]) REFERENCES [MedicalRecords] ([RecordId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RecordSymptoms_Symptoms_SymptomId] FOREIGN KEY ([SymptomId]) REFERENCES [Symptoms] ([SymptomId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [AIFeedbacks] (
    [FeedbackId] int NOT NULL IDENTITY,
    [SuggestionId] int NOT NULL,
    [DoctorId] int NOT NULL,
    [IsAccepted] bit NULL,
    [ActualDiseaseId] int NULL,
    [Comment] nvarchar(500) NULL,
    [FeedbackAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AIFeedbacks] PRIMARY KEY ([FeedbackId]),
    CONSTRAINT [FK_AIFeedbacks_AISuggestions_SuggestionId] FOREIGN KEY ([SuggestionId]) REFERENCES [AISuggestions] ([SuggestionId]) ON DELETE CASCADE,
    CONSTRAINT [FK_AIFeedbacks_Diseases_ActualDiseaseId] FOREIGN KEY ([ActualDiseaseId]) REFERENCES [Diseases] ([DiseaseId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AIFeedbacks_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([DoctorId]) ON DELETE NO ACTION
);
GO


CREATE TABLE [PrescriptionDetails] (
    [DetailId] int NOT NULL IDENTITY,
    [PrescriptionId] int NOT NULL,
    [MedicineId] int NOT NULL,
    [Quantity] int NOT NULL,
    [MedicineNameSnapshot] nvarchar(200) NOT NULL,
    [ActiveIngredientSnapshot] nvarchar(200) NULL,
    [StrengthSnapshot] nvarchar(100) NULL,
    [DosageFormSnapshot] nvarchar(100) NULL,
    [UnitSnapshot] nvarchar(50) NOT NULL,
    [Dosage] nvarchar(100) NOT NULL,
    [Frequency] nvarchar(100) NOT NULL,
    [Duration] nvarchar(100) NOT NULL,
    [Note] nvarchar(255) NULL,
    CONSTRAINT [PK_PrescriptionDetails] PRIMARY KEY ([DetailId]),
    CONSTRAINT [FK_PrescriptionDetails_Medicines_MedicineId] FOREIGN KEY ([MedicineId]) REFERENCES [Medicines] ([MedicineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PrescriptionDetails_Prescriptions_PrescriptionId] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescriptions] ([PrescriptionId]) ON DELETE CASCADE
);
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StatusId', N'SortOrder', N'StatusCode', N'StatusName') AND [object_id] = OBJECT_ID(N'[AppointmentStatuses]'))
    SET IDENTITY_INSERT [AppointmentStatuses] ON;
INSERT INTO [AppointmentStatuses] ([StatusId], [SortOrder], [StatusCode], [StatusName])
VALUES (1, 1, 'PENDING', N'Cho xac nhan'),
(2, 2, 'CONFIRMED', N'Da xac nhan'),
(3, 3, 'COMPLETED', N'Hoan thanh'),
(4, 4, 'CANCELLED', N'Da huy'),
(5, 5, 'NO_SHOW', N'Khong den');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StatusId', N'SortOrder', N'StatusCode', N'StatusName') AND [object_id] = OBJECT_ID(N'[AppointmentStatuses]'))
    SET IDENTITY_INSERT [AppointmentStatuses] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DepartmentId', N'DepartmentName', N'Description', N'IsActive') AND [object_id] = OBJECT_ID(N'[Departments]'))
    SET IDENTITY_INSERT [Departments] ON;
INSERT INTO [Departments] ([DepartmentId], [DepartmentName], [Description], [IsActive])
VALUES (1, N'Khoa Noi', N'Theo doi benh man tinh, noi tong quat va dieu tri noi khoa', CAST(1 AS bit)),
(2, N'Khoa Ngoai', N'Kham ngoai tong quat, vet thuong phan mem va theo doi sau thu thuat', CAST(1 AS bit)),
(3, N'Khoa Nhi', N'Cham soc tre em, sot siu viem hong va benh ly ho hap nhi', CAST(1 AS bit)),
(4, N'Khoa Tim mach', N'Tang huyet ap, roi loan nhip va theo doi benh mach vanh', CAST(1 AS bit)),
(5, N'Khoa Than kinh', N'Dau dau, chong mat, te yeu chi va cac benh ly than kinh noi khoa', CAST(1 AS bit));
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DepartmentId', N'DepartmentName', N'Description', N'IsActive') AND [object_id] = OBJECT_ID(N'[Departments]'))
    SET IDENTITY_INSERT [Departments] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DiseaseId', N'Category', N'Description', N'DiseaseName', N'DiseaseNameEn', N'Icd10Code') AND [object_id] = OBJECT_ID(N'[Diseases]'))
    SET IDENTITY_INSERT [Diseases] ON;
INSERT INTO [Diseases] ([DiseaseId], [Category], [Description], [DiseaseName], [DiseaseNameEn], [Icd10Code])
VALUES (1, N'Ho hap', N'Thuong gap khi thay doi thoi tiet, co sot nhe, ho va dau hong.', N'Nhiem trung duong ho hap tren', N'Upper respiratory tract infection', N'J06.9'),
(2, N'Tim mach', N'Can theo doi huyet ap tai nha va tuan thu thuoc deu.', N'Tang huyet ap nguyen phat', N'Essential hypertension', N'I10'),
(3, N'Noi tiet', N'Can kiem soat duong huyet, che do an va van dong.', N'Dai thao duong type 2', N'Type 2 diabetes mellitus', N'E11.9'),
(4, N'Tieu hoa', N'Hay tai phat khi bo bua, an cay nong hoac su dung ca phe.', N'Viem da day', N'Gastritis', N'K29.7'),
(5, N'Ho hap', N'Can theo doi sat ho, sot, SpO2 va dap ung khang sinh.', N'Viem phoi', N'Pneumonia', N'J18.9'),
(6, N'Than kinh', N'Thuong khoi phat khi thieu ngu, cang thang hoac bo bua.', N'Dau nua dau', N'Migraine', N'G43.9'),
(7, N'Da lieu', N'Can duong am da, tranh xa phong co mui manh va tac nhan kich ung.', N'Viem da co dia', N'Atopic dermatitis', N'L20.9'),
(8, N'Co xuong khop', N'Phu hop dieu tri bao ton, kiem soat can nang va tap phuc hoi.', N'Thoai hoa khop goi', N'Knee osteoarthritis', N'M17.9'),
(9, N'Tieu hoa', N'De gay mat nuoc, can bu dien giai som.', N'Viem da day ruot cap', N'Acute gastroenteritis', N'A09'),
(10, N'Tiet nieu', N'Can uong nhieu nuoc, dieu tri du khang sinh va tai kham neu tai phat.', N'Nhiem trung tiet nieu', N'Urinary tract infection', N'N39.0');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DiseaseId', N'Category', N'Description', N'DiseaseName', N'DiseaseNameEn', N'Icd10Code') AND [object_id] = OBJECT_ID(N'[Diseases]'))
    SET IDENTITY_INSERT [Diseases] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ActionId', N'ActionCode', N'ActionName', N'CreatedAt', N'Description') AND [object_id] = OBJECT_ID(N'[LogActions]'))
    SET IDENTITY_INSERT [LogActions] ON;
INSERT INTO [LogActions] ([ActionId], [ActionCode], [ActionName], [CreatedAt], [Description])
VALUES (1, N'LOGIN', N'Dang nhap', '2026-01-05T01:30:00.0000000Z', N'Ghi nhan phien dang nhap vao he thong'),
(2, N'CREATE', N'Tao moi', '2026-01-05T01:33:00.0000000Z', N'Tao moi benh nhan, lich hen hoac benh an'),
(3, N'UPDATE', N'Cap nhat', '2026-01-05T01:36:00.0000000Z', N'Cap nhat thong tin nghiep vu hoac du lieu benh an'),
(4, N'DELETE', N'Xoa', '2026-01-05T01:39:00.0000000Z', N'Xoa mem hoac vo hieu hoa du lieu'),
(5, N'BACKUP', N'Sao luu', '2026-01-05T01:42:00.0000000Z', N'Sao luu du lieu he thong dinh ky'),
(6, N'RESTORE', N'Khoi phuc', '2026-01-05T01:45:00.0000000Z', N'Khoi phuc du lieu tu ban sao luu');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ActionId', N'ActionCode', N'ActionName', N'CreatedAt', N'Description') AND [object_id] = OBJECT_ID(N'[LogActions]'))
    SET IDENTITY_INSERT [LogActions] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StatusId', N'SortOrder', N'StatusCode', N'StatusName') AND [object_id] = OBJECT_ID(N'[MedicalRecordStatuses]'))
    SET IDENTITY_INSERT [MedicalRecordStatuses] ON;
INSERT INTO [MedicalRecordStatuses] ([StatusId], [SortOrder], [StatusCode], [StatusName])
VALUES (1, 1, N'DRAFT', N'Nhap'),
(2, 2, N'IN_PROGRESS', N'Dang kham'),
(3, 3, N'COMPLETED', N'Hoan thanh'),
(4, 4, N'ARCHIVED', N'Luu tru');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StatusId', N'SortOrder', N'StatusCode', N'StatusName') AND [object_id] = OBJECT_ID(N'[MedicalRecordStatuses]'))
    SET IDENTITY_INSERT [MedicalRecordStatuses] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MedicineId', N'ActiveIngredient', N'DosageForm', N'IsActive', N'Manufacturer', N'MedicineCode', N'MedicineName', N'Strength', N'Unit') AND [object_id] = OBJECT_ID(N'[Medicines]'))
    SET IDENTITY_INSERT [Medicines] ON;
INSERT INTO [Medicines] ([MedicineId], [ActiveIngredient], [DosageForm], [IsActive], [Manufacturer], [MedicineCode], [MedicineName], [Strength], [Unit])
VALUES (1, N'Paracetamol', N'Vien nen', CAST(1 AS bit), N'DHG Pharma', N'MED001', N'Paracetamol', N'500 mg', N'viên'),
(2, N'Amoxicillin', N'Vien nang cung', CAST(1 AS bit), N'Imexpharm', N'MED002', N'Amoxicillin', N'500 mg', N'viên'),
(3, N'Losartan potassium', N'Vien nen bao phim', CAST(1 AS bit), N'Pymepharco', N'MED003', N'Losartan', N'50 mg', N'viên'),
(4, N'Metformin hydrochloride', N'Vien nen', CAST(1 AS bit), N'Domesco', N'MED004', N'Metformin', N'500 mg', N'viên'),
(5, N'Omeprazole', N'Vien nang', CAST(1 AS bit), N'Traphaco', N'MED005', N'Omeprazole', N'20 mg', N'viên'),
(6, N'Salbutamol', N'Thuoc hit khi dung', CAST(1 AS bit), N'GSK', N'MED006', N'Salbutamol', N'100 mcg/lieu', N'bình'),
(7, N'Cefuroxime', N'Vien nen', CAST(1 AS bit), N'SaviPharm', N'MED007', N'Cefuroxime', N'500 mg', N'viên'),
(8, N'Loratadine', N'Vien nen', CAST(1 AS bit), N'STADA', N'MED008', N'Loratadine', N'10 mg', N'viên'),
(9, N'Dien giai oresol', N'Bot pha uong', CAST(1 AS bit), N'OPV', N'MED009', N'Oresol', N'27.9 g', N'gói'),
(10, N'Meloxicam', N'Vien nen', CAST(1 AS bit), N'Mekophar', N'MED010', N'Meloxicam', N'7.5 mg', N'viên'),
(11, N'Atorvastatin', N'Vien nen bao phim', CAST(1 AS bit), N'Boston Pharma', N'MED011', N'Atorvastatin', N'20 mg', N'viên'),
(12, N'Nitrofurantoin', N'Vien nang', CAST(1 AS bit), N'Vidipha', N'MED012', N'Nitrofurantoin', N'100 mg', N'viên'),
(13, N'Amlodipine', N'Vien nen', CAST(1 AS bit), N'Hataphar', N'MED013', N'Amlodipine', N'5 mg', N'viên'),
(14, N'Perindopril arginine', N'Vien nen', CAST(1 AS bit), N'Servier', N'MED014', N'Perindopril', N'5 mg', N'viên'),
(15, N'Bisoprolol fumarate', N'Vien nen bao phim', CAST(1 AS bit), N'Hasan', N'MED015', N'Bisoprolol', N'5 mg', N'viên'),
(16, N'Clopidogrel', N'Vien nen bao phim', CAST(1 AS bit), N'Stellapharm', N'MED016', N'Clopidogrel', N'75 mg', N'viên'),
(17, N'Acetylsalicylic acid', N'Vien nen bao tan ruot', CAST(1 AS bit), N'Bayer', N'MED017', N'Aspirin', N'81 mg', N'viên'),
(18, N'Furosemide', N'Vien nen', CAST(1 AS bit), N'Mekophar', N'MED018', N'Furosemide', N'40 mg', N'viên'),
(19, N'Spironolactone', N'Vien nen', CAST(1 AS bit), N'Sanofi', N'MED019', N'Spironolactone', N'25 mg', N'viên'),
(20, N'Insulin glargine', N'But tiem', CAST(1 AS bit), N'Sanofi', N'MED020', N'Insulin glargine', N'100 IU/ml', N'bút'),
(21, N'Gliclazide', N'Vien phong thich keo dai', CAST(1 AS bit), N'Servier', N'MED021', N'Gliclazide MR', N'30 mg', N'viên'),
(22, N'Pantoprazole', N'Vien nen bao tan ruot', CAST(1 AS bit), N'Meyer-BPC', N'MED022', N'Pantoprazole', N'40 mg', N'viên'),
(23, N'Sucralfate', N'Hon dich uong', CAST(1 AS bit), N'United Pharma', N'MED023', N'Sucralfate', N'1 g', N'gói'),
(24, N'Domperidone', N'Vien nen', CAST(1 AS bit), N'OPV', N'MED024', N'Domperidone', N'10 mg', N'viên'),
(25, N'Zinc sulfate', N'Vien nen', CAST(1 AS bit), N'Nam Ha Pharma', N'MED025', N'Zinc sulfate', N'20 mg', N'viên'),
(26, N'Azithromycin', N'Vien nen bao phim', CAST(1 AS bit), N'Domesco', N'MED026', N'Azithromycin', N'500 mg', N'viên'),
(27, N'Levofloxacin', N'Vien nen bao phim', CAST(1 AS bit), N'CPC1', N'MED027', N'Levofloxacin', N'500 mg', N'viên'),
(28, N'Cefixime', N'Vien nang', CAST(1 AS bit), N'TV Pharm', N'MED028', N'Cefixime', N'200 mg', N'viên'),
(29, N'Acetylcysteine', N'Bot pha uong', CAST(1 AS bit), N'DHG Pharma', N'MED029', N'Acetylcysteine', N'200 mg', N'gói'),
(30, N'Dextromethorphan hydrobromide', N'Siro', CAST(1 AS bit), N'OPV', N'MED030', N'Dextromethorphan', N'15 mg/5 ml', N'chai'),
(31, N'Cetirizine', N'Vien nen bao phim', CAST(1 AS bit), N'US Pharma USA', N'MED031', N'Cetirizine', N'10 mg', N'viên'),
(32, N'Chlorpheniramine maleate', N'Vien nen', CAST(1 AS bit), N'Mekophar', N'MED032', N'Chlorpheniramine', N'4 mg', N'viên'),
(33, N'Methylprednisolone', N'Vien nen', CAST(1 AS bit), N'Pfizer', N'MED033', N'Methylprednisolone', N'16 mg', N'viên'),
(34, N'Hydrocortisone', N'Kem boi da', CAST(1 AS bit), N'Mekophar', N'MED034', N'Hydrocortisone', N'1%', N'tuýp'),
(35, N'Clotrimazole', N'Kem boi da', CAST(1 AS bit), N'Bayer', N'MED035', N'Clotrimazole', N'1%', N'tuýp'),
(36, N'Calamine', N'Dung dich boi da', CAST(1 AS bit), N'Rohto', N'MED036', N'Calamine lotion', N'100 ml', N'chai'),
(37, N'Diclofenac diethylamine', N'Gel boi ngoai da', CAST(1 AS bit), N'Novartis', N'MED037', N'Diclofenac gel', N'1%', N'tuýp'),
(38, N'Eperisone hydrochloride', N'Vien nen bao phim', CAST(1 AS bit), N'Abbott', N'MED038', N'Eperisone', N'50 mg', N'viên'),
(39, N'Calcium carbonate + Vitamin D3', N'Vien nhai', CAST(1 AS bit), N'Sanofi', N'MED039', N'Calcium D3', N'500 mg + 200 IU', N'viên'),
(40, N'Ferrous fumarate + Folic acid', N'Vien nang', CAST(1 AS bit), N'Phil Inter Pharma', N'MED040', N'Sat + Acid folic', N'305 mg + 1 mg', N'viên'),
(41, N'Vitamin B1 + B6 + B12', N'Vien nen', CAST(1 AS bit), N'Mekophar', N'MED041', N'Vitamin B complex', N'100 mg + 200 mg + 200 mcg', N'viên'),
(42, N'Sodium chloride', N'Dung dich tiem truyen', CAST(1 AS bit), N'B.Braun', N'MED042', N'Natri clorid', N'0.9%', N'chai');
INSERT INTO [Medicines] ([MedicineId], [ActiveIngredient], [DosageForm], [IsActive], [Manufacturer], [MedicineCode], [MedicineName], [Strength], [Unit])
VALUES (43, N'Ceftriaxone', N'Bot pha tiem', CAST(1 AS bit), N'Bidiphar', N'MED043', N'Ceftriaxone', N'1 g', N'lọ'),
(44, N'Gentamicin', N'Dung dich tiem', CAST(1 AS bit), N'Mekophar', N'MED044', N'Gentamicin', N'80 mg/2 ml', N'ống'),
(45, N'Metronidazole', N'Vien nen bao phim', CAST(1 AS bit), N'Imexpharm', N'MED045', N'Metronidazole', N'250 mg', N'viên'),
(46, N'Mebendazole', N'Vien nhai', CAST(1 AS bit), N'Mebiphar', N'MED046', N'Mebendazole', N'500 mg', N'viên'),
(47, N'Loperamide hydrochloride', N'Vien nang', CAST(1 AS bit), N'Boston Pharma', N'MED047', N'Loperamide', N'2 mg', N'viên'),
(48, N'Lactulose', N'Siro', CAST(1 AS bit), N'Fresenius Kabi', N'MED048', N'Lactulose', N'10 g/15 ml', N'chai'),
(49, N'Budesonide', N'Thuoc hit', CAST(1 AS bit), N'AstraZeneca', N'MED049', N'Budesonide', N'200 mcg/lieu', N'bình'),
(50, N'Sodium chloride', N'Dung dich nho mui', CAST(1 AS bit), N'Vinh Phuc Pharma', N'MED050', N'Nuoc muoi sinh ly', N'0.9%', N'chai');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MedicineId', N'ActiveIngredient', N'DosageForm', N'IsActive', N'Manufacturer', N'MedicineCode', N'MedicineName', N'Strength', N'Unit') AND [object_id] = OBJECT_ID(N'[Medicines]'))
    SET IDENTITY_INSERT [Medicines] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PatientId', N'Address', N'Allergies', N'CreatedAt', N'DateOfBirth', N'FullName', N'Gender', N'IdCard', N'IsActive', N'MedicalHistory', N'PatientCode', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
    SET IDENTITY_INSERT [Patients] ON;
INSERT INTO [Patients] ([PatientId], [Address], [Allergies], [CreatedAt], [DateOfBirth], [FullName], [Gender], [IdCard], [IsActive], [MedicalHistory], [PatientCode], [Phone])
VALUES (1, N'45 Nguyen Du, Ben Nghe, Quan 1, TP.HCM', N'Di ung penicillin', '2026-02-01T01:00:00.000', '1988-02-12', N'Nguyen Thi Lan Anh', N'Female', 'm5yETdhDlohnjNlCL//Ihg==', CAST(1 AS bit), N'Tang huyet ap 5 nam, da uong thuoc deu', 'BN20260001', 'e+iWQ7T8jhD1tJN1o3avdw=='),
(2, N'188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM', NULL, '2026-02-02T01:00:00.000', '1975-11-03', N'Le Van Binh', N'Male', 'e4mOuXWbfLcZYQtfxF/ZAA==', CAST(1 AS bit), N'Dai thao duong type 2, HbA1c dao dong', 'BN20260002', 'dPYnmank0KRctZRQ2J6iGw=='),
(3, N'22 Quang Trung, Phuong 10, Go Vap, TP.HCM', N'Di ung hai san', '2026-02-03T01:00:00.000', '1996-07-24', N'Tran Hoai Thu', N'Female', 'L7/qUZ8eb71u+FfGyy8vjg==', CAST(1 AS bit), N'Viem mui di ung moi khi doi mua', 'BN20260003', 'DxFwJkJEKS52BIGJq6YaEQ=='),
(4, N'91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM', NULL, '2026-02-04T01:00:00.000', '1982-09-18', N'Pham Quoc Dat', N'Male', '79YYxTohjJPejI55Kj/9/g==', CAST(1 AS bit), N'Hut thuoc 10 nam, da giam con 5 dieu moi ngay', 'BN20260004', 'I+aVX94pYQNDjMpml1AIAw=='),
(5, N'12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM', N'Di ung bui', '2026-02-05T01:00:00.000', '2001-01-09', N'Vo My Duyen', N'Female', 'R2/+4q6FIDxT3/PHKb24tA==', CAST(1 AS bit), N'Hen phe quan tu nho, mang theo binh xit khi can', 'BN20260005', '9rg+xHlWZGSd9vEWSy48Uw=='),
(6, N'7 Luong The Vinh, Son Ky, Tan Phu, TP.HCM', NULL, '2026-02-06T01:00:00.000', '2010-05-21', N'Hoang Gia Huy', N'Male', 'xDurdz77gxQircDf8Vd5ZA==', CAST(1 AS bit), N'Kham nhi dinh ky, the trang tot', 'BN20260006', 'aK6ONaw3+5SBupwvi82SWQ=='),
(7, N'63 Hoa Lan, Phuong 2, Phu Nhuan, TP.HCM', N'Di ung my pham co mui', '2026-02-07T01:00:00.000', '1992-12-30', N'Bui Khanh Linh', N'Female', 'sSJ6PM9amSudhcr1PAz09Q==', CAST(1 AS bit), N'Viem da co dia tai phat vung co va cang tay', 'BN20260007', '57rWdD1M4LnIJGzK0kAdKQ=='),
(8, N'118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM', NULL, '2026-02-08T01:00:00.000', '1968-04-16', N'Dang Tuan Kiet', N'Male', 'wJRGZUaI/zs3uEWrdCuQWQ==', CAST(1 AS bit), N'Thoai hoa khop goi hai ben, di lai cham', 'BN20260008', 'FuLS2N/50KTY+79urDVNOA=='),
(9, N'5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM', NULL, '2026-02-09T01:00:00.000', '1985-08-08', N'Phan Nhu Quynh', N'Female', 'M4rdDtC9oegBIKNwhHrxzw==', CAST(1 AS bit), N'Da cat tui mat nam 2023', 'BN20260009', 'Ml2/dJPLDEGY9cRjd3TaFQ=='),
(10, N'240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM', NULL, '2026-02-10T01:00:00.000', '1999-03-14', N'Do Minh Khoa', N'Male', 'Jche5FjRLv7QFLN9GMEnJw==', CAST(1 AS bit), N'Dau da day tai phat khi thuc khuya', 'BN20260010', '8RgY0RyYd3v1tShvnM5Ihw=='),
(11, N'31 To Hien Thanh, Hiep Phu, Thu Duc, TP.HCM', NULL, '2026-02-11T01:00:00.000', '1979-06-02', N'Nguyen Bao Tram', N'Female', 'rBe3EuJ8qHMcB/QjnL1VuA==', CAST(1 AS bit), N'Roi loan lipid mau, tung bo thuoc 1 thang', 'BN20260011', 'atC0aWHKBKaOdz8Uw7rHmw=='),
(12, N'66 Cao Thang, Phuong 4, Quan 10, TP.HCM', NULL, '2026-02-12T01:00:00.000', '1987-10-27', N'Le Anh Quan', N'Male', 'Autcp6puadrnxFN2KaWHUQ==', CAST(1 AS bit), N'Migraine 3 nam, tang khi cang thang', 'BN20260012', 'wmRpbTJJF2DUhP0R0xSBPA=='),
(13, N'81 Tran Hung Dao, Phuong 2, Quan 5, TP.HCM', N'Di ung tom cua', '2026-02-13T01:00:00.000', '2016-02-19', N'Tran Gia Han', N'Female', '4wTqIwUPVYUS3QIpe25wSA==', CAST(1 AS bit), N'Tre de viem hong khi hoc ca ngay trong phong lanh', 'BN20260013', 'QwXb1EC9PWfUWiAAntIt7g=='),
(14, N'142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM', NULL, '2026-02-14T01:00:00.000', '1959-01-11', N'Pham Huu Nhan', N'Male', 'JXFTckMX7zkaNUDyUGLWNw==', CAST(1 AS bit), N'Tang huyet ap, benh mach vanh da dat stent nam 2022', 'BN20260014', 'GVpUgpFSDwmotpJkpafeyQ=='),
(15, N'19 Dao Su Tich, Phuoc Kien, Nha Be, TP.HCM', NULL, '2026-02-15T01:00:00.000', '1994-04-05', N'Vu Ngoc Mai', N'Female', '0J101ubgZg6hnyksKkFi3g==', CAST(1 AS bit), N'Thieu mau thieu sat sau sinh, hay met khi mat ngu', 'BN20260015', '5LnKT6RGqITVnpBpuTlKPg=='),
(16, N'88 Le Loi, Thi Tran Hoc Mon, TP.HCM', NULL, '2026-02-16T01:00:00.000', '2004-09-09', N'Huynh Duc Thinh', N'Male', 'ijIay/fpbGs2FOgolGvllQ==', CAST(1 AS bit), N'Viem mui xoang man, hay nghet mui ve dem', 'BN20260016', 'zEYkNnDA0ExdQk1fzCgvQQ=='),
(17, N'205 Au Co, Phuong 9, Tan Binh, TP.HCM', NULL, '2026-02-17T01:00:00.000', '1972-07-01', N'Nguyen Thu Phuong', N'Female', 'Zfm7cuBQmoSGKyl4m/UNmg==', CAST(1 AS bit), N'Dai thao duong type 2, tung bo bua sang nhieu', 'BN20260017', 'LJFBDZ/+WwrQZXn4Y3qD+A=='),
(18, N'47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM', NULL, '2026-02-18T01:00:00.000', '1980-12-12', N'Mai Thanh Son', N'Male', 'ewGpPYY+2fFLbzO3KkPvuw==', CAST(1 AS bit), N'Gan nhiem mo va tang men gan nhe', 'BN20260018', 's3ENk9Xq7c9AxbjSlE9+gw=='),
(19, N'73 Vinh Khanh, Phuong 8, Quan 4, TP.HCM', N'Di ung sua bo', '2026-02-19T01:00:00.000', '1990-05-15', N'Cao Bao Chau', N'Female', 'hMjet0EDGYGZS08Xj1dKCA==', CAST(1 AS bit), N'Hoi chung ruot kich thich, de dau bung khi stress', 'BN20260019', 'jOqr4T9O20a9gsEIWI0qhg=='),
(20, N'14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM', NULL, '2026-02-20T01:00:00.000', '2013-11-28', N'Lam Gia Bao', N'Male', 'PpxtwrHGDOVrWlIzcDEkwQ==', CAST(1 AS bit), N'Tien su viem phoi nam 2025, can theo doi ho hap', 'BN20260020', 'gMtlTdmQ8nl4VPZ8Prdi1A==');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PatientId', N'Address', N'Allergies', N'CreatedAt', N'DateOfBirth', N'FullName', N'Gender', N'IdCard', N'IsActive', N'MedicalHistory', N'PatientCode', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
    SET IDENTITY_INSERT [Patients] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'CreatedAt', N'Description', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([RoleId], [CreatedAt], [Description], [RoleName])
VALUES (1, '2026-01-05T01:00:00.0000000Z', N'Quan tri van hanh toan bo he thong EMR', N'Admin'),
(2, '2026-01-05T01:05:00.0000000Z', N'Bac si tham kham, lap benh an va ke don', N'Doctor'),
(3, '2026-01-05T01:10:00.0000000Z', N'Nhan vien tiep don, tao lich hen va ho so tiep nhan', N'Receptionist');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'CreatedAt', N'Description', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SymptomId', N'Description', N'SymptomCode', N'SymptomName') AND [object_id] = OBJECT_ID(N'[Symptoms]'))
    SET IDENTITY_INSERT [Symptoms] ON;
INSERT INTO [Symptoms] ([SymptomId], [Description], [SymptomCode], [SymptomName])
VALUES (1, N'Than nhiet tang, co the kem met moi va on lanh.', N'SYM001', N'Sot'),
(2, N'Ho khan hoac ho co dom keo dai.', N'SYM002', N'Ho'),
(3, N'Cam giac thieu hoi, tho nhanh hoac tho gang suc.', N'SYM003', N'Kho tho'),
(4, N'Dau tuc nguc, co the lan vai trai hoac lung.', N'SYM004', N'Dau nguc'),
(5, N'Dau am i hoac giat tung con vung dau.', N'SYM005', N'Dau dau'),
(6, N'Hoa mat, quay cuong, de mat thang bang.', N'SYM006', N'Chong mat'),
(7, N'Dau vung thuong vi, quanh ron hoac ha vi.', N'SYM007', N'Dau bung'),
(8, N'Co cam giac non nao hoac non thuc su.', N'SYM008', N'Buon non'),
(9, N'Di ngoai phan long nhieu lan trong ngay.', N'SYM009', N'Tieu chay'),
(10, N'Dau khi van dong, cung khop vao buoi sang.', N'SYM010', N'Dau khop'),
(11, N'Noi san do, ngua hoac kich ung tren da.', N'SYM011', N'Phat ban'),
(12, N'Ngu khong sau, thuc giac nhieu lan trong dem.', N'SYM012', N'Kho ngu'),
(13, N'Rat hong, dau tang khi nuot hoac noi.', N'SYM013', N'Dau hong'),
(14, N'Chay nuoc mui hoac nghet mui keo dai.', N'SYM014', N'So mui'),
(15, N'Cam giac ue oai, giam suc lam viec va sinh hoat.', N'SYM015', N'Met moi'),
(16, N'Khat nhieu hon binh thuong, phai uong nuoc lien tuc.', N'SYM016', N'Khat nuoc'),
(17, N'Di tieu nhieu lan trong ngay hoac ve dem.', N'SYM017', N'Tieu nhieu lan'),
(18, N'Dau rat hoac kho chiu khi di tieu.', N'SYM018', N'Tieu buot'),
(19, N'Sung ne vung cang chan hoac co chan.', N'SYM019', N'Phu chan'),
(20, N'Nong rat sau xuong uc, tang sau an hoac khi nam.', N'SYM020', N'O nong'),
(21, N'Ngua dai dang hoac tung con tren da.', N'SYM021', N'Ngua da'),
(22, N'Dau nhuc co toan than hoac khu tru.', N'SYM022', N'Dau moi co'),
(23, N'An kem, khong thay ngon mieng.', N'SYM023', N'Chan an'),
(24, N'Cam giac lanh run, ret du nhiet do moi truong binh thuong.', N'SYM024', N'On lanh'),
(25, N'Tho ra co tieng rit hoac ran ngay.', N'SYM025', N'Kho khe');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SymptomId', N'Description', N'SymptomCode', N'SymptomName') AND [object_id] = OBJECT_ID(N'[Symptoms]'))
    SET IDENTITY_INSERT [Symptoms] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'LogId', N'ActionId', N'CreatedAt', N'IpAddress', N'NewValue', N'OldValue', N'RecordId', N'TableName', N'UserId') AND [object_id] = OBJECT_ID(N'[SystemLogs]'))
    SET IDENTITY_INSERT [SystemLogs] ON;
INSERT INTO [SystemLogs] ([LogId], [ActionId], [CreatedAt], [IpAddress], [NewValue], [OldValue], [RecordId], [TableName], [UserId])
VALUES (CAST(12 AS bigint), 5, '2026-05-08T01:00:00.000', '127.0.0.1', N'{"backup":"nightly_20260507.bak","source":"scheduler"}', NULL, NULL, N'System', NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'LogId', N'ActionId', N'CreatedAt', N'IpAddress', N'NewValue', N'OldValue', N'RecordId', N'TableName', N'UserId') AND [object_id] = OBJECT_ID(N'[SystemLogs]'))
    SET IDENTITY_INSERT [SystemLogs] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'LastLoginAt', N'PasswordHash', N'RoleId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [CreatedAt], [Email], [FullName], [IsActive], [LastLoginAt], [PasswordHash], [RoleId], [Username])
VALUES (1, '2026-01-08T01:00:00.000', 'khang.admin@emr.vn', N'Luong Duy Khang', CAST(1 AS bit), '2026-05-14T00:40:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 1, 'admin_khang'),
(2, '2026-01-09T01:00:00.000', 'nguyen.minhan@emr.vn', N'BS. Nguyen Minh An', CAST(1 AS bit), '2026-05-13T23:10:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 2, 'doctor_nguyen'),
(3, '2026-01-10T01:00:00.000', 'tran.quocbao@emr.vn', N'BS. Tran Quoc Bao', CAST(1 AS bit), '2026-05-13T22:50:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 2, 'doctor_tranbao'),
(4, '2026-01-11T01:00:00.000', 'le.thuha@emr.vn', N'BS. Le Thu Ha', CAST(1 AS bit), '2026-05-13T21:55:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 2, 'doctor_lethuha'),
(5, '2026-01-12T01:00:00.000', 'pham.duclong@emr.vn', N'BS. Pham Duc Long', CAST(1 AS bit), '2026-05-13T20:40:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 2, 'doctor_phamlong'),
(6, '2026-01-13T01:00:00.000', 'vo.haiyen@emr.vn', N'BS. Vo Hai Yen', CAST(1 AS bit), '2026-05-13T20:15:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 2, 'doctor_vohaiyen'),
(7, '2026-01-14T01:00:00.000', 'tran.binh@emr.vn', N'Tran Thi Binh', CAST(1 AS bit), '2026-05-13T23:25:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 3, 'receptionist_tran'),
(8, '2026-01-15T01:00:00.000', 'phan.baongoc@emr.vn', N'Phan Bao Ngoc', CAST(1 AS bit), '2026-05-13T22:05:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 3, 'receptionist_ngoc'),
(9, '2026-01-16T01:00:00.000', 'dang.hoainam@emr.vn', N'Dang Hoai Nam', CAST(1 AS bit), '2026-05-13T21:30:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 3, 'receptionist_nam'),
(10, '2026-01-17T01:00:00.000', 'ho.khanhlinh@emr.vn', N'Ho Khanh Linh', CAST(1 AS bit), '2026-05-13T21:05:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 3, 'receptionist_linh'),
(11, '2026-01-18T01:00:00.000', 'bui.giahan@emr.vn', N'Bui Gia Han', CAST(1 AS bit), '2026-05-13T20:55:00.000', '$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.', 3, 'receptionist_han');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'LastLoginAt', N'PasswordHash', N'RoleId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DoctorId', N'DepartmentId', N'DoctorCode', N'IsActive', N'LicenseNumber', N'Specialty', N'UserId') AND [object_id] = OBJECT_ID(N'[Doctors]'))
    SET IDENTITY_INSERT [Doctors] ON;
INSERT INTO [Doctors] ([DoctorId], [DepartmentId], [DoctorCode], [IsActive], [LicenseNumber], [Specialty], [UserId])
VALUES (1, 1, 'BS000001', CAST(1 AS bit), 'BS-260001', N'Noi khoa tong quat', 2),
(2, 2, 'BS000002', CAST(1 AS bit), 'BS-260002', N'Ngoai khoa tong quat', 3),
(3, 3, 'BS000003', CAST(1 AS bit), 'BS-260003', N'Nhi ho hap', 4),
(4, 4, 'BS000004', CAST(1 AS bit), 'BS-260004', N'Tim mach can thiep', 5),
(5, 5, 'BS000005', CAST(1 AS bit), 'BS-260005', N'Than kinh noi khoa', 6);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DoctorId', N'DepartmentId', N'DoctorCode', N'IsActive', N'LicenseNumber', N'Specialty', N'UserId') AND [object_id] = OBJECT_ID(N'[Doctors]'))
    SET IDENTITY_INSERT [Doctors] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'LogId', N'ActionId', N'CreatedAt', N'IpAddress', N'NewValue', N'OldValue', N'RecordId', N'TableName', N'UserId') AND [object_id] = OBJECT_ID(N'[SystemLogs]'))
    SET IDENTITY_INSERT [SystemLogs] ON;
INSERT INTO [SystemLogs] ([LogId], [ActionId], [CreatedAt], [IpAddress], [NewValue], [OldValue], [RecordId], [TableName], [UserId])
VALUES (CAST(1 AS bigint), 1, '2026-05-01T01:00:00.000', '127.0.0.1', N'{"username":"admin_khang"}', NULL, 1, N'Users', 1),
(CAST(2 AS bigint), 2, '2026-05-01T03:00:00.000', '10.10.1.21', N'{"patientCode":"BN20260001","fullName":"Nguyen Thi Lan Anh"}', NULL, 1, N'Patients', 7),
(CAST(3 AS bigint), 2, '2026-05-01T06:00:00.000', '10.10.1.22', N'{"doctorId":4,"status":"PENDING"}', NULL, 1, N'Appointments', 8),
(CAST(4 AS bigint), 3, '2026-05-02T01:00:00.000', '10.10.2.11', N'{"status":"COMPLETED"}', N'{"status":"IN_PROGRESS"}', 1, N'MedicalRecords', 2),
(CAST(5 AS bigint), 3, '2026-05-03T01:00:00.000', '10.10.2.12', N'{"treatmentPlan":"updated"}', N'{"treatmentPlan":"pending"}', 8, N'MedicalRecords', 3),
(CAST(6 AS bigint), 3, '2026-05-04T01:00:00.000', '10.10.2.13', N'{"status":"CONFIRMED"}', N'{"status":"PENDING"}', 3, N'Appointments', 4),
(CAST(7 AS bigint), 2, '2026-05-05T01:00:00.000', '10.10.1.24', N'{"patientCode":"BN20260006","fullName":"Hoang Gia Huy"}', NULL, 6, N'Patients', 9),
(CAST(8 AS bigint), 2, '2026-05-05T03:00:00.000', '10.10.1.25', N'{"recordCode":"MR202603291015"}', NULL, 15, N'MedicalRecords', 10),
(CAST(9 AS bigint), 3, '2026-05-06T01:00:00.000', '10.10.2.14', N'{"diagnosis":"migraine"}', N'{"diagnosis":"suspected migraine"}', 16, N'MedicalRecords', 5),
(CAST(10 AS bigint), 3, '2026-05-06T02:00:00.000', '10.10.2.15', N'{"aiFeedback":"accepted"}', N'{"aiFeedback":null}', 6, N'MedicalRecords', 6),
(CAST(11 AS bigint), 5, '2026-05-07T01:00:00.000', '127.0.0.1', N'{"backup":"nightly_20260506.bak"}', NULL, NULL, N'System', 1),
(CAST(13 AS bigint), 2, '2026-05-09T01:00:00.000', '10.10.1.26', N'{"status":"CONFIRMED"}', NULL, 12, N'Appointments', 11),
(CAST(14 AS bigint), 2, '2026-05-10T01:00:00.000', '10.10.2.11', N'{"prescriptionCode":"RX20260312001"}', NULL, 1, N'Prescriptions', 2),
(CAST(15 AS bigint), 2, '2026-05-11T01:00:00.000', '10.10.2.13', N'{"modelVersion":"EMR-AI-2026.05"}', NULL, 5, N'AISuggestions', 4),
(CAST(16 AS bigint), 3, '2026-05-12T01:00:00.000', '127.0.0.1', N'{"lastLoginAt":"2026-05-13T22:05:00Z"}', N'{"isActive":true}', 8, N'Users', 1),
(CAST(17 AS bigint), 3, '2026-05-13T01:00:00.000', '10.10.2.14', N'{"status":"COMPLETED"}', N'{"status":"PENDING"}', 15, N'Appointments', 5),
(CAST(18 AS bigint), 3, '2026-05-14T01:00:00.000', '10.10.1.21', N'{"address":"188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM"}', N'{"address":"old"}', 2, N'Patients', 7),
(CAST(19 AS bigint), 2, '2026-05-15T01:00:00.000', '10.10.2.12', N'{"prescriptionCode":"RX20260315004"}', NULL, 4, N'Prescriptions', 3),
(CAST(20 AS bigint), 6, '2026-05-16T01:00:00.000', '127.0.0.1', N'{"status":"verified"}', N'{"restorePoint":"nightly_20260501.bak"}', NULL, N'System', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'LogId', N'ActionId', N'CreatedAt', N'IpAddress', N'NewValue', N'OldValue', N'RecordId', N'TableName', N'UserId') AND [object_id] = OBJECT_ID(N'[SystemLogs]'))
    SET IDENTITY_INSERT [SystemLogs] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'AppointmentId', N'AppointmentDate', N'CreatedAt', N'DoctorId', N'Note', N'PatientId', N'Reason', N'StatusId') AND [object_id] = OBJECT_ID(N'[Appointments]'))
    SET IDENTITY_INSERT [Appointments] ON;
INSERT INTO [Appointments] ([AppointmentId], [AppointmentDate], [CreatedAt], [DoctorId], [Note], [PatientId], [Reason], [StatusId])
VALUES (1, '2026-05-05T01:30:00.000', '2026-05-05T01:50:00.000', 4, N'Da nhac hen qua Zalo, benh nhan xac nhan se toi.', 1, N'Tai kham huyet ap sau 2 tuan dieu chinh thuoc', 2),
(2, '2026-05-06T02:30:00.000', '2026-05-06T01:50:00.000', 1, N'Nguoi nha xin sap xep khung gio sau 9h sang.', 2, N'Ho dai dang va sot nhe tu cuoi tuan truoc', 3),
(3, '2026-05-07T03:30:00.000', '2026-05-07T01:50:00.000', 3, N'Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.', 3, N'Tre sot ve dem, an kem', 1),
(4, '2026-05-08T01:30:00.000', '2026-05-08T01:50:00.000', 1, N'Le tan da doi lich 1 lan theo yeu cau benh nhan.', 4, N'Dau bung am i sau bua toi', 2),
(5, '2026-05-09T02:30:00.000', '2026-05-09T01:50:00.000', 5, N'Da nhac hen qua Zalo, benh nhan xac nhan se toi.', 5, N'Chong mat thoang qua vao buoi sang', 4),
(6, '2026-05-10T03:30:00.000', '2026-05-10T01:50:00.000', 2, N'Nguoi nha xin sap xep khung gio sau 9h sang.', 6, N'Dau khop goi khi leo cau thang', 3),
(7, '2026-05-11T01:30:00.000', '2026-05-11T01:50:00.000', 1, N'Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.', 7, N'Tai kham da lieu sau 10 ngay boi thuoc', 2),
(8, '2026-05-12T02:30:00.000', '2026-05-12T01:50:00.000', 1, N'Le tan da doi lich 1 lan theo yeu cau benh nhan.', 8, N'Theo doi duong huyet va che do an', 3),
(9, '2026-05-13T03:30:00.000', '2026-05-13T01:50:00.000', 3, N'Da nhac hen qua Zalo, benh nhan xac nhan se toi.', 9, N'Danh gia lai ho hap sau dot viem phoi', 5),
(10, '2026-05-14T01:30:00.000', '2026-05-14T01:50:00.000', 1, N'Nguoi nha xin sap xep khung gio sau 9h sang.', 10, N'Tieu buot va tieu nhieu lan', 2),
(11, '2026-05-15T02:30:00.000', '2026-05-15T01:50:00.000', 4, N'Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.', 11, N'Tai kham huyet ap sau 2 tuan dieu chinh thuoc', 2),
(12, '2026-05-16T03:30:00.000', '2026-05-16T01:50:00.000', 5, N'Le tan da doi lich 1 lan theo yeu cau benh nhan.', 12, N'Ho dai dang va sot nhe tu cuoi tuan truoc', 3),
(13, '2026-05-17T01:30:00.000', '2026-05-17T01:50:00.000', 3, N'Da nhac hen qua Zalo, benh nhan xac nhan se toi.', 13, N'Tre sot ve dem, an kem', 1),
(14, '2026-05-18T02:30:00.000', '2026-05-18T01:50:00.000', 4, N'Nguoi nha xin sap xep khung gio sau 9h sang.', 14, N'Dau bung am i sau bua toi', 2),
(15, '2026-05-19T03:30:00.000', '2026-05-19T01:50:00.000', 1, N'Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.', 15, N'Chong mat thoang qua vao buoi sang', 3),
(16, '2026-05-20T01:30:00.000', '2026-05-20T01:50:00.000', 1, N'Le tan da doi lich 1 lan theo yeu cau benh nhan.', 16, N'Dau khop goi khi leo cau thang', 2),
(17, '2026-05-21T02:30:00.000', '2026-05-21T01:50:00.000', 1, N'Da nhac hen qua Zalo, benh nhan xac nhan se toi.', 17, N'Tai kham da lieu sau 10 ngay boi thuoc', 3),
(18, '2026-05-22T03:30:00.000', '2026-05-22T01:50:00.000', 2, N'Nguoi nha xin sap xep khung gio sau 9h sang.', 18, N'Theo doi duong huyet va che do an', 4),
(19, '2026-05-23T01:30:00.000', '2026-05-23T01:50:00.000', 1, N'Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.', 19, N'Danh gia lai ho hap sau dot viem phoi', 2),
(20, '2026-05-24T02:30:00.000', '2026-05-24T01:50:00.000', 3, N'Le tan da doi lich 1 lan theo yeu cau benh nhan.', 20, N'Tieu buot va tieu nhieu lan', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'AppointmentId', N'AppointmentDate', N'CreatedAt', N'DoctorId', N'Note', N'PatientId', N'Reason', N'StatusId') AND [object_id] = OBJECT_ID(N'[Appointments]'))
    SET IDENTITY_INSERT [Appointments] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RecordId', N'ChiefComplaint', N'ClinicalNotes', N'CreatedAt', N'DiagnosisText', N'DiseaseId', N'DoctorId', N'PatientId', N'RecordCode', N'StatusId', N'TreatmentPlan', N'UserId', N'VisitDate', N'VitalSigns') AND [object_id] = OBJECT_ID(N'[MedicalRecords]'))
    SET IDENTITY_INSERT [MedicalRecords] ON;
INSERT INTO [MedicalRecords] ([RecordId], [ChiefComplaint], [ClinicalNotes], [CreatedAt], [DiagnosisText], [DiseaseId], [DoctorId], [PatientId], [RecordCode], [StatusId], [TreatmentPlan], [UserId], [VisitDate], [VitalSigns])
VALUES (1, N'Sot nhe, dau hong va ho khan 3 ngay', N'Hong sung do nhe, nghe phoi chua ghi nhan ran.', '2026-03-01T02:25:00.0000000Z', N'Nhiem trung duong ho hap tren', 1, 1, 1, N'MR202603010001', 3, N'Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.', 7, '2026-03-01T02:00:00.0000000Z', N'Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%'),
(2, N'Nhuc dau vung gay, huyet ap buoi sang tang', N'Benh nhan thua nhan co luc quen thuoc khi di cong tac.', '2026-03-03T03:25:00.0000000Z', N'Tang huyet ap nguyen phat', 2, 4, 2, N'MR202603030002', 3, N'Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.', 8, '2026-03-03T03:00:00.0000000Z', N'HA 154/94, mach 82, nhip tho 18'),
(3, N'Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua', N'Can tu van lai ve bua phu va che do an it tinh bot nhanh.', '2026-03-05T04:25:00.0000000Z', N'Dai thao duong type 2', 3, 1, 3, N'MR202603050003', 3, N'Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.', 9, '2026-03-05T04:00:00.0000000Z', N'Duong huyet mao mach 11.2 mmol/L, HA 130/82'),
(4, N'Dau thượng vi sau khi bo bua sang, o hoi', N'Dau tang ro sau ca phe va do an cay.', '2026-03-07T05:25:00.0000000Z', N'Viem da day', 4, 1, 4, N'MR202603070004', 3, N'Uc che tiet acid, an chia nho bua va tranh an dem.', 10, '2026-03-07T05:00:00.0000000Z', N'HA 116/72, mach 79, bung mem'),
(5, N'Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu', N'Nghe phoi co ran am day hai ben day duoi.', '2026-03-09T06:25:00.0000000Z', N'Viem phoi', 5, 3, 5, N'MR202603090005', 3, N'Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.', 11, '2026-03-09T06:00:00.0000000Z', N'Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%'),
(6, N'Dau nua dau ben trai, so anh sang, buon non', N'Con dau khởi phat sau 2 dem ngu muon lien tiep.', '2026-03-11T02:25:00.0000000Z', N'Dau nua dau', 6, 5, 6, N'MR202603110006', 3, N'Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.', 7, '2026-03-11T02:00:00.0000000Z', N'HA 122/78, mach 76, than kinh khu tru am tinh'),
(7, N'Da kho ngua vung co va nep gap tay', N'Tổn thuong khong ro dau hieu nhiem trung thu phat.', '2026-03-13T03:25:00.0000000Z', N'Viem da co dia', 7, 1, 7, N'MR202603130007', 3, N'Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.', 8, '2026-03-13T03:00:00.0000000Z', N'Mach 74, nhiet 36.8C, kham da co mang hong ban'),
(8, N'Dau khop goi phai khi dung len ngoi xuong', N'Tieng lac nhe khi gap duoi, khong tran dich ro.', '2026-03-15T04:25:00.0000000Z', N'Thoai hoa khop goi', 8, 2, 8, N'MR202603150008', 3, N'Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.', 9, '2026-03-15T04:00:00.0000000Z', N'HA 128/80, mach 78, khop goi khong nong do'),
(9, N'Di ngoai 5 lan trong ngay, bung quai va met', N'Co an hang rong truoc ngay khoi phat trieu chung.', '2026-03-17T05:25:00.0000000Z', N'Viem da day ruot cap', 9, 3, 9, N'MR202603170009', 3, N'Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.', 10, '2026-03-17T05:00:00.0000000Z', N'Mach 92, HA 110/70, dau hieu mat nuoc nhe'),
(10, N'Tieu rat, nuoc tieu duc va hoi tuc bung duoi', N'Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.', '2026-03-19T06:25:00.0000000Z', N'Nhiem trung tiet nieu', 10, 1, 10, N'MR202603190010', 3, N'Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.', 11, '2026-03-19T06:00:00.0000000Z', N'Nhiet 37.5C, HA 114/70, khong dau hong lung'),
(11, N'Sot nhe, dau hong va ho khan 3 ngay', N'Hong sung do nhe, nghe phoi chua ghi nhan ran.', '2026-03-21T02:25:00.0000000Z', N'Nhiem trung duong ho hap tren', 1, 1, 11, N'MR202603210011', 3, N'Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.', 7, '2026-03-21T02:00:00.0000000Z', N'Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%'),
(12, N'Nhuc dau vung gay, huyet ap buoi sang tang', N'Benh nhan thua nhan co luc quen thuoc khi di cong tac.', '2026-03-23T03:25:00.0000000Z', N'Tang huyet ap nguyen phat', 2, 4, 12, N'MR202603230012', 3, N'Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.', 8, '2026-03-23T03:00:00.0000000Z', N'HA 154/94, mach 82, nhip tho 18'),
(13, N'Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua', N'Can tu van lai ve bua phu va che do an it tinh bot nhanh.', '2026-03-25T04:25:00.0000000Z', N'Dai thao duong type 2', 3, 1, 13, N'MR202603250013', 3, N'Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.', 9, '2026-03-25T04:00:00.0000000Z', N'Duong huyet mao mach 11.2 mmol/L, HA 130/82'),
(14, N'Dau thượng vi sau khi bo bua sang, o hoi', N'Dau tang ro sau ca phe va do an cay.', '2026-03-27T05:25:00.0000000Z', N'Viem da day', 4, 1, 14, N'MR202603270014', 3, N'Uc che tiet acid, an chia nho bua va tranh an dem.', 10, '2026-03-27T05:00:00.0000000Z', N'HA 116/72, mach 79, bung mem'),
(15, N'Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu', N'Nghe phoi co ran am day hai ben day duoi.', '2026-03-29T06:25:00.0000000Z', N'Viem phoi', 5, 3, 15, N'MR202603290015', 3, N'Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.', 11, '2026-03-29T06:00:00.0000000Z', N'Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%'),
(16, N'Dau nua dau ben trai, so anh sang, buon non', N'Con dau khởi phat sau 2 dem ngu muon lien tiep.', '2026-03-31T02:25:00.0000000Z', N'Dau nua dau', 6, 5, 16, N'MR202603310016', 3, N'Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.', 7, '2026-03-31T02:00:00.0000000Z', N'HA 122/78, mach 76, than kinh khu tru am tinh'),
(17, N'Da kho ngua vung co va nep gap tay', N'Tổn thuong khong ro dau hieu nhiem trung thu phat.', '2026-04-02T03:25:00.0000000Z', N'Viem da co dia', 7, 1, 17, N'MR202604020017', 3, N'Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.', 8, '2026-04-02T03:00:00.0000000Z', N'Mach 74, nhiet 36.8C, kham da co mang hong ban'),
(18, N'Dau khop goi phai khi dung len ngoi xuong', N'Tieng lac nhe khi gap duoi, khong tran dich ro.', '2026-04-04T04:25:00.0000000Z', N'Thoai hoa khop goi', 8, 2, 18, N'MR202604040018', 3, N'Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.', 9, '2026-04-04T04:00:00.0000000Z', N'HA 128/80, mach 78, khop goi khong nong do'),
(19, N'Di ngoai 5 lan trong ngay, bung quai va met', N'Co an hang rong truoc ngay khoi phat trieu chung.', '2026-04-06T05:25:00.0000000Z', N'Viem da day ruot cap', 9, 3, 19, N'MR202604060019', 3, N'Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.', 10, '2026-04-06T05:00:00.0000000Z', N'Mach 92, HA 110/70, dau hieu mat nuoc nhe'),
(20, N'Tieu rat, nuoc tieu duc va hoi tuc bung duoi', N'Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.', '2026-04-08T06:25:00.0000000Z', N'Nhiem trung tiet nieu', 10, 1, 20, N'MR202604080020', 3, N'Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.', 11, '2026-04-08T06:00:00.0000000Z', N'Nhiet 37.5C, HA 114/70, khong dau hong lung'),
(21, N'Sot nhe, dau hong va ho khan 3 ngay', N'Hong sung do nhe, nghe phoi chua ghi nhan ran.', '2026-04-10T02:25:00.0000000Z', N'Nhiem trung duong ho hap tren', 1, 1, 1, N'MR202604100021', 3, N'Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.', 7, '2026-04-10T02:00:00.0000000Z', N'Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%'),
(22, N'Nhuc dau vung gay, huyet ap buoi sang tang', N'Benh nhan thua nhan co luc quen thuoc khi di cong tac.', '2026-04-12T03:25:00.0000000Z', N'Tang huyet ap nguyen phat', 2, 4, 2, N'MR202604120022', 3, N'Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.', 8, '2026-04-12T03:00:00.0000000Z', N'HA 154/94, mach 82, nhip tho 18'),
(23, N'Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua', N'Can tu van lai ve bua phu va che do an it tinh bot nhanh.', '2026-04-14T04:25:00.0000000Z', N'Dai thao duong type 2', 3, 1, 3, N'MR202604140023', 3, N'Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.', 9, '2026-04-14T04:00:00.0000000Z', N'Duong huyet mao mach 11.2 mmol/L, HA 130/82'),
(24, N'Dau thượng vi sau khi bo bua sang, o hoi', N'Dau tang ro sau ca phe va do an cay.', '2026-04-16T05:25:00.0000000Z', N'Viem da day', 4, 1, 4, N'MR202604160024', 3, N'Uc che tiet acid, an chia nho bua va tranh an dem.', 10, '2026-04-16T05:00:00.0000000Z', N'HA 116/72, mach 79, bung mem'),
(25, N'Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu', N'Nghe phoi co ran am day hai ben day duoi.', '2026-04-18T06:25:00.0000000Z', N'Viem phoi', 5, 3, 5, N'MR202604180025', 3, N'Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.', 11, '2026-04-18T06:00:00.0000000Z', N'Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%'),
(26, N'Dau nua dau ben trai, so anh sang, buon non', N'Con dau khởi phat sau 2 dem ngu muon lien tiep.', '2026-04-20T02:25:00.0000000Z', N'Dau nua dau', 6, 5, 6, N'MR202604200026', 3, N'Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.', 7, '2026-04-20T02:00:00.0000000Z', N'HA 122/78, mach 76, than kinh khu tru am tinh'),
(27, N'Da kho ngua vung co va nep gap tay', N'Tổn thuong khong ro dau hieu nhiem trung thu phat.', '2026-04-22T03:25:00.0000000Z', N'Viem da co dia', 7, 1, 7, N'MR202604220027', 3, N'Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.', 8, '2026-04-22T03:00:00.0000000Z', N'Mach 74, nhiet 36.8C, kham da co mang hong ban'),
(28, N'Dau khop goi phai khi dung len ngoi xuong', N'Tieng lac nhe khi gap duoi, khong tran dich ro.', '2026-04-24T04:25:00.0000000Z', N'Thoai hoa khop goi', 8, 2, 8, N'MR202604240028', 3, N'Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.', 9, '2026-04-24T04:00:00.0000000Z', N'HA 128/80, mach 78, khop goi khong nong do'),
(29, N'Di ngoai 5 lan trong ngay, bung quai va met', N'Co an hang rong truoc ngay khoi phat trieu chung.', '2026-04-26T05:25:00.0000000Z', N'Viem da day ruot cap', 9, 3, 9, N'MR202604260029', 4, N'Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.', 10, '2026-04-26T05:00:00.0000000Z', N'Mach 92, HA 110/70, dau hieu mat nuoc nhe'),
(30, N'Tieu rat, nuoc tieu duc va hoi tuc bung duoi', N'Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.', '2026-04-28T06:25:00.0000000Z', N'Nhiem trung tiet nieu', 10, 1, 10, N'MR202604280030', 4, N'Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.', 11, '2026-04-28T06:00:00.0000000Z', N'Nhiet 37.5C, HA 114/70, khong dau hong lung'),
(31, N'Sot nhe, dau hong va ho khan 3 ngay', N'Hong sung do nhe, nghe phoi chua ghi nhan ran.', '2026-04-30T02:25:00.0000000Z', N'Nhiem trung duong ho hap tren', 1, 1, 11, N'MR202604300031', 4, N'Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.', 7, '2026-04-30T02:00:00.0000000Z', N'Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%'),
(32, N'Nhuc dau vung gay, huyet ap buoi sang tang', N'Benh nhan thua nhan co luc quen thuoc khi di cong tac.', '2026-05-02T03:25:00.0000000Z', N'Tang huyet ap nguyen phat', 2, 4, 12, N'MR202605020032', 4, N'Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.', 8, '2026-05-02T03:00:00.0000000Z', N'HA 154/94, mach 82, nhip tho 18'),
(33, N'Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua', N'Can tu van lai ve bua phu va che do an it tinh bot nhanh.', '2026-05-04T04:25:00.0000000Z', N'Dai thao duong type 2', 3, 1, 13, N'MR202605040033', 4, N'Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.', 9, '2026-05-04T04:00:00.0000000Z', N'Duong huyet mao mach 11.2 mmol/L, HA 130/82'),
(34, N'Dau thượng vi sau khi bo bua sang, o hoi', N'Dau tang ro sau ca phe va do an cay.', '2026-05-06T05:25:00.0000000Z', N'Viem da day', 4, 1, 14, N'MR202605060034', 4, N'Uc che tiet acid, an chia nho bua va tranh an dem.', 10, '2026-05-06T05:00:00.0000000Z', N'HA 116/72, mach 79, bung mem'),
(35, N'Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu', N'Nghe phoi co ran am day hai ben day duoi.', '2026-05-08T06:25:00.0000000Z', N'Viem phoi', 5, 3, 15, N'MR202605080035', 4, N'Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.', 11, '2026-05-08T06:00:00.0000000Z', N'Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%'),
(36, N'Dau nua dau ben trai, so anh sang, buon non', N'Con dau khởi phat sau 2 dem ngu muon lien tiep.', '2026-05-10T02:25:00.0000000Z', N'Dau nua dau', 6, 5, 16, N'MR202605100036', 4, N'Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.', 7, '2026-05-10T02:00:00.0000000Z', N'HA 122/78, mach 76, than kinh khu tru am tinh'),
(37, N'Da kho ngua vung co va nep gap tay', N'Tổn thuong khong ro dau hieu nhiem trung thu phat.', '2026-05-12T03:25:00.0000000Z', N'Viem da co dia', 7, 1, 17, N'MR202605120037', 4, N'Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.', 8, '2026-05-12T03:00:00.0000000Z', N'Mach 74, nhiet 36.8C, kham da co mang hong ban'),
(38, N'Dau khop goi phai khi dung len ngoi xuong', N'Tieng lac nhe khi gap duoi, khong tran dich ro.', '2026-05-14T04:25:00.0000000Z', N'Thoai hoa khop goi', 8, 2, 18, N'MR202605140038', 4, N'Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.', 9, '2026-05-14T04:00:00.0000000Z', N'HA 128/80, mach 78, khop goi khong nong do'),
(39, N'Di ngoai 5 lan trong ngay, bung quai va met', N'Co an hang rong truoc ngay khoi phat trieu chung.', '2026-05-16T05:25:00.0000000Z', N'Viem da day ruot cap', 9, 3, 19, N'MR202605160039', 4, N'Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.', 10, '2026-05-16T05:00:00.0000000Z', N'Mach 92, HA 110/70, dau hieu mat nuoc nhe'),
(40, N'Tieu rat, nuoc tieu duc va hoi tuc bung duoi', N'Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.', '2026-05-18T06:25:00.0000000Z', N'Nhiem trung tiet nieu', 10, 1, 20, N'MR202605180040', 4, N'Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.', 11, '2026-05-18T06:00:00.0000000Z', N'Nhiet 37.5C, HA 114/70, khong dau hong lung'),
(41, N'Sot nhe, dau hong va ho khan 3 ngay', N'Hong sung do nhe, nghe phoi chua ghi nhan ran.', '2026-05-20T02:25:00.0000000Z', N'Nhiem trung duong ho hap tren', 1, 1, 1, N'MR202605200041', 2, N'Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.', 7, '2026-05-20T02:00:00.0000000Z', N'Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%'),
(42, N'Nhuc dau vung gay, huyet ap buoi sang tang', N'Benh nhan thua nhan co luc quen thuoc khi di cong tac.', '2026-05-22T03:25:00.0000000Z', N'Tang huyet ap nguyen phat', 2, 4, 2, N'MR202605220042', 2, N'Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.', 8, '2026-05-22T03:00:00.0000000Z', N'HA 154/94, mach 82, nhip tho 18');
INSERT INTO [MedicalRecords] ([RecordId], [ChiefComplaint], [ClinicalNotes], [CreatedAt], [DiagnosisText], [DiseaseId], [DoctorId], [PatientId], [RecordCode], [StatusId], [TreatmentPlan], [UserId], [VisitDate], [VitalSigns])
VALUES (43, N'Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua', N'Can tu van lai ve bua phu va che do an it tinh bot nhanh.', '2026-05-24T04:25:00.0000000Z', N'Dai thao duong type 2', 3, 1, 3, N'MR202605240043', 2, N'Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.', 9, '2026-05-24T04:00:00.0000000Z', N'Duong huyet mao mach 11.2 mmol/L, HA 130/82'),
(44, N'Dau thượng vi sau khi bo bua sang, o hoi', N'Dau tang ro sau ca phe va do an cay.', '2026-05-26T05:25:00.0000000Z', N'Viem da day', 4, 1, 4, N'MR202605260044', 2, N'Uc che tiet acid, an chia nho bua va tranh an dem.', 10, '2026-05-26T05:00:00.0000000Z', N'HA 116/72, mach 79, bung mem'),
(45, N'Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu', N'Nghe phoi co ran am day hai ben day duoi.', '2026-05-28T06:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 3, 5, N'MR202605280045', 2, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 11, '2026-05-28T06:00:00.0000000Z', N'Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%'),
(46, N'Dau nua dau ben trai, so anh sang, buon non', N'Con dau khởi phat sau 2 dem ngu muon lien tiep.', '2026-05-30T02:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 5, 6, N'MR202605300046', 2, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 7, '2026-05-30T02:00:00.0000000Z', N'HA 122/78, mach 76, than kinh khu tru am tinh'),
(47, N'Da kho ngua vung co va nep gap tay', N'Tổn thuong khong ro dau hieu nhiem trung thu phat.', '2026-06-01T03:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 1, 7, N'MR202606010047', 1, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 8, '2026-06-01T03:00:00.0000000Z', N'Mach 74, nhiet 36.8C, kham da co mang hong ban'),
(48, N'Dau khop goi phai khi dung len ngoi xuong', N'Tieng lac nhe khi gap duoi, khong tran dich ro.', '2026-06-03T04:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 2, 8, N'MR202606030048', 1, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 9, '2026-06-03T04:00:00.0000000Z', N'HA 128/80, mach 78, khop goi khong nong do'),
(49, N'Di ngoai 5 lan trong ngay, bung quai va met', N'Co an hang rong truoc ngay khoi phat trieu chung.', '2026-06-05T05:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 3, 9, N'MR202606050049', 1, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 10, '2026-06-05T05:00:00.0000000Z', N'Mach 92, HA 110/70, dau hieu mat nuoc nhe'),
(50, N'Tieu rat, nuoc tieu duc va hoi tuc bung duoi', N'Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.', '2026-06-07T06:25:00.0000000Z', N'Dang theo doi va cho them can lam sang', NULL, 1, 10, N'MR202606070050', 1, N'Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.', 11, '2026-06-07T06:00:00.0000000Z', N'Nhiet 37.5C, HA 114/70, khong dau hong lung');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RecordId', N'ChiefComplaint', N'ClinicalNotes', N'CreatedAt', N'DiagnosisText', N'DiseaseId', N'DoctorId', N'PatientId', N'RecordCode', N'StatusId', N'TreatmentPlan', N'UserId', N'VisitDate', N'VitalSigns') AND [object_id] = OBJECT_ID(N'[MedicalRecords]'))
    SET IDENTITY_INSERT [MedicalRecords] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SuggestionId', N'CreatedAt', N'ModelVersion', N'RecordId', N'SuggestedDiagnosis') AND [object_id] = OBJECT_ID(N'[AISuggestions]'))
    SET IDENTITY_INSERT [AISuggestions] ON;
INSERT INTO [AISuggestions] ([SuggestionId], [CreatedAt], [ModelVersion], [RecordId], [SuggestedDiagnosis])
VALUES (1, '2026-03-10T01:00:00.0000000Z', N'EMR-AI-2026.05', 1, N'Nghi nhiem trung duong ho hap tren do virus, can theo doi boi nhiem.'),
(2, '2026-03-11T01:00:00.0000000Z', N'EMR-AI-2026.05', 2, N'Tang huyet ap chua kiem soat on dinh, uu tien dieu chinh thuoc va nhat ky HA.'),
(3, '2026-03-12T01:00:00.0000000Z', N'EMR-AI-2026.05', 3, N'Dai thao duong type 2 kiem soat chua tot, can danh gia HbA1c.'),
(4, '2026-03-13T01:00:00.0000000Z', N'EMR-AI-2026.05', 4, N'Viem da day lien quan che do an that thuong va stress.'),
(5, '2026-03-14T01:00:00.0000000Z', N'EMR-AI-2026.05', 5, N'Viem phoi cong dong muc do nhe den vua.'),
(6, '2026-03-15T01:00:00.0000000Z', N'EMR-AI-2026.05', 6, N'Migraine khong aura, co yeu to thieu ngu kich phat.'),
(7, '2026-03-16T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 7, N'Nghi nhiem trung duong ho hap tren do virus, can theo doi boi nhiem.'),
(8, '2026-03-17T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 8, N'Tang huyet ap chua kiem soat on dinh, uu tien dieu chinh thuoc va nhat ky HA.'),
(9, '2026-03-18T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 9, N'Dai thao duong type 2 kiem soat chua tot, can danh gia HbA1c.'),
(10, '2026-03-19T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 10, N'Viem da day lien quan che do an that thuong va stress.'),
(11, '2026-03-20T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 11, N'Viem phoi cong dong muc do nhe den vua.'),
(12, '2026-03-21T01:00:00.0000000Z', N'EMR-AI-2026.05-r2', 12, N'Migraine khong aura, co yeu to thieu ngu kich phat.');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SuggestionId', N'CreatedAt', N'ModelVersion', N'RecordId', N'SuggestedDiagnosis') AND [object_id] = OBJECT_ID(N'[AISuggestions]'))
    SET IDENTITY_INSERT [AISuggestions] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PrescriptionId', N'CreatedAt', N'DigitalSignature', N'DoctorId', N'FacilityAddress', N'FacilityName', N'IssuedAt', N'NationalPrescriptionCode', N'NationalSyncStatus', N'NationalSyncedAt', N'Notes', N'PatientAddress', N'PatientDateOfBirth', N'PatientGender', N'PatientName', N'PrescriberLicenseNumber', N'PrescriberName', N'PrescriptionCode', N'PrescriptionStatus', N'RecordId', N'SignatureAlgorithm', N'SignatureStatus', N'SignedAt') AND [object_id] = OBJECT_ID(N'[Prescriptions]'))
    SET IDENTITY_INSERT [Prescriptions] ON;
INSERT INTO [Prescriptions] ([PrescriptionId], [CreatedAt], [DigitalSignature], [DoctorId], [FacilityAddress], [FacilityName], [IssuedAt], [NationalPrescriptionCode], [NationalSyncStatus], [NationalSyncedAt], [Notes], [PatientAddress], [PatientDateOfBirth], [PatientGender], [PatientName], [PrescriberLicenseNumber], [PrescriberName], [PrescriptionCode], [PrescriptionStatus], [RecordId], [SignatureAlgorithm], [SignatureStatus], [SignedAt])
VALUES (1, '2026-03-12T02:00:00.0000000Z', N'LEGACY-SIGN-001', 4, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.', N'188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM', '1975-11-03T00:00:00.0000000', N'Male', N'Le Van Binh', N'BS-260004', N'BS. Pham Duc Long', N'RX20260312001', N'READY_FOR_SIGN', 2, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-12T02:00:00.0000000Z'),
(2, '2026-03-13T02:00:00.0000000Z', N'LEGACY-SIGN-002', 1, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Giai thich ky cach dung thuoc va tac dung phu can theo doi.', N'91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM', '1982-09-18T00:00:00.0000000', N'Male', N'Pham Quoc Dat', N'BS-260001', N'BS. Nguyen Minh An', N'RX20260313002', N'READY_FOR_SIGN', 4, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-13T02:00:00.0000000Z'),
(3, '2026-03-14T02:00:00.0000000Z', N'LEGACY-SIGN-003', 3, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.', N'12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM', '2001-01-09T00:00:00.0000000', N'Female', N'Vo My Duyen', N'BS-260003', N'BS. Le Thu Ha', N'RX20260314003', N'READY_FOR_SIGN', 5, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-14T02:00:00.0000000Z'),
(4, '2026-03-15T02:00:00.0000000Z', N'LEGACY-SIGN-004', 2, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Giai thich ky cach dung thuoc va tac dung phu can theo doi.', N'118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM', '1968-04-16T00:00:00.0000000', N'Male', N'Dang Tuan Kiet', N'BS-260002', N'BS. Tran Quoc Bao', N'RX20260315004', N'READY_FOR_SIGN', 8, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-15T02:00:00.0000000Z'),
(5, '2026-03-16T02:00:00.0000000Z', N'LEGACY-SIGN-005', 3, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.', N'5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM', '1985-08-08T00:00:00.0000000', N'Female', N'Phan Nhu Quynh', N'BS-260003', N'BS. Le Thu Ha', N'RX20260316005', N'READY_FOR_SIGN', 9, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-16T02:00:00.0000000Z'),
(6, '2026-03-17T02:00:00.0000000Z', N'LEGACY-SIGN-006', 1, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Giai thich ky cach dung thuoc va tac dung phu can theo doi.', N'240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM', '1999-03-14T00:00:00.0000000', N'Male', N'Do Minh Khoa', N'BS-260001', N'BS. Nguyen Minh An', N'RX20260317006', N'READY_FOR_SIGN', 10, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-17T02:00:00.0000000Z'),
(7, '2026-03-18T02:00:00.0000000Z', N'LEGACY-SIGN-007', 4, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.', N'66 Cao Thang, Phuong 4, Quan 10, TP.HCM', '1987-10-27T00:00:00.0000000', N'Male', N'Le Anh Quan', N'BS-260004', N'BS. Pham Duc Long', N'RX20260318007', N'READY_FOR_SIGN', 12, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-18T02:00:00.0000000Z'),
(8, '2026-03-19T02:00:00.0000000Z', N'LEGACY-SIGN-008', 1, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Giai thich ky cach dung thuoc va tac dung phu can theo doi.', N'142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM', '1959-01-11T00:00:00.0000000', N'Male', N'Pham Huu Nhan', N'BS-260001', N'BS. Nguyen Minh An', N'RX20260319008', N'READY_FOR_SIGN', 14, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-19T02:00:00.0000000Z'),
(9, '2026-03-20T02:00:00.0000000Z', N'LEGACY-SIGN-009', 2, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.', N'47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM', '1980-12-12T00:00:00.0000000', N'Male', N'Mai Thanh Son', N'BS-260002', N'BS. Tran Quoc Bao', N'RX20260320009', N'READY_FOR_SIGN', 18, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-20T02:00:00.0000000Z'),
(10, '2026-03-21T02:00:00.0000000Z', N'LEGACY-SIGN-010', 1, N'12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh', N'Phong kham Da khoa EMR System', NULL, NULL, NULL, NULL, N'Giai thich ky cach dung thuoc va tac dung phu can theo doi.', N'14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM', '2013-11-28T00:00:00.0000000', N'Male', N'Lam Gia Bao', N'BS-260001', N'BS. Nguyen Minh An', N'RX20260321010', N'READY_FOR_SIGN', 20, N'HMACSHA256', N'SIGNED_INTERNAL', '2026-03-21T02:00:00.0000000Z');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PrescriptionId', N'CreatedAt', N'DigitalSignature', N'DoctorId', N'FacilityAddress', N'FacilityName', N'IssuedAt', N'NationalPrescriptionCode', N'NationalSyncStatus', N'NationalSyncedAt', N'Notes', N'PatientAddress', N'PatientDateOfBirth', N'PatientGender', N'PatientName', N'PrescriberLicenseNumber', N'PrescriberName', N'PrescriptionCode', N'PrescriptionStatus', N'RecordId', N'SignatureAlgorithm', N'SignatureStatus', N'SignedAt') AND [object_id] = OBJECT_ID(N'[Prescriptions]'))
    SET IDENTITY_INSERT [Prescriptions] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AddedAt', N'Note', N'RecordId', N'SymptomId') AND [object_id] = OBJECT_ID(N'[RecordSymptoms]'))
    SET IDENTITY_INSERT [RecordSymptoms] ON;
INSERT INTO [RecordSymptoms] ([Id], [AddedAt], [Note], [RecordId], [SymptomId])
VALUES (1, '2026-03-01T03:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 1, 1),
(2, '2026-03-01T03:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 1, 2),
(3, '2026-03-01T04:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 2, 5),
(4, '2026-03-01T04:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 2, 6),
(5, '2026-03-01T05:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 3, 6),
(6, '2026-03-01T05:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 3, 12),
(7, '2026-03-01T06:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 4, 7),
(8, '2026-03-01T06:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 4, 8),
(9, '2026-03-01T07:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 5, 1),
(10, '2026-03-01T07:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 5, 3),
(11, '2026-03-01T08:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 6, 5),
(12, '2026-03-01T08:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 6, 8),
(13, '2026-03-01T09:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 7, 11),
(14, '2026-03-01T09:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 7, 12),
(15, '2026-03-01T10:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 8, 10),
(16, '2026-03-01T10:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 8, 6),
(17, '2026-03-01T11:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 9, 7),
(18, '2026-03-01T11:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 9, 9),
(19, '2026-03-01T12:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 10, 7),
(20, '2026-03-01T12:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 10, 8),
(21, '2026-03-01T13:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 11, 1),
(22, '2026-03-01T13:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 11, 2),
(23, '2026-03-01T14:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 12, 5),
(24, '2026-03-01T14:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 12, 6),
(25, '2026-03-01T15:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 13, 6),
(26, '2026-03-01T15:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 13, 12),
(27, '2026-03-01T16:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 14, 7),
(28, '2026-03-01T16:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 14, 8),
(29, '2026-03-01T17:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 15, 1),
(30, '2026-03-01T17:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 15, 3),
(31, '2026-03-01T18:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 16, 5),
(32, '2026-03-01T18:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 16, 8),
(33, '2026-03-01T19:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 17, 11),
(34, '2026-03-01T19:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 17, 12),
(35, '2026-03-01T20:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 18, 10),
(36, '2026-03-01T20:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 18, 6),
(37, '2026-03-01T21:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 19, 7),
(38, '2026-03-01T21:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 19, 9),
(39, '2026-03-01T22:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 20, 7),
(40, '2026-03-01T22:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 20, 8),
(41, '2026-03-01T23:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 21, 1),
(42, '2026-03-01T23:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 21, 2);
INSERT INTO [RecordSymptoms] ([Id], [AddedAt], [Note], [RecordId], [SymptomId])
VALUES (43, '2026-03-02T00:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 22, 5),
(44, '2026-03-02T00:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 22, 6),
(45, '2026-03-02T01:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 23, 6),
(46, '2026-03-02T01:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 23, 12),
(47, '2026-03-02T02:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 24, 7),
(48, '2026-03-02T02:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 24, 8),
(49, '2026-03-02T03:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 25, 1),
(50, '2026-03-02T03:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 25, 3),
(51, '2026-03-02T04:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 26, 5),
(52, '2026-03-02T04:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 26, 8),
(53, '2026-03-02T05:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 27, 11),
(54, '2026-03-02T05:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 27, 12),
(55, '2026-03-02T06:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 28, 10),
(56, '2026-03-02T06:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 28, 6),
(57, '2026-03-02T07:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 29, 7),
(58, '2026-03-02T07:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 29, 9),
(59, '2026-03-02T08:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 30, 7),
(60, '2026-03-02T08:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 30, 8),
(61, '2026-03-02T09:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 31, 1),
(62, '2026-03-02T09:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 31, 2),
(63, '2026-03-02T10:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 32, 5),
(64, '2026-03-02T10:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 32, 6),
(65, '2026-03-02T11:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 33, 6),
(66, '2026-03-02T11:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 33, 12),
(67, '2026-03-02T12:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 34, 7),
(68, '2026-03-02T12:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 34, 8),
(69, '2026-03-02T13:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 35, 1),
(70, '2026-03-02T13:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 35, 3),
(71, '2026-03-02T14:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 36, 5),
(72, '2026-03-02T14:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 36, 8),
(73, '2026-03-02T15:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 37, 11),
(74, '2026-03-02T15:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 37, 12),
(75, '2026-03-02T16:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 38, 10),
(76, '2026-03-02T16:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 38, 6),
(77, '2026-03-02T17:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 39, 7),
(78, '2026-03-02T17:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 39, 9),
(79, '2026-03-02T18:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 40, 7),
(80, '2026-03-02T18:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 40, 8),
(81, '2026-03-02T19:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 41, 1),
(82, '2026-03-02T19:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 41, 2),
(83, '2026-03-02T20:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 42, 5),
(84, '2026-03-02T20:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 42, 6);
INSERT INTO [RecordSymptoms] ([Id], [AddedAt], [Note], [RecordId], [SymptomId])
VALUES (85, '2026-03-02T21:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 43, 6),
(86, '2026-03-02T21:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 43, 12),
(87, '2026-03-02T22:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 44, 7),
(88, '2026-03-02T22:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 44, 8),
(89, '2026-03-02T23:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 45, 1),
(90, '2026-03-02T23:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 45, 3),
(91, '2026-03-03T00:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 46, 5),
(92, '2026-03-03T00:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 46, 8),
(93, '2026-03-03T01:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 47, 11),
(94, '2026-03-03T01:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 47, 12),
(95, '2026-03-03T02:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 48, 10),
(96, '2026-03-03T02:08:00.0000000Z', N'Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.', 48, 6),
(97, '2026-03-03T03:00:00.0000000Z', N'Trieu chung tang ro ve chieu toi.', 49, 7),
(98, '2026-03-03T03:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 49, 9),
(99, '2026-03-03T04:00:00.0000000Z', N'Khoi phat 2-3 ngay truoc khi vao kham.', 50, 7),
(100, '2026-03-03T04:08:00.0000000Z', N'Muc do trung binh, anh huong sinh hoat hang ngay.', 50, 8);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AddedAt', N'Note', N'RecordId', N'SymptomId') AND [object_id] = OBJECT_ID(N'[RecordSymptoms]'))
    SET IDENTITY_INSERT [RecordSymptoms] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FeedbackId', N'ActualDiseaseId', N'Comment', N'DoctorId', N'FeedbackAt', N'IsAccepted', N'SuggestionId') AND [object_id] = OBJECT_ID(N'[AIFeedbacks]'))
    SET IDENTITY_INSERT [AIFeedbacks] ON;
INSERT INTO [AIFeedbacks] ([FeedbackId], [ActualDiseaseId], [Comment], [DoctorId], [FeedbackAt], [IsAccepted], [SuggestionId])
VALUES (1, 1, N'Goi y hop ly, phu hop kham hong va dien tien trieu chung.', 1, '2026-03-11T03:00:00.0000000Z', CAST(1 AS bit), 1),
(2, 2, N'Dung huong xu tri, can nhan manh theo doi HA tai nha.', 4, '2026-03-12T04:00:00.0000000Z', CAST(1 AS bit), 2),
(3, 3, N'AI nhan dinh dung, nhung van can lam them HbA1c de chot muc do kiem soat.', 1, '2026-03-13T05:00:00.0000000Z', CAST(1 AS bit), 3),
(4, 4, N'Phu hop lam sang, da bo sung tu van che do an.', 1, '2026-03-14T06:00:00.0000000Z', CAST(1 AS bit), 4),
(5, 5, N'Tre dap ung tot sau 48h, chan doan AI co gia tri tham khao tot.', 3, '2026-03-15T07:00:00.0000000Z', CAST(1 AS bit), 5),
(6, 6, N'Goi y dung, da khuyen benh nhan theo doi trigger va giac ngu.', 5, '2026-03-16T08:00:00.0000000Z', CAST(1 AS bit), 6),
(7, 7, N'AI nghien ve nhiem trung, nhung kham da cho thay viem da co dia ro hon.', 1, '2026-03-17T09:00:00.0000000Z', CAST(0 AS bit), 7),
(8, 8, N'Can bo sung yeu to co xuong khop va X-quang, AI de xuat chua sat.', 2, '2026-03-18T10:00:00.0000000Z', CAST(0 AS bit), 8);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FeedbackId', N'ActualDiseaseId', N'Comment', N'DoctorId', N'FeedbackAt', N'IsAccepted', N'SuggestionId') AND [object_id] = OBJECT_ID(N'[AIFeedbacks]'))
    SET IDENTITY_INSERT [AIFeedbacks] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DetailId', N'ActiveIngredientSnapshot', N'Dosage', N'DosageFormSnapshot', N'Duration', N'Frequency', N'MedicineId', N'MedicineNameSnapshot', N'Note', N'PrescriptionId', N'Quantity', N'StrengthSnapshot', N'UnitSnapshot') AND [object_id] = OBJECT_ID(N'[PrescriptionDetails]'))
    SET IDENTITY_INSERT [PrescriptionDetails] ON;
INSERT INTO [PrescriptionDetails] ([DetailId], [ActiveIngredientSnapshot], [Dosage], [DosageFormSnapshot], [Duration], [Frequency], [MedicineId], [MedicineNameSnapshot], [Note], [PrescriptionId], [Quantity], [StrengthSnapshot], [UnitSnapshot])
VALUES (1, N'Losartan potassium', N'1 vien', N'Vien nen bao phim', N'30', N'Sang', 3, N'Losartan', N'Uong sau an sang va do HA tai nha.', 1, 30, N'50 mg', N'viên'),
(2, N'Atorvastatin', N'1 vien', N'Vien nen bao phim', N'30', N'Toi', 11, N'Atorvastatin', N'Uong buoi toi sau an.', 1, 30, N'20 mg', N'viên'),
(3, N'Omeprazole', N'1 vien', N'Vien nang', N'14', N'Truoc bua sang', 5, N'Omeprazole', N'Tranh bo bua va giam ca phe.', 2, 14, N'20 mg', N'viên'),
(4, N'Paracetamol', N'1 vien', N'Vien nen', N'5', N'Khi dau', 1, N'Paracetamol', N'Khong qua 4 vien moi ngay.', 2, 5, N'500 mg', N'viên'),
(5, N'Cefuroxime', N'1 vien', N'Vien nen', N'7', N'Sang - toi', 7, N'Cefuroxime', N'Uong du lieu trinh.', 3, 7, N'500 mg', N'viên'),
(6, N'Paracetamol', N'1 vien', N'Vien nen', N'3', N'Sot tren 38.5C', 1, N'Paracetamol', N'Can nhac lau nguoi cho tre.', 3, 3, N'500 mg', N'viên'),
(7, N'Meloxicam', N'1 vien', N'Vien nen', N'10', N'Sau an toi', 10, N'Meloxicam', N'Dung khi dau khop tang.', 4, 10, N'7.5 mg', N'viên'),
(8, N'Omeprazole', N'1 vien', N'Vien nang', N'10', N'Sau bua sang', 5, N'Omeprazole', N'Bao ve da day khi dung NSAID.', 4, 10, N'20 mg', N'viên'),
(9, N'Dien giai oresol', N'1 goi', N'Bot pha uong', N'3', N'Sau moi lan di ngoai', 9, N'Oresol', N'Pha dung huong dan, uong thanh tung ngum.', 5, 3, N'27.9 g', N'gói'),
(10, N'Paracetamol', N'1 vien', N'Vien nen', N'3', N'Khi sot', 1, N'Paracetamol', N'Khong dung neu het sot.', 5, 3, N'500 mg', N'viên'),
(11, N'Nitrofurantoin', N'1 vien', N'Vien nang', N'5', N'Sang - toi', 12, N'Nitrofurantoin', N'Uong nhieu nuoc trong ngay.', 6, 5, N'100 mg', N'viên'),
(12, N'Paracetamol', N'1 vien', N'Vien nen', N'3', N'Khi dau', 1, N'Paracetamol', N'Dung khi khong kho chiu bung duoi.', 6, 3, N'500 mg', N'viên'),
(13, N'Metformin hydrochloride', N'1 vien', N'Vien nen', N'30', N'Sau bua sang va toi', 4, N'Metformin', N'Khong bo bua, theo doi duong huyet tai nha.', 7, 30, N'500 mg', N'viên'),
(14, N'Atorvastatin', N'1 vien', N'Vien nen bao phim', N'30', N'Buoi toi', 11, N'Atorvastatin', N'Tai kham sau 1 thang.', 7, 30, N'20 mg', N'viên'),
(15, N'Losartan potassium', N'1 vien', N'Vien nen bao phim', N'30', N'Sang', 3, N'Losartan', N'Ghi nhat ky huyet ap 2 lan moi ngay.', 8, 30, N'50 mg', N'viên'),
(16, N'Atorvastatin', N'1 vien', N'Vien nen bao phim', N'30', N'Toi', 11, N'Atorvastatin', N'Ket hop an giam muoi.', 8, 30, N'20 mg', N'viên'),
(17, N'Omeprazole', N'1 vien', N'Vien nang', N'14', N'Truoc bua sang', 5, N'Omeprazole', N'Tranh ruou bia va thuc an cay.', 9, 14, N'20 mg', N'viên'),
(18, N'Loratadine', N'1 vien', N'Vien nen', N'7', N'Buoi toi', 8, N'Loratadine', N'Giam ngua va kho chiu ve dem.', 9, 7, N'10 mg', N'viên'),
(19, N'Cefuroxime', N'1 vien', N'Vien nen', N'7', N'Sang - toi', 7, N'Cefuroxime', N'Theo doi nhiet do 2 lan moi ngay.', 10, 7, N'500 mg', N'viên'),
(20, N'Salbutamol', N'2 nhat', N'Thuoc hit khi dung', N'5', N'Khi kho tho', 6, N'Salbutamol', N'Huong dan ky thuat xit cho nguoi nha.', 10, 5, N'100 mcg/lieu', N'bình');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DetailId', N'ActiveIngredientSnapshot', N'Dosage', N'DosageFormSnapshot', N'Duration', N'Frequency', N'MedicineId', N'MedicineNameSnapshot', N'Note', N'PrescriptionId', N'Quantity', N'StrengthSnapshot', N'UnitSnapshot') AND [object_id] = OBJECT_ID(N'[PrescriptionDetails]'))
    SET IDENTITY_INSERT [PrescriptionDetails] OFF;
GO


CREATE INDEX [IX_AIFeedbacks_ActualDiseaseId] ON [AIFeedbacks] ([ActualDiseaseId]);
GO


CREATE INDEX [IX_AIFeedbacks_DoctorId] ON [AIFeedbacks] ([DoctorId]);
GO


CREATE UNIQUE INDEX [IX_AIFeedbacks_SuggestionId] ON [AIFeedbacks] ([SuggestionId]);
GO


CREATE UNIQUE INDEX [IX_AISuggestions_RecordId] ON [AISuggestions] ([RecordId]);
GO


CREATE INDEX [IX_Appointments_AppointmentDate] ON [Appointments] ([AppointmentDate]);
GO


CREATE INDEX [IX_Appointments_DoctorId] ON [Appointments] ([DoctorId]);
GO


CREATE INDEX [IX_Appointments_DoctorId_AppointmentDate] ON [Appointments] ([DoctorId], [AppointmentDate]);
GO


CREATE INDEX [IX_Appointments_PatientId] ON [Appointments] ([PatientId]);
GO


CREATE INDEX [IX_Appointments_PatientId_AppointmentDate] ON [Appointments] ([PatientId], [AppointmentDate]);
GO


CREATE INDEX [IX_Appointments_StatusId] ON [Appointments] ([StatusId]);
GO


CREATE UNIQUE INDEX [IX_AppointmentStatuses_StatusCode] ON [AppointmentStatuses] ([StatusCode]);
GO


CREATE UNIQUE INDEX [IX_Departments_DepartmentName] ON [Departments] ([DepartmentName]);
GO


CREATE UNIQUE INDEX [IX_Diseases_Icd10Code] ON [Diseases] ([Icd10Code]);
GO


CREATE INDEX [IX_Doctors_DepartmentId] ON [Doctors] ([DepartmentId]);
GO


CREATE UNIQUE INDEX [IX_Doctors_DoctorCode] ON [Doctors] ([DoctorCode]);
GO


CREATE UNIQUE INDEX [IX_Doctors_LicenseNumber] ON [Doctors] ([LicenseNumber]);
GO


CREATE UNIQUE INDEX [IX_Doctors_UserId] ON [Doctors] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_LogActions_ActionCode] ON [LogActions] ([ActionCode]);
GO


CREATE INDEX [IX_MedicalRecords_DiseaseId] ON [MedicalRecords] ([DiseaseId]);
GO


CREATE INDEX [IX_MedicalRecords_DoctorId] ON [MedicalRecords] ([DoctorId]);
GO


CREATE INDEX [IX_MedicalRecords_PatientId] ON [MedicalRecords] ([PatientId]);
GO


CREATE UNIQUE INDEX [IX_MedicalRecords_RecordCode] ON [MedicalRecords] ([RecordCode]);
GO


CREATE INDEX [IX_MedicalRecords_StatusId] ON [MedicalRecords] ([StatusId]);
GO


CREATE INDEX [IX_MedicalRecords_UserId] ON [MedicalRecords] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_MedicalRecordStatuses_StatusCode] ON [MedicalRecordStatuses] ([StatusCode]);
GO


CREATE UNIQUE INDEX [IX_Medicines_MedicineCode] ON [Medicines] ([MedicineCode]);
GO


CREATE INDEX [IX_Patients_FullName] ON [Patients] ([FullName]);
GO


CREATE UNIQUE INDEX [IX_Patients_IdCard] ON [Patients] ([IdCard]);
GO


CREATE UNIQUE INDEX [IX_Patients_PatientCode] ON [Patients] ([PatientCode]);
GO


CREATE INDEX [IX_PrescriptionDetails_MedicineId] ON [PrescriptionDetails] ([MedicineId]);
GO


CREATE UNIQUE INDEX [IX_PrescriptionDetails_PrescriptionId_MedicineId] ON [PrescriptionDetails] ([PrescriptionId], [MedicineId]);
GO


CREATE INDEX [IX_Prescriptions_DoctorId] ON [Prescriptions] ([DoctorId]);
GO


CREATE UNIQUE INDEX [IX_Prescriptions_PrescriptionCode] ON [Prescriptions] ([PrescriptionCode]);
GO


CREATE INDEX [IX_Prescriptions_PrescriptionStatus] ON [Prescriptions] ([PrescriptionStatus]);
GO


CREATE UNIQUE INDEX [IX_Prescriptions_RecordId] ON [Prescriptions] ([RecordId]);
GO


CREATE INDEX [IX_Prescriptions_SignatureStatus] ON [Prescriptions] ([SignatureStatus]);
GO


CREATE UNIQUE INDEX [IX_RecordSymptoms_RecordId_SymptomId] ON [RecordSymptoms] ([RecordId], [SymptomId]);
GO


CREATE INDEX [IX_RecordSymptoms_SymptomId] ON [RecordSymptoms] ([SymptomId]);
GO


CREATE UNIQUE INDEX [IX_RefreshTokens_Token] ON [RefreshTokens] ([Token]);
GO


CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_Roles_RoleName] ON [Roles] ([RoleName]);
GO


CREATE UNIQUE INDEX [IX_Symptoms_SymptomCode] ON [Symptoms] ([SymptomCode]) WHERE [SymptomCode] IS NOT NULL;
GO


CREATE UNIQUE INDEX [IX_Symptoms_SymptomName] ON [Symptoms] ([SymptomName]);
GO


CREATE INDEX [IX_SystemLogs_ActionId] ON [SystemLogs] ([ActionId]);
GO


CREATE INDEX [IX_SystemLogs_CreatedAt] ON [SystemLogs] ([CreatedAt]);
GO


CREATE INDEX [IX_SystemLogs_UserId] ON [SystemLogs] ([UserId]);
GO


CREATE INDEX [IX_SystemLogs_UserId_CreatedAt] ON [SystemLogs] ([UserId], [CreatedAt]);
GO


CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO


CREATE INDEX [IX_Users_RoleId] ON [Users] ([RoleId]);
GO


CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
GO


