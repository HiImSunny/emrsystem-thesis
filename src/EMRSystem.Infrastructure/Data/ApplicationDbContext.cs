using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private const string SeedEncryptionKey = "<REDACTED_AES_ENCRYPTION_KEY>";

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Configuration handled in Program.cs
    }

    // Auth & System
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<LogAction> LogActions { get; set; }
    public DbSet<SystemLog> SystemLogs { get; set; }
    public DbSet<SystemSetting> SystemSettings { get; set; }

    // Clinical
    public DbSet<Department> Departments { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<AppointmentStatus> AppointmentStatuses { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    // Medical Records & AI
    public DbSet<MedicalRecordStatus> MedicalRecordStatuses { get; set; }
    public DbSet<Symptom> Symptoms { get; set; }
    public DbSet<Disease> Diseases { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }
    public DbSet<RecordSymptom> RecordSymptoms { get; set; }
    public DbSet<AISuggestion> AISuggestions { get; set; }
    public DbSet<AIFeedback> AIFeedbacks { get; set; }

    // Prescriptions
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Username).HasColumnType("varchar(50)");
            entity.Property(e => e.PasswordHash).HasColumnType("varchar(255)");
            entity.Property(e => e.FullName).HasColumnType("nvarchar(100)");
            entity.Property(e => e.Email).HasColumnType("varchar(100)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.LastLoginAt).HasColumnType("datetime");

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique().HasFilter(null);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(e => e.Token).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LogAction>(entity =>
        {
            entity.HasIndex(e => e.ActionCode).IsUnique();
        });

        modelBuilder.Entity<SystemLog>(entity =>
        {
            entity.Property(e => e.TableName).HasColumnType("nvarchar(100)");
            entity.Property(e => e.OldValue).HasColumnType("nvarchar(max)");
            entity.Property(e => e.NewValue).HasColumnType("nvarchar(max)");
            entity.Property(e => e.IpAddress).HasColumnType("varchar(50)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ActionId);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.UserId, e.CreatedAt });

            entity.HasOne(e => e.User)
                .WithMany(u => u.SystemLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.LogAction)
                .WithMany(a => a.SystemLogs)
                .HasForeignKey(e => e.ActionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.Property(e => e.SettingKey).HasColumnType("varchar(100)");
            entity.Property(e => e.SettingValue).HasColumnType("nvarchar(max)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.DepartmentName).HasColumnType("nvarchar(100)");
            entity.Property(e => e.Description).HasColumnType("nvarchar(500)");

            entity.HasIndex(e => e.DepartmentName).IsUnique();
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.Property(e => e.DoctorCode).HasColumnType("varchar(10)");
            entity.Property(e => e.FullName).HasColumnType("nvarchar(100)");
            entity.Property(e => e.Specialty).HasColumnType("nvarchar(100)");
            entity.Property(e => e.LicenseNumber).HasColumnType("varchar(50)");

            entity.HasIndex(e => e.DoctorCode).IsUnique();
            entity.HasIndex(e => e.LicenseNumber).IsUnique().HasFilter(null);
            entity.HasIndex(e => e.UserId).IsUnique().HasFilter(null);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Doctors)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.Property(e => e.PatientCode).HasColumnType("varchar(10)");
            entity.Property(e => e.FullName).HasColumnType("nvarchar(100)");
            entity.Property(e => e.DateOfBirth).HasColumnType("date");
            entity.Property(e => e.Gender).HasColumnType("nvarchar(10)");
            entity.Property(e => e.IdCard).HasColumnType("varchar(255)");
            entity.Property(e => e.Phone).HasColumnType("varchar(255)");
            entity.Property(e => e.Address).HasColumnType("nvarchar(255)");
            entity.Property(e => e.MedicalHistory).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Allergies).HasColumnType("nvarchar(500)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasIndex(e => e.PatientCode).IsUnique();
            entity.HasIndex(e => e.IdCard).IsUnique().HasFilter(null);
            entity.HasIndex(e => e.FullName);
        });

        modelBuilder.Entity<AppointmentStatus>(entity =>
        {
            entity.Property(e => e.StatusCode).HasColumnType("varchar(30)");
            entity.Property(e => e.StatusName).HasColumnType("nvarchar(50)");

            entity.HasIndex(e => e.StatusCode).IsUnique();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.Property(e => e.AppointmentDate).HasColumnType("datetime");
            entity.Property(e => e.Reason).HasColumnType("nvarchar(500)");
            entity.Property(e => e.Note).HasColumnType("nvarchar(500)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasIndex(e => e.PatientId);
            entity.HasIndex(e => e.DoctorId);
            entity.HasIndex(e => e.StatusId);
            entity.HasIndex(e => e.AppointmentDate);
            entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate });
            entity.HasIndex(e => new { e.PatientId, e.AppointmentDate });

            entity.HasOne(e => e.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.Appointments)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MedicalRecordStatus>(entity =>
        {
            entity.HasIndex(e => e.StatusCode).IsUnique();
        });

        modelBuilder.Entity<Symptom>(entity =>
        {
            entity.HasIndex(e => e.SymptomName).IsUnique();
            entity.HasIndex(e => e.SymptomCode).IsUnique();
        });

        modelBuilder.Entity<Disease>(entity =>
        {
            entity.HasIndex(e => e.Icd10Code).IsUnique();
        });

        modelBuilder.Entity<MedicalRecord>(entity =>
        {
            entity.HasIndex(e => e.RecordCode).IsUnique();

            entity.HasOne(e => e.Patient)
                .WithMany(p => p.MedicalRecords)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Disease)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(e => e.DiseaseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.MedicalRecords)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecordSymptom>(entity =>
        {
            entity.HasIndex(e => new { e.RecordId, e.SymptomId }).IsUnique();

            entity.HasOne(e => e.MedicalRecord)
                .WithMany(m => m.RecordSymptoms)
                .HasForeignKey(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Symptom)
                .WithMany(s => s.RecordSymptoms)
                .HasForeignKey(e => e.SymptomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AISuggestion>(entity =>
        {
            entity.HasIndex(e => e.RecordId).IsUnique();

            entity.HasOne(e => e.MedicalRecord)
                .WithOne(m => m.AISuggestion)
                .HasForeignKey<AISuggestion>(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AIFeedback>(entity =>
        {
            entity.HasIndex(e => e.SuggestionId).IsUnique();

            entity.HasOne(e => e.AISuggestion)
                .WithOne(s => s.AIFeedback)
                .HasForeignKey<AIFeedback>(e => e.SuggestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                .WithMany()
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ActualDisease)
                .WithMany(d => d.AIFeedbacks)
                .HasForeignKey(e => e.ActualDiseaseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.HasIndex(e => e.MedicineCode).IsUnique();
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasIndex(e => e.PrescriptionCode).IsUnique();
            entity.HasIndex(e => e.RecordId).IsUnique();
            entity.HasIndex(e => e.PrescriptionStatus);
            entity.HasIndex(e => e.SignatureStatus);

            entity.HasOne(e => e.MedicalRecord)
                .WithOne(m => m.Prescription)
                .HasForeignKey<Prescription>(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                .WithMany()
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PrescriptionDetail>(entity =>
        {
            entity.HasIndex(e => new { e.PrescriptionId, e.MedicineId }).IsUnique();

            entity.HasOne(e => e.Prescription)
                .WithMany(p => p.PrescriptionDetails)
                .HasForeignKey(e => e.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Medicine)
                .WithMany(m => m.PrescriptionDetails)
                .HasForeignKey(e => e.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        const string passwordHash = "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.";

        modelBuilder.Entity<Role>().HasData(BuildSeedRoles());
        modelBuilder.Entity<LogAction>().HasData(BuildSeedLogActions());
        modelBuilder.Entity<User>().HasData(BuildSeedUsers(passwordHash));
        modelBuilder.Entity<Department>().HasData(BuildSeedDepartments());
        modelBuilder.Entity<Doctor>().HasData(BuildSeedDoctors());
        modelBuilder.Entity<AppointmentStatus>().HasData(BuildSeedAppointmentStatuses());
        modelBuilder.Entity<MedicalRecordStatus>().HasData(BuildSeedMedicalRecordStatuses());
        modelBuilder.Entity<Symptom>().HasData(BuildSeedSymptoms());
        modelBuilder.Entity<Disease>().HasData(BuildSeedDiseases());
        modelBuilder.Entity<Medicine>().HasData(BuildSeedMedicines());
        modelBuilder.Entity<Patient>().HasData(BuildSeedPatients());
        modelBuilder.Entity<Appointment>().HasData(BuildSeedAppointments());
        modelBuilder.Entity<MedicalRecord>().HasData(BuildSeedMedicalRecords());
        modelBuilder.Entity<RecordSymptom>().HasData(BuildSeedRecordSymptoms());
        modelBuilder.Entity<AISuggestion>().HasData(BuildSeedAiSuggestions());
        modelBuilder.Entity<AIFeedback>().HasData(BuildSeedAiFeedbacks());
        modelBuilder.Entity<Prescription>().HasData(BuildSeedPrescriptions());
        modelBuilder.Entity<PrescriptionDetail>().HasData(BuildSeedPrescriptionDetails());
        modelBuilder.Entity<SystemLog>().HasData(BuildSeedSystemLogs());
    }

    private static Role[] BuildSeedRoles()
    {
        var createdAt = new DateTime(2026, 1, 5, 1, 0, 0, DateTimeKind.Utc);

        return
        [
            new Role { RoleId = 1, RoleName = "Admin", Description = "Quan tri van hanh toan bo he thong EMR", CreatedAt = createdAt },
            new Role { RoleId = 2, RoleName = "Doctor", Description = "Bac si tham kham, lap benh an va ke don", CreatedAt = createdAt.AddMinutes(5) },
            new Role { RoleId = 3, RoleName = "Receptionist", Description = "Nhan vien tiep don, tao lich hen va ho so tiep nhan", CreatedAt = createdAt.AddMinutes(10) }
        ];
    }

    private static LogAction[] BuildSeedLogActions()
    {
        var createdAt = new DateTime(2026, 1, 5, 1, 30, 0, DateTimeKind.Utc);

        return
        [
            new LogAction { ActionId = 1, ActionCode = "LOGIN", ActionName = "Dang nhap", Description = "Ghi nhan phien dang nhap vao he thong", CreatedAt = createdAt },
            new LogAction { ActionId = 2, ActionCode = "CREATE", ActionName = "Tao moi", Description = "Tao moi benh nhan, lich hen hoac benh an", CreatedAt = createdAt.AddMinutes(3) },
            new LogAction { ActionId = 3, ActionCode = "UPDATE", ActionName = "Cap nhat", Description = "Cap nhat thong tin nghiep vu hoac du lieu benh an", CreatedAt = createdAt.AddMinutes(6) },
            new LogAction { ActionId = 4, ActionCode = "DELETE", ActionName = "Xoa", Description = "Xoa mem hoac vo hieu hoa du lieu", CreatedAt = createdAt.AddMinutes(9) },
            new LogAction { ActionId = 5, ActionCode = "BACKUP", ActionName = "Sao luu", Description = "Sao luu du lieu he thong dinh ky", CreatedAt = createdAt.AddMinutes(12) },
            new LogAction { ActionId = 6, ActionCode = "RESTORE", ActionName = "Khoi phuc", Description = "Khoi phuc du lieu tu ban sao luu", CreatedAt = createdAt.AddMinutes(15) }
        ];
    }

    private static User[] BuildSeedUsers(string passwordHash)
    {
        var createdAt = new DateTime(2026, 1, 8, 1, 0, 0, DateTimeKind.Utc);

        return
        [
            new User { UserId = 1, Username = "admin_khang", PasswordHash = passwordHash, FullName = "Luong Duy Khang", Email = "khang.admin@emr.vn", RoleId = 1, IsActive = true, CreatedAt = createdAt, LastLoginAt = new DateTime(2026, 5, 14, 0, 40, 0, DateTimeKind.Utc) },
            new User { UserId = 2, Username = "doctor_nguyen", PasswordHash = passwordHash, FullName = "BS. Nguyen Minh An", Email = "nguyen.minhan@emr.vn", RoleId = 2, IsActive = true, CreatedAt = createdAt.AddDays(1), LastLoginAt = new DateTime(2026, 5, 13, 23, 10, 0, DateTimeKind.Utc) },
            new User { UserId = 3, Username = "doctor_tranbao", PasswordHash = passwordHash, FullName = "BS. Tran Quoc Bao", Email = "tran.quocbao@emr.vn", RoleId = 2, IsActive = true, CreatedAt = createdAt.AddDays(2), LastLoginAt = new DateTime(2026, 5, 13, 22, 50, 0, DateTimeKind.Utc) },
            new User { UserId = 4, Username = "doctor_lethuha", PasswordHash = passwordHash, FullName = "BS. Le Thu Ha", Email = "le.thuha@emr.vn", RoleId = 2, IsActive = true, CreatedAt = createdAt.AddDays(3), LastLoginAt = new DateTime(2026, 5, 13, 21, 55, 0, DateTimeKind.Utc) },
            new User { UserId = 5, Username = "doctor_phamlong", PasswordHash = passwordHash, FullName = "BS. Pham Duc Long", Email = "pham.duclong@emr.vn", RoleId = 2, IsActive = true, CreatedAt = createdAt.AddDays(4), LastLoginAt = new DateTime(2026, 5, 13, 20, 40, 0, DateTimeKind.Utc) },
            new User { UserId = 6, Username = "doctor_vohaiyen", PasswordHash = passwordHash, FullName = "BS. Vo Hai Yen", Email = "vo.haiyen@emr.vn", RoleId = 2, IsActive = true, CreatedAt = createdAt.AddDays(5), LastLoginAt = new DateTime(2026, 5, 13, 20, 15, 0, DateTimeKind.Utc) },
            new User { UserId = 7, Username = "receptionist_tran", PasswordHash = passwordHash, FullName = "Tran Thi Binh", Email = "tran.binh@emr.vn", RoleId = 3, IsActive = true, CreatedAt = createdAt.AddDays(6), LastLoginAt = new DateTime(2026, 5, 13, 23, 25, 0, DateTimeKind.Utc) },
            new User { UserId = 8, Username = "receptionist_ngoc", PasswordHash = passwordHash, FullName = "Phan Bao Ngoc", Email = "phan.baongoc@emr.vn", RoleId = 3, IsActive = true, CreatedAt = createdAt.AddDays(7), LastLoginAt = new DateTime(2026, 5, 13, 22, 5, 0, DateTimeKind.Utc) },
            new User { UserId = 9, Username = "receptionist_nam", PasswordHash = passwordHash, FullName = "Dang Hoai Nam", Email = "dang.hoainam@emr.vn", RoleId = 3, IsActive = true, CreatedAt = createdAt.AddDays(8), LastLoginAt = new DateTime(2026, 5, 13, 21, 30, 0, DateTimeKind.Utc) },
            new User { UserId = 10, Username = "receptionist_linh", PasswordHash = passwordHash, FullName = "Ho Khanh Linh", Email = "ho.khanhlinh@emr.vn", RoleId = 3, IsActive = true, CreatedAt = createdAt.AddDays(9), LastLoginAt = new DateTime(2026, 5, 13, 21, 5, 0, DateTimeKind.Utc) },
            new User { UserId = 11, Username = "receptionist_han", PasswordHash = passwordHash, FullName = "Bui Gia Han", Email = "bui.giahan@emr.vn", RoleId = 3, IsActive = true, CreatedAt = createdAt.AddDays(10), LastLoginAt = new DateTime(2026, 5, 13, 20, 55, 0, DateTimeKind.Utc) }
        ];
    }

    private static Department[] BuildSeedDepartments()
    {
        return
        [
            new Department { DepartmentId = 1, DepartmentName = "Khoa Noi", Description = "Theo doi benh man tinh, noi tong quat va dieu tri noi khoa", IsActive = true },
            new Department { DepartmentId = 2, DepartmentName = "Khoa Ngoai", Description = "Kham ngoai tong quat, vet thuong phan mem va theo doi sau thu thuat", IsActive = true },
            new Department { DepartmentId = 3, DepartmentName = "Khoa Nhi", Description = "Cham soc tre em, sot siu viem hong va benh ly ho hap nhi", IsActive = true },
            new Department { DepartmentId = 4, DepartmentName = "Khoa Tim mach", Description = "Tang huyet ap, roi loan nhip va theo doi benh mach vanh", IsActive = true },
            new Department { DepartmentId = 5, DepartmentName = "Khoa Than kinh", Description = "Dau dau, chong mat, te yeu chi va cac benh ly than kinh noi khoa", IsActive = true }
        ];
    }

    private static Doctor[] BuildSeedDoctors()
    {
        return
        [
            new Doctor { DoctorId = 1, DoctorCode = "BS000001", FullName = "BS. Nguyen Minh An", Specialty = "Noi khoa tong quat", LicenseNumber = "BS-260001", DepartmentId = 1, UserId = 2, IsActive = true },
            new Doctor { DoctorId = 2, DoctorCode = "BS000002", FullName = "BS. Tran Quoc Bao", Specialty = "Ngoai khoa tong quat", LicenseNumber = "BS-260002", DepartmentId = 2, UserId = 3, IsActive = true },
            new Doctor { DoctorId = 3, DoctorCode = "BS000003", FullName = "BS. Le Thu Ha", Specialty = "Nhi ho hap", LicenseNumber = "BS-260003", DepartmentId = 3, UserId = 4, IsActive = true },
            new Doctor { DoctorId = 4, DoctorCode = "BS000004", FullName = "BS. Pham Duc Long", Specialty = "Tim mach can thiep", LicenseNumber = "BS-260004", DepartmentId = 4, UserId = 5, IsActive = true },
            new Doctor { DoctorId = 5, DoctorCode = "BS000005", FullName = "BS. Vo Hai Yen", Specialty = "Than kinh noi khoa", LicenseNumber = "BS-260005", DepartmentId = 5, UserId = 6, IsActive = true }
        ];
    }

    private static AppointmentStatus[] BuildSeedAppointmentStatuses()
    {
        return
        [
            new AppointmentStatus { StatusId = 1, StatusCode = "PENDING", StatusName = "Cho xac nhan", SortOrder = 1 },
            new AppointmentStatus { StatusId = 2, StatusCode = "CONFIRMED", StatusName = "Da xac nhan", SortOrder = 2 },
            new AppointmentStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Hoan thanh", SortOrder = 3 },
            new AppointmentStatus { StatusId = 4, StatusCode = "CANCELLED", StatusName = "Da huy", SortOrder = 4 },
            new AppointmentStatus { StatusId = 5, StatusCode = "NO_SHOW", StatusName = "Khong den", SortOrder = 5 }
        ];
    }

    private static MedicalRecordStatus[] BuildSeedMedicalRecordStatuses()
    {
        return
        [
            new MedicalRecordStatus { StatusId = 1, StatusCode = "DRAFT", StatusName = "Nhap", SortOrder = 1 },
            new MedicalRecordStatus { StatusId = 2, StatusCode = "IN_PROGRESS", StatusName = "Dang kham", SortOrder = 2 },
            new MedicalRecordStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Hoan thanh", SortOrder = 3 },
            new MedicalRecordStatus { StatusId = 4, StatusCode = "ARCHIVED", StatusName = "Luu tru", SortOrder = 4 }
        ];
    }

    private static Symptom[] BuildSeedSymptoms()
    {
        return
        [
            new Symptom { SymptomId = 1, SymptomCode = "SYM001", SymptomName = "Sot", Description = "Than nhiet tang, co the kem met moi va on lanh." },
            new Symptom { SymptomId = 2, SymptomCode = "SYM002", SymptomName = "Ho", Description = "Ho khan hoac ho co dom keo dai." },
            new Symptom { SymptomId = 3, SymptomCode = "SYM003", SymptomName = "Kho tho", Description = "Cam giac thieu hoi, tho nhanh hoac tho gang suc." },
            new Symptom { SymptomId = 4, SymptomCode = "SYM004", SymptomName = "Dau nguc", Description = "Dau tuc nguc, co the lan vai trai hoac lung." },
            new Symptom { SymptomId = 5, SymptomCode = "SYM005", SymptomName = "Dau dau", Description = "Dau am i hoac giat tung con vung dau." },
            new Symptom { SymptomId = 6, SymptomCode = "SYM006", SymptomName = "Chong mat", Description = "Hoa mat, quay cuong, de mat thang bang." },
            new Symptom { SymptomId = 7, SymptomCode = "SYM007", SymptomName = "Dau bung", Description = "Dau vung thuong vi, quanh ron hoac ha vi." },
            new Symptom { SymptomId = 8, SymptomCode = "SYM008", SymptomName = "Buon non", Description = "Co cam giac non nao hoac non thuc su." },
            new Symptom { SymptomId = 9, SymptomCode = "SYM009", SymptomName = "Tieu chay", Description = "Di ngoai phan long nhieu lan trong ngay." },
            new Symptom { SymptomId = 10, SymptomCode = "SYM010", SymptomName = "Dau khop", Description = "Dau khi van dong, cung khop vao buoi sang." },
            new Symptom { SymptomId = 11, SymptomCode = "SYM011", SymptomName = "Phat ban", Description = "Noi san do, ngua hoac kich ung tren da." },
            new Symptom { SymptomId = 12, SymptomCode = "SYM012", SymptomName = "Kho ngu", Description = "Ngu khong sau, thuc giac nhieu lan trong dem." },
            new Symptom { SymptomId = 13, SymptomCode = "SYM013", SymptomName = "Dau hong", Description = "Rat hong, dau tang khi nuot hoac noi." },
            new Symptom { SymptomId = 14, SymptomCode = "SYM014", SymptomName = "So mui", Description = "Chay nuoc mui hoac nghet mui keo dai." },
            new Symptom { SymptomId = 15, SymptomCode = "SYM015", SymptomName = "Met moi", Description = "Cam giac ue oai, giam suc lam viec va sinh hoat." },
            new Symptom { SymptomId = 16, SymptomCode = "SYM016", SymptomName = "Khat nuoc", Description = "Khat nhieu hon binh thuong, phai uong nuoc lien tuc." },
            new Symptom { SymptomId = 17, SymptomCode = "SYM017", SymptomName = "Tieu nhieu lan", Description = "Di tieu nhieu lan trong ngay hoac ve dem." },
            new Symptom { SymptomId = 18, SymptomCode = "SYM018", SymptomName = "Tieu buot", Description = "Dau rat hoac kho chiu khi di tieu." },
            new Symptom { SymptomId = 19, SymptomCode = "SYM019", SymptomName = "Phu chan", Description = "Sung ne vung cang chan hoac co chan." },
            new Symptom { SymptomId = 20, SymptomCode = "SYM020", SymptomName = "O nong", Description = "Nong rat sau xuong uc, tang sau an hoac khi nam." },
            new Symptom { SymptomId = 21, SymptomCode = "SYM021", SymptomName = "Ngua da", Description = "Ngua dai dang hoac tung con tren da." },
            new Symptom { SymptomId = 22, SymptomCode = "SYM022", SymptomName = "Dau moi co", Description = "Dau nhuc co toan than hoac khu tru." },
            new Symptom { SymptomId = 23, SymptomCode = "SYM023", SymptomName = "Chan an", Description = "An kem, khong thay ngon mieng." },
            new Symptom { SymptomId = 24, SymptomCode = "SYM024", SymptomName = "On lanh", Description = "Cam giac lanh run, ret du nhiet do moi truong binh thuong." },
            new Symptom { SymptomId = 25, SymptomCode = "SYM025", SymptomName = "Kho khe", Description = "Tho ra co tieng rit hoac ran ngay." }
        ];
    }

    private static Disease[] BuildSeedDiseases()
    {
        return
        [
            new Disease { DiseaseId = 1, Icd10Code = "J06.9", DiseaseName = "Nhiem trung duong ho hap tren", DiseaseNameEn = "Upper respiratory tract infection", Category = "Ho hap", Description = "Thuong gap khi thay doi thoi tiet, co sot nhe, ho va dau hong." },
            new Disease { DiseaseId = 2, Icd10Code = "I10", DiseaseName = "Tang huyet ap nguyen phat", DiseaseNameEn = "Essential hypertension", Category = "Tim mach", Description = "Can theo doi huyet ap tai nha va tuan thu thuoc deu." },
            new Disease { DiseaseId = 3, Icd10Code = "E11.9", DiseaseName = "Dai thao duong type 2", DiseaseNameEn = "Type 2 diabetes mellitus", Category = "Noi tiet", Description = "Can kiem soat duong huyet, che do an va van dong." },
            new Disease { DiseaseId = 4, Icd10Code = "K29.7", DiseaseName = "Viem da day", DiseaseNameEn = "Gastritis", Category = "Tieu hoa", Description = "Hay tai phat khi bo bua, an cay nong hoac su dung ca phe." },
            new Disease { DiseaseId = 5, Icd10Code = "J18.9", DiseaseName = "Viem phoi", DiseaseNameEn = "Pneumonia", Category = "Ho hap", Description = "Can theo doi sat ho, sot, SpO2 va dap ung khang sinh." },
            new Disease { DiseaseId = 6, Icd10Code = "G43.9", DiseaseName = "Dau nua dau", DiseaseNameEn = "Migraine", Category = "Than kinh", Description = "Thuong khoi phat khi thieu ngu, cang thang hoac bo bua." },
            new Disease { DiseaseId = 7, Icd10Code = "L20.9", DiseaseName = "Viem da co dia", DiseaseNameEn = "Atopic dermatitis", Category = "Da lieu", Description = "Can duong am da, tranh xa phong co mui manh va tac nhan kich ung." },
            new Disease { DiseaseId = 8, Icd10Code = "M17.9", DiseaseName = "Thoai hoa khop goi", DiseaseNameEn = "Knee osteoarthritis", Category = "Co xuong khop", Description = "Phu hop dieu tri bao ton, kiem soat can nang va tap phuc hoi." },
            new Disease { DiseaseId = 9, Icd10Code = "A09", DiseaseName = "Viem da day ruot cap", DiseaseNameEn = "Acute gastroenteritis", Category = "Tieu hoa", Description = "De gay mat nuoc, can bu dien giai som." },
            new Disease { DiseaseId = 10, Icd10Code = "N39.0", DiseaseName = "Nhiem trung tiet nieu", DiseaseNameEn = "Urinary tract infection", Category = "Tiet nieu", Description = "Can uong nhieu nuoc, dieu tri du khang sinh va tai kham neu tai phat." }
        ];
    }

    private static Medicine[] BuildSeedMedicines()
    {
        return
        [
            new Medicine { MedicineId = 1, MedicineCode = "MED001", MedicineName = "Paracetamol", ActiveIngredient = "Paracetamol", Strength = "500 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "DHG Pharma", IsActive = true },
            new Medicine { MedicineId = 2, MedicineCode = "MED002", MedicineName = "Amoxicillin", ActiveIngredient = "Amoxicillin", Strength = "500 mg", DosageForm = "Vien nang cung", Unit = "viên", Manufacturer = "Imexpharm", IsActive = true },
            new Medicine { MedicineId = 3, MedicineCode = "MED003", MedicineName = "Losartan", ActiveIngredient = "Losartan potassium", Strength = "50 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Pymepharco", IsActive = true },
            new Medicine { MedicineId = 4, MedicineCode = "MED004", MedicineName = "Metformin", ActiveIngredient = "Metformin hydrochloride", Strength = "500 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Domesco", IsActive = true },
            new Medicine { MedicineId = 5, MedicineCode = "MED005", MedicineName = "Omeprazole", ActiveIngredient = "Omeprazole", Strength = "20 mg", DosageForm = "Vien nang", Unit = "viên", Manufacturer = "Traphaco", IsActive = true },
            new Medicine { MedicineId = 6, MedicineCode = "MED006", MedicineName = "Salbutamol", ActiveIngredient = "Salbutamol", Strength = "100 mcg/lieu", DosageForm = "Thuoc hit khi dung", Unit = "bình", Manufacturer = "GSK", IsActive = true },
            new Medicine { MedicineId = 7, MedicineCode = "MED007", MedicineName = "Cefuroxime", ActiveIngredient = "Cefuroxime", Strength = "500 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "SaviPharm", IsActive = true },
            new Medicine { MedicineId = 8, MedicineCode = "MED008", MedicineName = "Loratadine", ActiveIngredient = "Loratadine", Strength = "10 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "STADA", IsActive = true },
            new Medicine { MedicineId = 9, MedicineCode = "MED009", MedicineName = "Oresol", ActiveIngredient = "Dien giai oresol", Strength = "27.9 g", DosageForm = "Bot pha uong", Unit = "gói", Manufacturer = "OPV", IsActive = true },
            new Medicine { MedicineId = 10, MedicineCode = "MED010", MedicineName = "Meloxicam", ActiveIngredient = "Meloxicam", Strength = "7.5 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 11, MedicineCode = "MED011", MedicineName = "Atorvastatin", ActiveIngredient = "Atorvastatin", Strength = "20 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Boston Pharma", IsActive = true },
            new Medicine { MedicineId = 12, MedicineCode = "MED012", MedicineName = "Nitrofurantoin", ActiveIngredient = "Nitrofurantoin", Strength = "100 mg", DosageForm = "Vien nang", Unit = "viên", Manufacturer = "Vidipha", IsActive = true },
            new Medicine { MedicineId = 13, MedicineCode = "MED013", MedicineName = "Amlodipine", ActiveIngredient = "Amlodipine", Strength = "5 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Hataphar", IsActive = true },
            new Medicine { MedicineId = 14, MedicineCode = "MED014", MedicineName = "Perindopril", ActiveIngredient = "Perindopril arginine", Strength = "5 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Servier", IsActive = true },
            new Medicine { MedicineId = 15, MedicineCode = "MED015", MedicineName = "Bisoprolol", ActiveIngredient = "Bisoprolol fumarate", Strength = "5 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Hasan", IsActive = true },
            new Medicine { MedicineId = 16, MedicineCode = "MED016", MedicineName = "Clopidogrel", ActiveIngredient = "Clopidogrel", Strength = "75 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Stellapharm", IsActive = true },
            new Medicine { MedicineId = 17, MedicineCode = "MED017", MedicineName = "Aspirin", ActiveIngredient = "Acetylsalicylic acid", Strength = "81 mg", DosageForm = "Vien nen bao tan ruot", Unit = "viên", Manufacturer = "Bayer", IsActive = true },
            new Medicine { MedicineId = 18, MedicineCode = "MED018", MedicineName = "Furosemide", ActiveIngredient = "Furosemide", Strength = "40 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 19, MedicineCode = "MED019", MedicineName = "Spironolactone", ActiveIngredient = "Spironolactone", Strength = "25 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Sanofi", IsActive = true },
            new Medicine { MedicineId = 20, MedicineCode = "MED020", MedicineName = "Insulin glargine", ActiveIngredient = "Insulin glargine", Strength = "100 IU/ml", DosageForm = "But tiem", Unit = "bút", Manufacturer = "Sanofi", IsActive = true },
            new Medicine { MedicineId = 21, MedicineCode = "MED021", MedicineName = "Gliclazide MR", ActiveIngredient = "Gliclazide", Strength = "30 mg", DosageForm = "Vien phong thich keo dai", Unit = "viên", Manufacturer = "Servier", IsActive = true },
            new Medicine { MedicineId = 22, MedicineCode = "MED022", MedicineName = "Pantoprazole", ActiveIngredient = "Pantoprazole", Strength = "40 mg", DosageForm = "Vien nen bao tan ruot", Unit = "viên", Manufacturer = "Meyer-BPC", IsActive = true },
            new Medicine { MedicineId = 23, MedicineCode = "MED023", MedicineName = "Sucralfate", ActiveIngredient = "Sucralfate", Strength = "1 g", DosageForm = "Hon dich uong", Unit = "gói", Manufacturer = "United Pharma", IsActive = true },
            new Medicine { MedicineId = 24, MedicineCode = "MED024", MedicineName = "Domperidone", ActiveIngredient = "Domperidone", Strength = "10 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "OPV", IsActive = true },
            new Medicine { MedicineId = 25, MedicineCode = "MED025", MedicineName = "Zinc sulfate", ActiveIngredient = "Zinc sulfate", Strength = "20 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Nam Ha Pharma", IsActive = true },
            new Medicine { MedicineId = 26, MedicineCode = "MED026", MedicineName = "Azithromycin", ActiveIngredient = "Azithromycin", Strength = "500 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Domesco", IsActive = true },
            new Medicine { MedicineId = 27, MedicineCode = "MED027", MedicineName = "Levofloxacin", ActiveIngredient = "Levofloxacin", Strength = "500 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "CPC1", IsActive = true },
            new Medicine { MedicineId = 28, MedicineCode = "MED028", MedicineName = "Cefixime", ActiveIngredient = "Cefixime", Strength = "200 mg", DosageForm = "Vien nang", Unit = "viên", Manufacturer = "TV Pharm", IsActive = true },
            new Medicine { MedicineId = 29, MedicineCode = "MED029", MedicineName = "Acetylcysteine", ActiveIngredient = "Acetylcysteine", Strength = "200 mg", DosageForm = "Bot pha uong", Unit = "gói", Manufacturer = "DHG Pharma", IsActive = true },
            new Medicine { MedicineId = 30, MedicineCode = "MED030", MedicineName = "Dextromethorphan", ActiveIngredient = "Dextromethorphan hydrobromide", Strength = "15 mg/5 ml", DosageForm = "Siro", Unit = "chai", Manufacturer = "OPV", IsActive = true },
            new Medicine { MedicineId = 31, MedicineCode = "MED031", MedicineName = "Cetirizine", ActiveIngredient = "Cetirizine", Strength = "10 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "US Pharma USA", IsActive = true },
            new Medicine { MedicineId = 32, MedicineCode = "MED032", MedicineName = "Chlorpheniramine", ActiveIngredient = "Chlorpheniramine maleate", Strength = "4 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 33, MedicineCode = "MED033", MedicineName = "Methylprednisolone", ActiveIngredient = "Methylprednisolone", Strength = "16 mg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Pfizer", IsActive = true },
            new Medicine { MedicineId = 34, MedicineCode = "MED034", MedicineName = "Hydrocortisone", ActiveIngredient = "Hydrocortisone", Strength = "1%", DosageForm = "Kem boi da", Unit = "tuýp", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 35, MedicineCode = "MED035", MedicineName = "Clotrimazole", ActiveIngredient = "Clotrimazole", Strength = "1%", DosageForm = "Kem boi da", Unit = "tuýp", Manufacturer = "Bayer", IsActive = true },
            new Medicine { MedicineId = 36, MedicineCode = "MED036", MedicineName = "Calamine lotion", ActiveIngredient = "Calamine", Strength = "100 ml", DosageForm = "Dung dich boi da", Unit = "chai", Manufacturer = "Rohto", IsActive = true },
            new Medicine { MedicineId = 37, MedicineCode = "MED037", MedicineName = "Diclofenac gel", ActiveIngredient = "Diclofenac diethylamine", Strength = "1%", DosageForm = "Gel boi ngoai da", Unit = "tuýp", Manufacturer = "Novartis", IsActive = true },
            new Medicine { MedicineId = 38, MedicineCode = "MED038", MedicineName = "Eperisone", ActiveIngredient = "Eperisone hydrochloride", Strength = "50 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Abbott", IsActive = true },
            new Medicine { MedicineId = 39, MedicineCode = "MED039", MedicineName = "Calcium D3", ActiveIngredient = "Calcium carbonate + Vitamin D3", Strength = "500 mg + 200 IU", DosageForm = "Vien nhai", Unit = "viên", Manufacturer = "Sanofi", IsActive = true },
            new Medicine { MedicineId = 40, MedicineCode = "MED040", MedicineName = "Sat + Acid folic", ActiveIngredient = "Ferrous fumarate + Folic acid", Strength = "305 mg + 1 mg", DosageForm = "Vien nang", Unit = "viên", Manufacturer = "Phil Inter Pharma", IsActive = true },
            new Medicine { MedicineId = 41, MedicineCode = "MED041", MedicineName = "Vitamin B complex", ActiveIngredient = "Vitamin B1 + B6 + B12", Strength = "100 mg + 200 mg + 200 mcg", DosageForm = "Vien nen", Unit = "viên", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 42, MedicineCode = "MED042", MedicineName = "Natri clorid", ActiveIngredient = "Sodium chloride", Strength = "0.9%", DosageForm = "Dung dich tiem truyen", Unit = "chai", Manufacturer = "B.Braun", IsActive = true },
            new Medicine { MedicineId = 43, MedicineCode = "MED043", MedicineName = "Ceftriaxone", ActiveIngredient = "Ceftriaxone", Strength = "1 g", DosageForm = "Bot pha tiem", Unit = "lọ", Manufacturer = "Bidiphar", IsActive = true },
            new Medicine { MedicineId = 44, MedicineCode = "MED044", MedicineName = "Gentamicin", ActiveIngredient = "Gentamicin", Strength = "80 mg/2 ml", DosageForm = "Dung dich tiem", Unit = "ống", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 45, MedicineCode = "MED045", MedicineName = "Metronidazole", ActiveIngredient = "Metronidazole", Strength = "250 mg", DosageForm = "Vien nen bao phim", Unit = "viên", Manufacturer = "Imexpharm", IsActive = true },
            new Medicine { MedicineId = 46, MedicineCode = "MED046", MedicineName = "Mebendazole", ActiveIngredient = "Mebendazole", Strength = "500 mg", DosageForm = "Vien nhai", Unit = "viên", Manufacturer = "Mebiphar", IsActive = true },
            new Medicine { MedicineId = 47, MedicineCode = "MED047", MedicineName = "Loperamide", ActiveIngredient = "Loperamide hydrochloride", Strength = "2 mg", DosageForm = "Vien nang", Unit = "viên", Manufacturer = "Boston Pharma", IsActive = true },
            new Medicine { MedicineId = 48, MedicineCode = "MED048", MedicineName = "Lactulose", ActiveIngredient = "Lactulose", Strength = "10 g/15 ml", DosageForm = "Siro", Unit = "chai", Manufacturer = "Fresenius Kabi", IsActive = true },
            new Medicine { MedicineId = 49, MedicineCode = "MED049", MedicineName = "Budesonide", ActiveIngredient = "Budesonide", Strength = "200 mcg/lieu", DosageForm = "Thuoc hit", Unit = "bình", Manufacturer = "AstraZeneca", IsActive = true },
            new Medicine { MedicineId = 50, MedicineCode = "MED050", MedicineName = "Nuoc muoi sinh ly", ActiveIngredient = "Sodium chloride", Strength = "0.9%", DosageForm = "Dung dich nho mui", Unit = "chai", Manufacturer = "Vinh Phuc Pharma", IsActive = true }
        ];
    }

    private static Patient[] BuildSeedPatients()
    {
        var createdAt = new DateTime(2026, 2, 1, 1, 0, 0, DateTimeKind.Utc);
        var patientRows = new (string FullName, DateTime Dob, string Gender, string IdCard, string Phone, string Address, string? Allergies, string? History)[]
        {
            ("Nguyen Thi Lan Anh", new DateTime(1988, 2, 12), "Female", "079201000001", "0901000001", "45 Nguyen Du, Ben Nghe, Quan 1, TP.HCM", "Di ung penicillin", "Tang huyet ap 5 nam, da uong thuoc deu"),
            ("Le Van Binh", new DateTime(1975, 11, 3), "Male", "079201000002", "0901000002", "188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM", null, "Dai thao duong type 2, HbA1c dao dong"),
            ("Tran Hoai Thu", new DateTime(1996, 7, 24), "Female", "079201000003", "0901000003", "22 Quang Trung, Phuong 10, Go Vap, TP.HCM", "Di ung hai san", "Viem mui di ung moi khi doi mua"),
            ("Pham Quoc Dat", new DateTime(1982, 9, 18), "Male", "079201000004", "0901000004", "91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM", null, "Hut thuoc 10 nam, da giam con 5 dieu moi ngay"),
            ("Vo My Duyen", new DateTime(2001, 1, 9), "Female", "079201000005", "0901000005", "12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM", "Di ung bui", "Hen phe quan tu nho, mang theo binh xit khi can"),
            ("Hoang Gia Huy", new DateTime(2010, 5, 21), "Male", "079201000006", "0901000006", "7 Luong The Vinh, Son Ky, Tan Phu, TP.HCM", null, "Kham nhi dinh ky, the trang tot"),
            ("Bui Khanh Linh", new DateTime(1992, 12, 30), "Female", "079201000007", "0901000007", "63 Hoa Lan, Phuong 2, Phu Nhuan, TP.HCM", "Di ung my pham co mui", "Viem da co dia tai phat vung co va cang tay"),
            ("Dang Tuan Kiet", new DateTime(1968, 4, 16), "Male", "079201000008", "0901000008", "118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM", null, "Thoai hoa khop goi hai ben, di lai cham"),
            ("Phan Nhu Quynh", new DateTime(1985, 8, 8), "Female", "079201000009", "0901000009", "5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM", null, "Da cat tui mat nam 2023"),
            ("Do Minh Khoa", new DateTime(1999, 3, 14), "Male", "079201000010", "0901000010", "240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM", null, "Dau da day tai phat khi thuc khuya"),
            ("Nguyen Bao Tram", new DateTime(1979, 6, 2), "Female", "079201000011", "0901000011", "31 To Hien Thanh, Hiep Phu, Thu Duc, TP.HCM", null, "Roi loan lipid mau, tung bo thuoc 1 thang"),
            ("Le Anh Quan", new DateTime(1987, 10, 27), "Male", "079201000012", "0901000012", "66 Cao Thang, Phuong 4, Quan 10, TP.HCM", null, "Migraine 3 nam, tang khi cang thang"),
            ("Tran Gia Han", new DateTime(2016, 2, 19), "Female", "079201000013", "0901000013", "81 Tran Hung Dao, Phuong 2, Quan 5, TP.HCM", "Di ung tom cua", "Tre de viem hong khi hoc ca ngay trong phong lanh"),
            ("Pham Huu Nhan", new DateTime(1959, 1, 11), "Male", "079201000014", "0901000014", "142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM", null, "Tang huyet ap, benh mach vanh da dat stent nam 2022"),
            ("Vu Ngoc Mai", new DateTime(1994, 4, 5), "Female", "079201000015", "0901000015", "19 Dao Su Tich, Phuoc Kien, Nha Be, TP.HCM", null, "Thieu mau thieu sat sau sinh, hay met khi mat ngu"),
            ("Huynh Duc Thinh", new DateTime(2004, 9, 9), "Male", "079201000016", "0901000016", "88 Le Loi, Thi Tran Hoc Mon, TP.HCM", null, "Viem mui xoang man, hay nghet mui ve dem"),
            ("Nguyen Thu Phuong", new DateTime(1972, 7, 1), "Female", "079201000017", "0901000017", "205 Au Co, Phuong 9, Tan Binh, TP.HCM", null, "Dai thao duong type 2, tung bo bua sang nhieu"),
            ("Mai Thanh Son", new DateTime(1980, 12, 12), "Male", "079201000018", "0901000018", "47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM", null, "Gan nhiem mo va tang men gan nhe"),
            ("Cao Bao Chau", new DateTime(1990, 5, 15), "Female", "079201000019", "0901000019", "73 Vinh Khanh, Phuong 8, Quan 4, TP.HCM", "Di ung sua bo", "Hoi chung ruot kich thich, de dau bung khi stress"),
            ("Lam Gia Bao", new DateTime(2013, 11, 28), "Male", "079201000020", "0901000020", "14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM", null, "Tien su viem phoi nam 2025, can theo doi ho hap")
        };

        var patients = new Patient[patientRows.Length];
        for (var i = 0; i < patientRows.Length; i++)
        {
            var row = patientRows[i];
            patients[i] = new Patient
            {
                PatientId = i + 1,
                PatientCode = $"BN2026{i + 1:D4}",
                FullName = row.FullName,
                DateOfBirth = row.Dob,
                Gender = row.Gender,
                IdCard = EncryptSeedValue(row.IdCard),
                Phone = EncryptSeedValue(row.Phone),
                Address = row.Address,
                Allergies = row.Allergies,
                MedicalHistory = row.History,
                IsActive = true,
                CreatedAt = createdAt.AddDays(i)
            };
        }

        return patients;
    }

    private static Appointment[] BuildSeedAppointments()
    {
        var baseDate = new DateTime(2026, 5, 5, 1, 30, 0, DateTimeKind.Utc);
        var reasons = new[]
        {
            "Tai kham huyet ap sau 2 tuan dieu chinh thuoc",
            "Ho dai dang va sot nhe tu cuoi tuan truoc",
            "Tre sot ve dem, an kem",
            "Dau bung am i sau bua toi",
            "Chong mat thoang qua vao buoi sang",
            "Dau khop goi khi leo cau thang",
            "Tai kham da lieu sau 10 ngay boi thuoc",
            "Theo doi duong huyet va che do an",
            "Danh gia lai ho hap sau dot viem phoi",
            "Tieu buot va tieu nhieu lan"
        };

        var doctorMap = new[] { 4, 1, 3, 1, 5, 2, 1, 1, 3, 1, 4, 5, 3, 4, 1, 1, 1, 2, 1, 3 };
        var statuses = new[] { 2, 3, 1, 2, 4, 3, 2, 3, 5, 2, 2, 3, 1, 2, 3, 2, 3, 4, 2, 1 };
        var appointments = new Appointment[20];

        for (var i = 0; i < appointments.Length; i++)
        {
            appointments[i] = new Appointment
            {
                AppointmentId = i + 1,
                PatientId = i + 1,
                DoctorId = doctorMap[i],
                AppointmentDate = baseDate.AddDays(i).AddHours(i % 3),
                StatusId = statuses[i],
                Reason = reasons[i % reasons.Length],
                Note = i % 4 == 0 ? "Da nhac hen qua Zalo, benh nhan xac nhan se toi." :
                    i % 4 == 1 ? "Nguoi nha xin sap xep khung gio sau 9h sang." :
                    i % 4 == 2 ? "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat." :
                    "Le tan da doi lich 1 lan theo yeu cau benh nhan.",
                CreatedAt = baseDate.AddDays(i).AddMinutes(20)
            };
        }

        return appointments;
    }

    private static MedicalRecord[] BuildSeedMedicalRecords()
    {
        var baseDate = new DateTime(2026, 3, 1, 1, 0, 0, DateTimeKind.Utc);
        var templates = new (int DoctorId, int DiseaseId, string ChiefComplaint, string VitalSigns, string Diagnosis, string Notes, string Treatment, int[] Symptoms)[]
        {
            (1, 1, "Sot nhe, dau hong va ho khan 3 ngay", "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%", "Nhiem trung duong ho hap tren", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", new[] { 1, 2 }),
            (4, 2, "Nhuc dau vung gay, huyet ap buoi sang tang", "HA 154/94, mach 82, nhip tho 18", "Tang huyet ap nguyen phat", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", new[] { 5, 6 }),
            (1, 3, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Duong huyet mao mach 11.2 mmol/L, HA 130/82", "Dai thao duong type 2", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", new[] { 6, 12 }),
            (1, 4, "Dau thượng vi sau khi bo bua sang, o hoi", "HA 116/72, mach 79, bung mem", "Viem da day", "Dau tang ro sau ca phe va do an cay.", "Uc che tiet acid, an chia nho bua va tranh an dem.", new[] { 7, 8 }),
            (3, 5, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%", "Viem phoi", "Nghe phoi co ran am day hai ben day duoi.", "Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.", new[] { 1, 2 }),
            (5, 6, "Dau nua dau ben trai, so anh sang, buon non", "HA 122/78, mach 76, than kinh khu tru am tinh", "Dau nua dau", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", "Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.", new[] { 5, 8 }),
            (1, 7, "Da kho ngua vung co va nep gap tay", "Mach 74, nhiet 36.8C, kham da co mang hong ban", "Viem da co dia", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", "Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.", new[] { 11, 12 }),
            (2, 8, "Dau khop goi phai khi dung len ngoi xuong", "HA 128/80, mach 78, khop goi khong nong do", "Thoai hoa khop goi", "Tieng lac nhe khi gap duoi, khong tran dich ro.", "Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.", new[] { 10, 6 }),
            (3, 9, "Di ngoai 5 lan trong ngay, bung quai va met", "Mach 92, HA 110/70, dau hieu mat nuoc nhe", "Viem da day ruot cap", "Co an hang rong truoc ngay khoi phat trieu chung.", "Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.", new[] { 7, 9 }),
            (1, 10, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Nhiet 37.5C, HA 114/70, khong dau hong lung", "Nhiem trung tiet nieu", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", "Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.", new[] { 7, 8 })
        };

        var records = new MedicalRecord[50];

        for (var i = 0; i < records.Length; i++)
        {
            var template = templates[i % templates.Length];
            var visitDate = baseDate.AddDays(i * 2).AddHours((i % 5) + 1);
            var statusId = i < 28 ? 3 : i < 40 ? 4 : i < 46 ? 2 : 1;
            var hasFinalDiagnosis = statusId == 3 || statusId == 4 || i < 44;

            records[i] = new MedicalRecord
            {
                RecordId = i + 1,
                RecordCode = $"MR{visitDate:yyyyMMdd}{i + 1:D4}",
                PatientId = (i % 20) + 1,
                DoctorId = template.DoctorId,
                UserId = 7 + (i % 5),
                VisitDate = visitDate,
                ChiefComplaint = template.ChiefComplaint,
                VitalSigns = template.VitalSigns,
                ClinicalNotes = template.Notes,
                DiseaseId = hasFinalDiagnosis ? template.DiseaseId : null,
                DiagnosisText = hasFinalDiagnosis ? template.Diagnosis : "Dang theo doi va cho them can lam sang",
                TreatmentPlan = hasFinalDiagnosis ? template.Treatment : "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.",
                StatusId = statusId,
                CreatedAt = visitDate.AddMinutes(25)
            };
        }

        return records;
    }

    private static RecordSymptom[] BuildSeedRecordSymptoms()
    {
        var templates = new Dictionary<int, int[]>
        {
            [1] = new[] { 1, 2 },
            [2] = new[] { 5, 6 },
            [3] = new[] { 6, 12 },
            [4] = new[] { 7, 8 },
            [5] = new[] { 1, 3 },
            [6] = new[] { 5, 8 },
            [7] = new[] { 11, 12 },
            [8] = new[] { 10, 6 },
            [9] = new[] { 7, 9 },
            [10] = new[] { 7, 8 }
        };

        var symptomRows = new List<RecordSymptom>();
        var addedAt = new DateTime(2026, 3, 1, 2, 0, 0, DateTimeKind.Utc);

        for (var recordId = 1; recordId <= 50; recordId++)
        {
            var diseaseId = ((recordId - 1) % 10) + 1;
            var symptomIds = templates[diseaseId];

            symptomRows.Add(new RecordSymptom
            {
                Id = symptomRows.Count + 1,
                RecordId = recordId,
                SymptomId = symptomIds[0],
                Note = recordId % 2 == 0 ? "Khoi phat 2-3 ngay truoc khi vao kham." : "Trieu chung tang ro ve chieu toi.",
                AddedAt = addedAt.AddHours(recordId)
            });

            symptomRows.Add(new RecordSymptom
            {
                Id = symptomRows.Count + 1,
                RecordId = recordId,
                SymptomId = symptomIds[1],
                Note = recordId % 3 == 0 ? "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu." : "Muc do trung binh, anh huong sinh hoat hang ngay.",
                AddedAt = addedAt.AddHours(recordId).AddMinutes(8)
            });
        }

        return symptomRows.ToArray();
    }

    private static AISuggestion[] BuildSeedAiSuggestions()
    {
        var rows = new List<AISuggestion>();
        var createdAt = new DateTime(2026, 3, 10, 1, 0, 0, DateTimeKind.Utc);
        var diagnoses = new[]
        {
            "Nghi nhiem trung duong ho hap tren do virus, can theo doi boi nhiem.",
            "Tang huyet ap chua kiem soat on dinh, uu tien dieu chinh thuoc va nhat ky HA.",
            "Dai thao duong type 2 kiem soat chua tot, can danh gia HbA1c.",
            "Viem da day lien quan che do an that thuong va stress.",
            "Viem phoi cong dong muc do nhe den vua.",
            "Migraine khong aura, co yeu to thieu ngu kich phat."
        };

        for (var i = 0; i < 12; i++)
        {
            rows.Add(new AISuggestion
            {
                SuggestionId = i + 1,
                RecordId = i + 1,
                SuggestedDiagnosis = diagnoses[i % diagnoses.Length],
                ModelVersion = i < 6 ? "EMR-AI-2026.05" : "EMR-AI-2026.05-r2",
                CreatedAt = createdAt.AddDays(i)
            });
        }

        return rows.ToArray();
    }

    private static AIFeedback[] BuildSeedAiFeedbacks()
    {
        return
        [
            new AIFeedback { FeedbackId = 1, SuggestionId = 1, DoctorId = 1, IsAccepted = true, ActualDiseaseId = 1, Comment = "Goi y hop ly, phu hop kham hong va dien tien trieu chung.", FeedbackAt = new DateTime(2026, 3, 11, 3, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 2, SuggestionId = 2, DoctorId = 4, IsAccepted = true, ActualDiseaseId = 2, Comment = "Dung huong xu tri, can nhan manh theo doi HA tai nha.", FeedbackAt = new DateTime(2026, 3, 12, 4, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 3, SuggestionId = 3, DoctorId = 1, IsAccepted = true, ActualDiseaseId = 3, Comment = "AI nhan dinh dung, nhung van can lam them HbA1c de chot muc do kiem soat.", FeedbackAt = new DateTime(2026, 3, 13, 5, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 4, SuggestionId = 4, DoctorId = 1, IsAccepted = true, ActualDiseaseId = 4, Comment = "Phu hop lam sang, da bo sung tu van che do an.", FeedbackAt = new DateTime(2026, 3, 14, 6, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 5, SuggestionId = 5, DoctorId = 3, IsAccepted = true, ActualDiseaseId = 5, Comment = "Tre dap ung tot sau 48h, chan doan AI co gia tri tham khao tot.", FeedbackAt = new DateTime(2026, 3, 15, 7, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 6, SuggestionId = 6, DoctorId = 5, IsAccepted = true, ActualDiseaseId = 6, Comment = "Goi y dung, da khuyen benh nhan theo doi trigger va giac ngu.", FeedbackAt = new DateTime(2026, 3, 16, 8, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 7, SuggestionId = 7, DoctorId = 1, IsAccepted = false, ActualDiseaseId = 7, Comment = "AI nghien ve nhiem trung, nhung kham da cho thay viem da co dia ro hon.", FeedbackAt = new DateTime(2026, 3, 17, 9, 0, 0, DateTimeKind.Utc) },
            new AIFeedback { FeedbackId = 8, SuggestionId = 8, DoctorId = 2, IsAccepted = false, ActualDiseaseId = 8, Comment = "Can bo sung yeu to co xuong khop va X-quang, AI de xuat chua sat.", FeedbackAt = new DateTime(2026, 3, 18, 10, 0, 0, DateTimeKind.Utc) }
        ];
    }

    private static Prescription[] BuildSeedPrescriptions()
    {
        var doctors = BuildSeedDoctors().ToDictionary(doctor => doctor.DoctorId);
        var patients = BuildSeedPatients().ToDictionary(patient => patient.PatientId);
        var records = BuildSeedMedicalRecords().ToDictionary(record => record.RecordId);
        var rows = new List<Prescription>();
        var prescribedRecordIds = new[] { 2, 4, 5, 8, 9, 10, 12, 14, 18, 20 };
        var createdAt = new DateTime(2026, 3, 12, 2, 0, 0, DateTimeKind.Utc);

        for (var i = 0; i < prescribedRecordIds.Length; i++)
        {
            var recordId = prescribedRecordIds[i];
            var record = records[recordId];
            var doctor = doctors[record.DoctorId];
            var patient = patients[record.PatientId];
            var doctorId = ((recordId - 1) % 10) switch
            {
                0 => 1,
                1 => 4,
                2 => 1,
                3 => 1,
                4 => 3,
                5 => 5,
                6 => 1,
                7 => 2,
                8 => 3,
                _ => 1
            };

            rows.Add(new Prescription
            {
                PrescriptionId = i + 1,
                PrescriptionCode = $"RX{createdAt.AddDays(i):yyyyMMdd}{i + 1:D3}",
                RecordId = recordId,
                DoctorId = doctorId,
                FacilityName = "Phong kham Da khoa EMR System",
                FacilityAddress = "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh",
                PrescriberName = doctor.FullName,
                PrescriberLicenseNumber = doctor.LicenseNumber,
                PatientName = patient.FullName,
                PatientDateOfBirth = patient.DateOfBirth,
                PatientGender = patient.Gender,
                PatientAddress = patient.Address,
                Notes = i % 2 == 0 ? "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h." :
                    "Giai thich ky cach dung thuoc va tac dung phu can theo doi.",
                SignatureStatus = "SIGNED_INTERNAL",
                SignatureAlgorithm = "HMACSHA256",
                DigitalSignature = $"LEGACY-SIGN-{i + 1:D3}",
                SignedAt = createdAt.AddDays(i),
                CreatedAt = createdAt.AddDays(i)
            });
        }

        return rows.ToArray();
    }

    private static PrescriptionDetail[] BuildSeedPrescriptionDetails()
    {
        var medicines = BuildSeedMedicines().ToDictionary(medicine => medicine.MedicineId);

        PrescriptionDetail CreateDetail(int detailId, int prescriptionId, int medicineId, string dosage, string frequency, string duration, string note)
        {
            var medicine = medicines[medicineId];
            return new PrescriptionDetail
            {
                DetailId = detailId,
                PrescriptionId = prescriptionId,
                MedicineId = medicineId,
                Quantity = int.TryParse(duration, out var quantity) ? quantity : 1,
                MedicineNameSnapshot = medicine.MedicineName,
                ActiveIngredientSnapshot = medicine.ActiveIngredient,
                StrengthSnapshot = medicine.Strength,
                DosageFormSnapshot = medicine.DosageForm,
                UnitSnapshot = medicine.Unit,
                Dosage = dosage,
                Frequency = frequency,
                Duration = duration,
                Note = note
            };
        }

        return
        [
            CreateDetail(1, 1, 3, "1 vien", "Sang", "30", "Uong sau an sang va do HA tai nha."),
            CreateDetail(2, 1, 11, "1 vien", "Toi", "30", "Uong buoi toi sau an."),
            CreateDetail(3, 2, 5, "1 vien", "Truoc bua sang", "14", "Tranh bo bua va giam ca phe."),
            CreateDetail(4, 2, 1, "1 vien", "Khi dau", "5", "Khong qua 4 vien moi ngay."),
            CreateDetail(5, 3, 7, "1 vien", "Sang - toi", "7", "Uong du lieu trinh."),
            CreateDetail(6, 3, 1, "1 vien", "Sot tren 38.5C", "3", "Can nhac lau nguoi cho tre."),
            CreateDetail(7, 4, 10, "1 vien", "Sau an toi", "10", "Dung khi dau khop tang."),
            CreateDetail(8, 4, 5, "1 vien", "Sau bua sang", "10", "Bao ve da day khi dung NSAID."),
            CreateDetail(9, 5, 9, "1 goi", "Sau moi lan di ngoai", "3", "Pha dung huong dan, uong thanh tung ngum."),
            CreateDetail(10, 5, 1, "1 vien", "Khi sot", "3", "Khong dung neu het sot."),
            CreateDetail(11, 6, 12, "1 vien", "Sang - toi", "5", "Uong nhieu nuoc trong ngay."),
            CreateDetail(12, 6, 1, "1 vien", "Khi dau", "3", "Dung khi khong kho chiu bung duoi."),
            CreateDetail(13, 7, 4, "1 vien", "Sau bua sang va toi", "30", "Khong bo bua, theo doi duong huyet tai nha."),
            CreateDetail(14, 7, 11, "1 vien", "Buoi toi", "30", "Tai kham sau 1 thang."),
            CreateDetail(15, 8, 3, "1 vien", "Sang", "30", "Ghi nhat ky huyet ap 2 lan moi ngay."),
            CreateDetail(16, 8, 11, "1 vien", "Toi", "30", "Ket hop an giam muoi."),
            CreateDetail(17, 9, 5, "1 vien", "Truoc bua sang", "14", "Tranh ruou bia va thuc an cay."),
            CreateDetail(18, 9, 8, "1 vien", "Buoi toi", "7", "Giam ngua va kho chiu ve dem."),
            CreateDetail(19, 10, 7, "1 vien", "Sang - toi", "7", "Theo doi nhiet do 2 lan moi ngay."),
            CreateDetail(20, 10, 6, "2 nhat", "Khi kho tho", "5", "Huong dan ky thuat xit cho nguoi nha.")
        ];
    }

    private static SystemLog[] BuildSeedSystemLogs()
    {
        var createdAt = new DateTime(2026, 5, 1, 1, 0, 0, DateTimeKind.Utc);

        return
        [
            new SystemLog { LogId = 1, UserId = 1, ActionId = 1, TableName = "Users", RecordId = 1, OldValue = null, NewValue = "{\"username\":\"admin_khang\"}", IpAddress = "127.0.0.1", CreatedAt = createdAt },
            new SystemLog { LogId = 2, UserId = 7, ActionId = 2, TableName = "Patients", RecordId = 1, OldValue = null, NewValue = "{\"patientCode\":\"BN20260001\",\"fullName\":\"Nguyen Thi Lan Anh\"}", IpAddress = "10.10.1.21", CreatedAt = createdAt.AddHours(2) },
            new SystemLog { LogId = 3, UserId = 8, ActionId = 2, TableName = "Appointments", RecordId = 1, OldValue = null, NewValue = "{\"doctorId\":4,\"status\":\"PENDING\"}", IpAddress = "10.10.1.22", CreatedAt = createdAt.AddHours(5) },
            new SystemLog { LogId = 4, UserId = 2, ActionId = 3, TableName = "MedicalRecords", RecordId = 1, OldValue = "{\"status\":\"IN_PROGRESS\"}", NewValue = "{\"status\":\"COMPLETED\"}", IpAddress = "10.10.2.11", CreatedAt = createdAt.AddDays(1) },
            new SystemLog { LogId = 5, UserId = 3, ActionId = 3, TableName = "MedicalRecords", RecordId = 8, OldValue = "{\"treatmentPlan\":\"pending\"}", NewValue = "{\"treatmentPlan\":\"updated\"}", IpAddress = "10.10.2.12", CreatedAt = createdAt.AddDays(2) },
            new SystemLog { LogId = 6, UserId = 4, ActionId = 3, TableName = "Appointments", RecordId = 3, OldValue = "{\"status\":\"PENDING\"}", NewValue = "{\"status\":\"CONFIRMED\"}", IpAddress = "10.10.2.13", CreatedAt = createdAt.AddDays(3) },
            new SystemLog { LogId = 7, UserId = 9, ActionId = 2, TableName = "Patients", RecordId = 6, OldValue = null, NewValue = "{\"patientCode\":\"BN20260006\",\"fullName\":\"Hoang Gia Huy\"}", IpAddress = "10.10.1.24", CreatedAt = createdAt.AddDays(4) },
            new SystemLog { LogId = 8, UserId = 10, ActionId = 2, TableName = "MedicalRecords", RecordId = 15, OldValue = null, NewValue = "{\"recordCode\":\"MR202603291015\"}", IpAddress = "10.10.1.25", CreatedAt = createdAt.AddDays(4).AddHours(2) },
            new SystemLog { LogId = 9, UserId = 5, ActionId = 3, TableName = "MedicalRecords", RecordId = 16, OldValue = "{\"diagnosis\":\"suspected migraine\"}", NewValue = "{\"diagnosis\":\"migraine\"}", IpAddress = "10.10.2.14", CreatedAt = createdAt.AddDays(5) },
            new SystemLog { LogId = 10, UserId = 6, ActionId = 3, TableName = "MedicalRecords", RecordId = 6, OldValue = "{\"aiFeedback\":null}", NewValue = "{\"aiFeedback\":\"accepted\"}", IpAddress = "10.10.2.15", CreatedAt = createdAt.AddDays(5).AddHours(1) },
            new SystemLog { LogId = 11, UserId = 1, ActionId = 5, TableName = "System", RecordId = null, OldValue = null, NewValue = "{\"backup\":\"nightly_20260506.bak\"}", IpAddress = "127.0.0.1", CreatedAt = createdAt.AddDays(6) },
            new SystemLog { LogId = 12, UserId = null, ActionId = 5, TableName = "System", RecordId = null, OldValue = null, NewValue = "{\"backup\":\"nightly_20260507.bak\",\"source\":\"scheduler\"}", IpAddress = "127.0.0.1", CreatedAt = createdAt.AddDays(7) },
            new SystemLog { LogId = 13, UserId = 11, ActionId = 2, TableName = "Appointments", RecordId = 12, OldValue = null, NewValue = "{\"status\":\"CONFIRMED\"}", IpAddress = "10.10.1.26", CreatedAt = createdAt.AddDays(8) },
            new SystemLog { LogId = 14, UserId = 2, ActionId = 2, TableName = "Prescriptions", RecordId = 1, OldValue = null, NewValue = "{\"prescriptionCode\":\"RX20260312001\"}", IpAddress = "10.10.2.11", CreatedAt = createdAt.AddDays(9) },
            new SystemLog { LogId = 15, UserId = 4, ActionId = 2, TableName = "AISuggestions", RecordId = 5, OldValue = null, NewValue = "{\"modelVersion\":\"EMR-AI-2026.05\"}", IpAddress = "10.10.2.13", CreatedAt = createdAt.AddDays(10) },
            new SystemLog { LogId = 16, UserId = 1, ActionId = 3, TableName = "Users", RecordId = 8, OldValue = "{\"isActive\":true}", NewValue = "{\"lastLoginAt\":\"2026-05-13T22:05:00Z\"}", IpAddress = "127.0.0.1", CreatedAt = createdAt.AddDays(11) },
            new SystemLog { LogId = 17, UserId = 5, ActionId = 3, TableName = "Appointments", RecordId = 15, OldValue = "{\"status\":\"PENDING\"}", NewValue = "{\"status\":\"COMPLETED\"}", IpAddress = "10.10.2.14", CreatedAt = createdAt.AddDays(12) },
            new SystemLog { LogId = 18, UserId = 7, ActionId = 3, TableName = "Patients", RecordId = 2, OldValue = "{\"address\":\"old\"}", NewValue = "{\"address\":\"188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM\"}", IpAddress = "10.10.1.21", CreatedAt = createdAt.AddDays(13) },
            new SystemLog { LogId = 19, UserId = 3, ActionId = 2, TableName = "Prescriptions", RecordId = 4, OldValue = null, NewValue = "{\"prescriptionCode\":\"RX20260315004\"}", IpAddress = "10.10.2.12", CreatedAt = createdAt.AddDays(14) },
            new SystemLog { LogId = 20, UserId = 1, ActionId = 6, TableName = "System", RecordId = null, OldValue = "{\"restorePoint\":\"nightly_20260501.bak\"}", NewValue = "{\"status\":\"verified\"}", IpAddress = "127.0.0.1", CreatedAt = createdAt.AddDays(15) }
        ];
    }

    private static string EncryptSeedValue(string plainText)
    {
        using var aes = Aes.Create();
        var key = Convert.FromBase64String(SeedEncryptionKey);
        var iv = new byte[16];
        Array.Copy(key, iv, 16);

        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        return Convert.ToBase64String(cipherBytes);
    }
}
