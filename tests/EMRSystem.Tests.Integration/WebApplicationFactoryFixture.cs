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
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            db.Database.EnsureCreated();
            SeedTestData(db);
        });
    }

    private static void SeedTestData(ApplicationDbContext context)
    {
        const string passwordHash = "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.";

        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new EMRSystem.Infrastructure.Entities.Role { RoleId = 1, RoleName = "Admin", Description = "Administrator", CreatedAt = DateTime.UtcNow },
                new EMRSystem.Infrastructure.Entities.Role { RoleId = 2, RoleName = "Doctor", Description = "Doctor", CreatedAt = DateTime.UtcNow },
                new EMRSystem.Infrastructure.Entities.Role { RoleId = 3, RoleName = "Receptionist", Description = "Receptionist", CreatedAt = DateTime.UtcNow }
            );
        }

        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new EMRSystem.Infrastructure.Entities.User
                {
                    UserId = 1,
                    Username = "admin_khang",
                    PasswordHash = passwordHash,
                    FullName = "Luong Duy Khang",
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
                    FullName = "BS. Nguyen Van An",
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
                    FullName = "Tran Thi Binh",
                    Email = "receptionist@test.com",
                    RoleId = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

        if (!context.Departments.Any())
        {
            context.Departments.Add(
                new EMRSystem.Infrastructure.Entities.Department
                {
                    DepartmentId = 1,
                    DepartmentName = "Internal Medicine",
                    Description = "Internal Medicine",
                    IsActive = true
                }
            );
        }

        if (!context.Doctors.Any())
        {
            context.Doctors.Add(
                new EMRSystem.Infrastructure.Entities.Doctor
                {
                    DoctorId = 1,
                    DoctorCode = "BS000001",
                    FullName = "BS. Nguyen Van An",
                    UserId = 2,
                    DepartmentId = 1,
                    Specialty = "General Internal Medicine",
                    LicenseNumber = "BS-12345",
                    IsActive = true
                }
            );
        }

        if (!context.AppointmentStatuses.Any())
        {
            context.AppointmentStatuses.AddRange(
                new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 1, StatusCode = "PENDING", StatusName = "Pending", SortOrder = 1 },
                new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 2, StatusCode = "CONFIRMED", StatusName = "Confirmed", SortOrder = 2 },
                new EMRSystem.Infrastructure.Entities.AppointmentStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Completed", SortOrder = 3 }
            );
        }

        if (!context.LogActions.Any())
        {
            context.LogActions.AddRange(
                new EMRSystem.Infrastructure.Entities.LogAction { ActionId = 1, ActionCode = "LOGIN", ActionName = "Login", CreatedAt = DateTime.UtcNow },
                new EMRSystem.Infrastructure.Entities.LogAction { ActionId = 2, ActionCode = "CREATE", ActionName = "Create", CreatedAt = DateTime.UtcNow }
            );
        }

        if (!context.Medicines.Any())
        {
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
        }

        if (!context.MedicalRecordStatuses.Any())
        {
            context.MedicalRecordStatuses.AddRange(
                new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 1, StatusCode = "DRAFT", StatusName = "Draft", SortOrder = 1 },
                new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 2, StatusCode = "IN_PROGRESS", StatusName = "In Progress", SortOrder = 2 },
                new EMRSystem.Infrastructure.Entities.MedicalRecordStatus { StatusId = 3, StatusCode = "COMPLETED", StatusName = "Completed", SortOrder = 3 }
            );
        }

        if (!context.Patients.Any())
        {
            context.Patients.Add(
                new EMRSystem.Infrastructure.Entities.Patient
                {
                    PatientId = 1,
                    PatientCode = "BN20260001",
                    FullName = "Test Patient",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Gender = "Male",
                    IdCard = "123456789",
                    Phone = "0987654321",
                    Address = "Test Address",
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

        context.SaveChanges();

        if (!context.MedicalRecords.Any())
        {
            context.MedicalRecords.Add(
                new EMRSystem.Infrastructure.Entities.MedicalRecord
                {
                    RecordId = 1,
                    RecordCode = "HSK20260511001",
                    PatientId = 1,
                    DoctorId = 1,
                    UserId = 2,
                    VisitDate = DateTime.Today,
                    ChiefComplaint = "Test complaint",
                    StatusId = 2,
                    CreatedAt = DateTime.UtcNow
                }
            );

            context.MedicalRecords.Add(
                new EMRSystem.Infrastructure.Entities.MedicalRecord
                {
                    RecordId = 2,
                    RecordCode = "HSK20260511002",
                    PatientId = 1,
                    DoctorId = 1,
                    UserId = 2,
                    VisitDate = DateTime.Today,
                    ChiefComplaint = "Second test complaint",
                    StatusId = 2,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

        context.SaveChanges();
    }
}
