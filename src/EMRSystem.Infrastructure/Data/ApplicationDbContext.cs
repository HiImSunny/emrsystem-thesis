using Microsoft.EntityFrameworkCore;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Auth & System
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<LogAction> LogActions { get; set; }
    public DbSet<SystemLog> SystemLogs { get; set; }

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

        // Seed default Admin user (password: Password123)
        // BCrypt hash for "Password123" with work factor 11
        string adminPasswordHash = "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.";

        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                Username = "admin_khang",
                PasswordHash = adminPasswordHash,
                FullName = "Lương Duy Khang",
                Email = "khang.admin@emr.vn",
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
