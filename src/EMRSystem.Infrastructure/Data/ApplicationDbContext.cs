using Microsoft.EntityFrameworkCore;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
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

        // Role
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RefreshToken
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(e => e.Token).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // LogAction
        modelBuilder.Entity<LogAction>(entity =>
        {
            entity.HasIndex(e => e.ActionCode).IsUnique();
        });

        // SystemLog
        modelBuilder.Entity<SystemLog>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany(u => u.SystemLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.LogAction)
                .WithMany(a => a.SystemLogs)
                .HasForeignKey(e => e.ActionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Department
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasIndex(e => e.DepartmentName).IsUnique();
        });

        // Doctor
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasIndex(e => e.LicenseNumber).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Doctors)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Patient
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(e => e.IdCard).IsUnique();
        });

        // AppointmentStatus
        modelBuilder.Entity<AppointmentStatus>(entity =>
        {
            entity.HasIndex(e => e.StatusCode).IsUnique();
        });

        // Appointment
        modelBuilder.Entity<Appointment>(entity =>
        {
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

        // MedicalRecordStatus
        modelBuilder.Entity<MedicalRecordStatus>(entity =>
        {
            entity.HasIndex(e => e.StatusCode).IsUnique();
        });

        // Symptom
        modelBuilder.Entity<Symptom>(entity =>
        {
            entity.HasIndex(e => e.SymptomName).IsUnique();
            entity.HasIndex(e => e.SymptomCode).IsUnique();
        });

        // Disease
        modelBuilder.Entity<Disease>(entity =>
        {
            entity.HasIndex(e => e.Icd10Code).IsUnique();
        });

        // MedicalRecord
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

        // RecordSymptom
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

        // AISuggestion
        modelBuilder.Entity<AISuggestion>(entity =>
        {
            entity.HasIndex(e => e.RecordId).IsUnique();

            entity.HasOne(e => e.MedicalRecord)
                .WithOne(m => m.AISuggestion)
                .HasForeignKey<AISuggestion>(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AIFeedback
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

        // Medicine
        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.HasIndex(e => e.MedicineCode).IsUnique();
        });

        // Prescription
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

        // PrescriptionDetail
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

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin", Description = "Quản trị viên toàn quyền hệ thống", CreatedAt = DateTime.UtcNow },
            new Role { RoleId = 2, RoleName = "Doctor", Description = "Bác sĩ chuyên môn", CreatedAt = DateTime.UtcNow },
            new Role { RoleId = 3, RoleName = "Receptionist", Description = "Nhân viên tiếp nhận và hành chính", CreatedAt = DateTime.UtcNow }
        );

        // Seed LogActions
        modelBuilder.Entity<LogAction>().HasData(
            new LogAction { ActionId = 1, ActionCode = "LOGIN", ActionName = "Đăng nhập", Description = "Người dùng đăng nhập vào hệ thống", CreatedAt = DateTime.UtcNow },
            new LogAction { ActionId = 2, ActionCode = "CREATE", ActionName = "Tạo mới", Description = "Tạo mới bản ghi dữ liệu", CreatedAt = DateTime.UtcNow },
            new LogAction { ActionId = 3, ActionCode = "UPDATE", ActionName = "Cập nhật", Description = "Chỉnh sửa bản ghi dữ liệu", CreatedAt = DateTime.UtcNow },
            new LogAction { ActionId = 4, ActionCode = "DELETE", ActionName = "Xóa", Description = "Xóa bản ghi (thường là xóa mềm)", CreatedAt = DateTime.UtcNow },
            new LogAction { ActionId = 5, ActionCode = "BACKUP", ActionName = "Sao lưu", Description = "Thực hiện sao lưu cơ sở dữ liệu", CreatedAt = DateTime.UtcNow },
            new LogAction { ActionId = 6, ActionCode = "RESTORE", ActionName = "Khôi phục", Description = "Thực hiện khôi phục cơ sở dữ liệu", CreatedAt = DateTime.UtcNow }
        );

        // Seed default users (password: Password123 for all)
        // BCrypt hash for "Password123" with work factor 11
        string passwordHash = "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.";

        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                Username = "admin_khang",
                PasswordHash = passwordHash,
                FullName = "Lương Duy Khang",
                Email = "khang.admin@emr.vn",
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                UserId = 2,
                Username = "doctor_nguyen",
                PasswordHash = passwordHash,
                FullName = "BS. Nguyễn Văn An",
                Email = "nguyen.doctor@emr.vn",
                RoleId = 2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                UserId = 3,
                Username = "receptionist_tran",
                PasswordHash = passwordHash,
                FullName = "Trần Thị Bình",
                Email = "tran.receptionist@emr.vn",
                RoleId = 3,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed Departments
        modelBuilder.Entity<Department>().HasData(
            new Department { DepartmentId = 1, DepartmentName = "Khoa Nội", Description = "Khoa Nội tổng hợp", Phone = "0283123456", Location = "Tầng 2", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Department { DepartmentId = 2, DepartmentName = "Khoa Ngoại", Description = "Khoa Ngoại tổng hợp", Phone = "0283123457", Location = "Tầng 3", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Department { DepartmentId = 3, DepartmentName = "Khoa Nhi", Description = "Khoa Nhi - Sơ sinh", Phone = "0283123458", Location = "Tầng 4", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Department { DepartmentId = 4, DepartmentName = "Khoa Tim mạch", Description = "Khoa Tim mạch can thiệp", Phone = "0283123459", Location = "Tầng 5", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Department { DepartmentId = 5, DepartmentName = "Khoa Thần kinh", Description = "Khoa Thần kinh - Tâm thần", Phone = "0283123460", Location = "Tầng 6", IsActive = true, CreatedAt = DateTime.UtcNow }
        );

        // Seed Doctors
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor
            {
                DoctorId = 1,
                UserId = 2,
                DepartmentId = 1,
                Specialization = "Nội khoa tổng quát",
                LicenseNumber = "BS-12345",
                Phone = "0901234567",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed AppointmentStatuses
        modelBuilder.Entity<AppointmentStatus>().HasData(
            new AppointmentStatus { StatusId = 1, StatusCode = "PENDING", StatusName = "Chờ xác nhận", Description = "Lịch hẹn đang chờ xác nhận", ColorCode = "#FFA500", CreatedAt = DateTime.UtcNow },
            new AppointmentStatus { StatusId = 2, StatusCode = "CONFIRMED", StatusName = "Đã xác nhận", Description = "Lịch hẹn đã được xác nhận", ColorCode = "#0000FF", CreatedAt = DateTime.UtcNow },
            new AppointmentStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Hoàn thành", Description = "Đã khám xong", ColorCode = "#008000", CreatedAt = DateTime.UtcNow },
            new AppointmentStatus { StatusId = 4, StatusCode = "CANCELLED", StatusName = "Đã hủy", Description = "Lịch hẹn bị hủy", ColorCode = "#FF0000", CreatedAt = DateTime.UtcNow },
            new AppointmentStatus { StatusId = 5, StatusCode = "NO_SHOW", StatusName = "Không đến", Description = "Bệnh nhân không đến khám", ColorCode = "#808080", CreatedAt = DateTime.UtcNow }
        );

        // Seed MedicalRecordStatuses
        modelBuilder.Entity<MedicalRecordStatus>().HasData(
            new MedicalRecordStatus { StatusId = 1, StatusCode = "DRAFT", StatusName = "Nháp", SortOrder = 1 },
            new MedicalRecordStatus { StatusId = 2, StatusCode = "IN_PROGRESS", StatusName = "Đang khám", SortOrder = 2 },
            new MedicalRecordStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Hoàn thành", SortOrder = 3 },
            new MedicalRecordStatus { StatusId = 4, StatusCode = "ARCHIVED", StatusName = "Lưu trữ", SortOrder = 4 }
        );
    }
}
