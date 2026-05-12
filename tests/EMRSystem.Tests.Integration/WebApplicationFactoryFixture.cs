using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EMRSystem.Infrastructure.Data;

namespace EMRSystem.Tests.Integration;

public class WebApplicationFactoryFixture : WebApplicationFactory<Program>
{
    private static int _dbCounter = 0;
    private readonly string _dbName;

    public WebApplicationFactoryFixture()
    {
        _dbName = $"TestDb_{Interlocked.Increment(ref _dbCounter)}_{Guid.NewGuid()}";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add InMemory database for testing
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });

            // Build service provider and seed test data
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ApplicationDbContext>();

            db.Database.EnsureCreated();
            SeedTestData(db);
        });
    }

    private void SeedTestData(ApplicationDbContext context)
    {
        // Check if already seeded
        if (context.Roles.Any())
        {
            return;
        }

        // Password: Password123 (same as production seed)
        string passwordHash = "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.";

        // Seed Roles
        context.Roles.AddRange(
            new EMRSystem.Infrastructure.Entities.Role { RoleId = 1, RoleName = "Admin", Description = "Administrator", CreatedAt = DateTime.UtcNow },
            new EMRSystem.Infrastructure.Entities.Role { RoleId = 2, RoleName = "Doctor", Description = "Doctor", CreatedAt = DateTime.UtcNow },
            new EMRSystem.Infrastructure.Entities.Role { RoleId = 3, RoleName = "Receptionist", Description = "Receptionist", CreatedAt = DateTime.UtcNow }
        );

        // Seed Users
        context.Users.AddRange(
            new EMRSystem.Infrastructure.Entities.User
            {
                UserId = 1,
                Username = "admin_khang",
                PasswordHash = passwordHash,
                FullName = "Lương Duy Khang",
                Email = "admin@test.com",
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new EMRSystem.Infrastructure.Entities.User
            {
                UserId = 2,
                Username = "doctor_nguyen",
                PasswordHash = passwordHash,
                FullName = "BS. Nguyễn Văn An",
                Email = "doctor@test.com",
                RoleId = 2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new EMRSystem.Infrastructure.Entities.User
            {
                UserId = 3,
                Username = "receptionist_tran",
                PasswordHash = passwordHash,
                FullName = "Trần Thị Bình",
                Email = "receptionist@test.com",
                RoleId = 3,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed Departments
        context.Departments.Add(
            new EMRSystem.Infrastructure.Entities.Department
            {
                DepartmentId = 1,
                DepartmentName = "Internal Medicine",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed Doctors
        context.Doctors.Add(
            new EMRSystem.Infrastructure.Entities.Doctor
            {
                DoctorId = 1,
                UserId = 2,
                DepartmentId = 1,
                Specialization = "General Internal Medicine",
                LicenseNumber = "BS-12345",
                Phone = "0901234567",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed AppointmentStatuses
        context.AppointmentStatuses.AddRange(
            new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 1, StatusCode = "PENDING", StatusName = "Pending", CreatedAt = DateTime.UtcNow },
            new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 2, StatusCode = "CONFIRMED", StatusName = "Confirmed", CreatedAt = DateTime.UtcNow },
            new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Completed", CreatedAt = DateTime.UtcNow }
        );

        // Seed LogActions
        context.LogActions.AddRange(
            new EMRSystem.Infrastructure.Entities.LogAction { ActionId = 1, ActionCode = "LOGIN", ActionName = "Login", CreatedAt = DateTime.UtcNow },
            new EMRSystem.Infrastructure.Entities.LogAction { ActionId = 2, ActionCode = "CREATE", ActionName = "Create", CreatedAt = DateTime.UtcNow }
        );

        // Seed Medicines
        context.Medicines.Add(
            new EMRSystem.Infrastructure.Entities.Medicine
            {
                MedicineId = 1,
                MedicineCode = "MED001",
                MedicineName = "Paracetamol",
                Unit = "Tablet",
                IsActive = true
            }
        );

        // Seed MedicalRecordStatuses
        context.MedicalRecordStatuses.AddRange(
            new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 1, StatusCode = "DRAFT", StatusName = "Draft", SortOrder = 1 },
            new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 2, StatusCode = "IN_PROGRESS", StatusName = "In Progress", SortOrder = 2 },
            new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Completed", SortOrder = 3 }
        );

        // Seed Patient
        context.Patients.Add(
            new EMRSystem.Infrastructure.Entities.Patient
            {
                PatientId = 1,
                FullName = "Test Patient",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                IdCard = "123456789",
                Phone = "0987654321",
                Address = "Test Address",
                CreatedAt = DateTime.UtcNow
            }
        );

        context.SaveChanges();

        // Seed MedicalRecord (needs Patient first)
        context.MedicalRecords.Add(
            new EMRSystem.Infrastructure.Entities.MedicalRecord
            {
                RecordId = 1,
                PatientId = 1,
                DoctorId = 1,
                StatusId = 2,
                ChiefComplaint = "Test complaint",
                CreatedAt = DateTime.UtcNow
            }
        );

        context.SaveChanges();
    }
}
