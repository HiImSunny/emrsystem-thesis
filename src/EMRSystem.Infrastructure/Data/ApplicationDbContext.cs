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
            new Symptom { SymptomId = 1, SymptomCode = "SYM001", SymptomName = "Sot", Description = "Than nhiet tang, co the kem met moi va on lanh" },
            new Symptom { SymptomId = 2, SymptomCode = "SYM002", SymptomName = "Ho", Description = "Ho khan hoac ho co dom keo dai" },
            new Symptom { SymptomId = 3, SymptomCode = "SYM003", SymptomName = "Kho tho", Description = "Cam giac thieu hoi, tho nhanh hoac tho gac" },
            new Symptom { SymptomId = 4, SymptomCode = "SYM004", SymptomName = "Dau nguc", Description = "Dau tuc nguc, co the lan vai trai hoac lưng" },
            new Symptom { SymptomId = 5, SymptomCode = "SYM005", SymptomName = "Dau dau", Description = "Dau am i hoac giat tung con vung dau" },
            new Symptom { SymptomId = 6, SymptomCode = "SYM006", SymptomName = "Chong mat", Description = "Hoa mat, quay cuong, de mat thang bang" },
            new Symptom { SymptomId = 7, SymptomCode = "SYM007", SymptomName = "Dau bung", Description = "Dau vung thuong vi, quanh ron hoac ha vi" },
            new Symptom { SymptomId = 8, SymptomCode = "SYM008", SymptomName = "Buon non", Description = "Co cam giac non nao hoac non thuc su" },
            new Symptom { SymptomId = 9, SymptomCode = "SYM009", SymptomName = "Tieu chay", Description = "Di ngoai phan long nhieu lan trong ngay" },
            new Symptom { SymptomId = 10, SymptomCode = "SYM010", SymptomName = "Dau khop", Description = "Dau khi van dong, cung khop vao buoi sang" },
            new Symptom { SymptomId = 11, SymptomCode = "SYM011", SymptomName = "Phat ban", Description = "Noi san do, ngua hoac kich ung tren da" },
            new Symptom { SymptomId = 12, SymptomCode = "SYM012", SymptomName = "Kho ngu", Description = "Ngu khong sau, thuc giac nhieu lan trong dem" }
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
            new Medicine { MedicineId = 1, MedicineCode = "MED001", MedicineName = "Paracetamol 500mg", ActiveIngredient = "Paracetamol", Unit = "Vien", Manufacturer = "DHG Pharma", IsActive = true },
            new Medicine { MedicineId = 2, MedicineCode = "MED002", MedicineName = "Amoxicillin 500mg", ActiveIngredient = "Amoxicillin", Unit = "Vien", Manufacturer = "Imexpharm", IsActive = true },
            new Medicine { MedicineId = 3, MedicineCode = "MED003", MedicineName = "Losartan 50mg", ActiveIngredient = "Losartan potassium", Unit = "Vien", Manufacturer = "Pymepharco", IsActive = true },
            new Medicine { MedicineId = 4, MedicineCode = "MED004", MedicineName = "Metformin 500mg", ActiveIngredient = "Metformin hydrochloride", Unit = "Vien", Manufacturer = "Domesco", IsActive = true },
            new Medicine { MedicineId = 5, MedicineCode = "MED005", MedicineName = "Omeprazole 20mg", ActiveIngredient = "Omeprazole", Unit = "Vien", Manufacturer = "Traphaco", IsActive = true },
            new Medicine { MedicineId = 6, MedicineCode = "MED006", MedicineName = "Salbutamol xit", ActiveIngredient = "Salbutamol", Unit = "Binh", Manufacturer = "GSK", IsActive = true },
            new Medicine { MedicineId = 7, MedicineCode = "MED007", MedicineName = "Cefuroxime 500mg", ActiveIngredient = "Cefuroxime", Unit = "Vien", Manufacturer = "SaviPharm", IsActive = true },
            new Medicine { MedicineId = 8, MedicineCode = "MED008", MedicineName = "Loratadine 10mg", ActiveIngredient = "Loratadine", Unit = "Vien", Manufacturer = "STADA", IsActive = true },
            new Medicine { MedicineId = 9, MedicineCode = "MED009", MedicineName = "ORS", ActiveIngredient = "Dien giai oresol", Unit = "Goi", Manufacturer = "OPV", IsActive = true },
            new Medicine { MedicineId = 10, MedicineCode = "MED010", MedicineName = "Meloxicam 7.5mg", ActiveIngredient = "Meloxicam", Unit = "Vien", Manufacturer = "Mekophar", IsActive = true },
            new Medicine { MedicineId = 11, MedicineCode = "MED011", MedicineName = "Atorvastatin 20mg", ActiveIngredient = "Atorvastatin", Unit = "Vien", Manufacturer = "Boston Pharma", IsActive = true },
            new Medicine { MedicineId = 12, MedicineCode = "MED012", MedicineName = "Nitrofurantoin 100mg", ActiveIngredient = "Nitrofurantoin", Unit = "Vien", Manufacturer = "Vidipha", IsActive = true }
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
        var rows = new List<Prescription>();
        var prescribedRecordIds = new[] { 2, 4, 5, 8, 9, 10, 12, 14, 18, 20 };
        var createdAt = new DateTime(2026, 3, 12, 2, 0, 0, DateTimeKind.Utc);

        for (var i = 0; i < prescribedRecordIds.Length; i++)
        {
            var recordId = prescribedRecordIds[i];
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
                Notes = i % 2 == 0 ? "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h." :
                    "Giai thich ky cach dung thuoc va tac dung phu can theo doi.",
                CreatedAt = createdAt.AddDays(i)
            });
        }

        return rows.ToArray();
    }

    private static PrescriptionDetail[] BuildSeedPrescriptionDetails()
    {
        return
        [
            new PrescriptionDetail { DetailId = 1, PrescriptionId = 1, MedicineId = 3, Dosage = "1 vien", Frequency = "Sang", Duration = "30", Note = "Uong sau an sang va do HA tai nha." },
            new PrescriptionDetail { DetailId = 2, PrescriptionId = 1, MedicineId = 11, Dosage = "1 vien", Frequency = "Toi", Duration = "30", Note = "Uong buoi toi sau an." },
            new PrescriptionDetail { DetailId = 3, PrescriptionId = 2, MedicineId = 5, Dosage = "1 vien", Frequency = "Truoc bua sang", Duration = "14", Note = "Tranh bo bua va giam ca phe." },
            new PrescriptionDetail { DetailId = 4, PrescriptionId = 2, MedicineId = 1, Dosage = "1 vien", Frequency = "Khi dau", Duration = "5", Note = "Khong qua 4 vien moi ngay." },
            new PrescriptionDetail { DetailId = 5, PrescriptionId = 3, MedicineId = 7, Dosage = "1 vien", Frequency = "Sang - toi", Duration = "7", Note = "Uong du lieu trinh." },
            new PrescriptionDetail { DetailId = 6, PrescriptionId = 3, MedicineId = 1, Dosage = "1 vien", Frequency = "Sot tren 38.5C", Duration = "3", Note = "Can nhac lau nguoi cho tre." },
            new PrescriptionDetail { DetailId = 7, PrescriptionId = 4, MedicineId = 10, Dosage = "1 vien", Frequency = "Sau an toi", Duration = "10", Note = "Dung khi dau khop tang." },
            new PrescriptionDetail { DetailId = 8, PrescriptionId = 4, MedicineId = 5, Dosage = "1 vien", Frequency = "Sau bua sang", Duration = "10", Note = "Bao ve da day khi dung NSAID." },
            new PrescriptionDetail { DetailId = 9, PrescriptionId = 5, MedicineId = 9, Dosage = "1 goi", Frequency = "Sau moi lan di ngoai", Duration = "3", Note = "Pha dung huong dan, uong thanh tung ngum." },
            new PrescriptionDetail { DetailId = 10, PrescriptionId = 5, MedicineId = 1, Dosage = "1 vien", Frequency = "Khi sot", Duration = "3", Note = "Khong dung neu het sot." },
            new PrescriptionDetail { DetailId = 11, PrescriptionId = 6, MedicineId = 12, Dosage = "1 vien", Frequency = "Sang - toi", Duration = "5", Note = "Uong nhieu nuoc trong ngay." },
            new PrescriptionDetail { DetailId = 12, PrescriptionId = 6, MedicineId = 1, Dosage = "1 vien", Frequency = "Khi dau", Duration = "3", Note = "Dung khi khong kho chiu bung duoi." },
            new PrescriptionDetail { DetailId = 13, PrescriptionId = 7, MedicineId = 4, Dosage = "1 vien", Frequency = "Sau bua sang va toi", Duration = "30", Note = "Khong bo bua, theo doi duong huyet tai nha." },
            new PrescriptionDetail { DetailId = 14, PrescriptionId = 7, MedicineId = 11, Dosage = "1 vien", Frequency = "Buoi toi", Duration = "30", Note = "Tai kham sau 1 thang." },
            new PrescriptionDetail { DetailId = 15, PrescriptionId = 8, MedicineId = 3, Dosage = "1 vien", Frequency = "Sang", Duration = "30", Note = "Ghi nhat ky huyet ap 2 lan moi ngay." },
            new PrescriptionDetail { DetailId = 16, PrescriptionId = 8, MedicineId = 11, Dosage = "1 vien", Frequency = "Toi", Duration = "30", Note = "Ket hop an giam muoi." },
            new PrescriptionDetail { DetailId = 17, PrescriptionId = 9, MedicineId = 5, Dosage = "1 vien", Frequency = "Truoc bua sang", Duration = "14", Note = "Tranh ruou bia va thuc an cay." },
            new PrescriptionDetail { DetailId = 18, PrescriptionId = 9, MedicineId = 8, Dosage = "1 vien", Frequency = "Buoi toi", Duration = "7", Note = "Giam ngua va kho chiu ve dem." },
            new PrescriptionDetail { DetailId = 19, PrescriptionId = 10, MedicineId = 7, Dosage = "1 vien", Frequency = "Sang - toi", Duration = "7", Note = "Theo doi nhiet do 2 lan moi ngay." },
            new PrescriptionDetail { DetailId = 20, PrescriptionId = 10, MedicineId = 6, Dosage = "2 nhat", Frequency = "Khi kho tho", Duration = "5", Note = "Huong dan ky thuat xit cho nguoi nha." }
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
