using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.Role)
            .Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                FullName = u.FullName,
                Email = u.Email,
                RoleId = u.RoleId,
                RoleName = u.Role.RoleName,
                DoctorId = _context.Doctors
                    .Where(d => d.UserId == u.UserId && d.IsActive)
                    .Select(d => (int?)d.DoctorId)
                    .FirstOrDefault(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();
    }

    public async Task<UserDto?> GetUserByIdAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        return user == null ? null : MapUser(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (existingUser != null)
            throw new InvalidOperationException("Username already exists");

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var existingEmail = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingEmail != null)
                throw new InvalidOperationException("Email already exists");
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 11),
            FullName = dto.FullName,
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email,
            RoleId = dto.RoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        await _context.Entry(user).Reference(u => u.Role).LoadAsync();
        await SyncDoctorNameAsync(user.UserId, user.FullName);

        return MapUser(user);
    }

    public async Task<UserDto?> UpdateUserAsync(int userId, UpdateUserDto dto)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.FullName))
            user.FullName = dto.FullName;

        if (dto.Email != null)
        {
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var existingEmail = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == dto.Email && u.UserId != userId);

                if (existingEmail != null)
                    throw new InvalidOperationException("Email already exists");

                user.Email = dto.Email;
            }
            else
            {
                user.Email = null;
            }
        }

        if (dto.RoleId.HasValue)
            user.RoleId = dto.RoleId.Value;

        await _context.SaveChangesAsync();

        if (dto.RoleId.HasValue)
            await _context.Entry(user).Reference(u => u.Role).LoadAsync();

        await SyncDoctorNameAsync(user.UserId, user.FullName);
        return MapUser(user);
    }

    public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 11);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return false;

        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            throw new InvalidOperationException("Current password is incorrect");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 11);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateUserStatusAsync(int userId, bool isActive)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return false;

        user.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }
    private UserDto MapUser(User user)
    {
        return new UserDto
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = user.Role.RoleName,
            DoctorId = _context.Doctors
                .Where(d => d.UserId == user.UserId && d.IsActive)
                .Select(d => (int?)d.DoctorId)
                .FirstOrDefault(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }

    private async Task SyncDoctorNameAsync(int userId, string fullName)
    {
        var doctors = await _context.Doctors
            .Where(d => d.UserId == userId)
            .ToListAsync();

        if (doctors.Count == 0)
            return;

        foreach (var doctor in doctors)
        {
            doctor.FullName = fullName;
        }

        await _context.SaveChangesAsync();
    }
}
