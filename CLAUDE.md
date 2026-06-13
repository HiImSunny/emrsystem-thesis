# Hướng dẫn Phát triển EMRSystem với Claude

Tài liệu này ghi lại các quyết định kiến trúc, quy ước code và hướng dẫn cho việc tiếp tục phát triển hệ thống với sự hỗ trợ của Claude AI.

## Kiến trúc & Quy ước

### 1. Cấu trúc Dự án (3-Tier Architecture)

```
EMRSystem/
├── src/
│   ├── EMRSystem.Web/              # Presentation Layer
│   │   ├── Controllers/            # API Controllers
│   │   ├── Views/                  # Razor Views (MVC)
│   │   ├── wwwroot/               # Static files (CSS, JS, images)
│   │   └── Program.cs             # App configuration
│   │
│   ├── EMRSystem.Core/            # Business Logic Layer
│   │   ├── Services/              # Business logic (JwtService)
│   │   ├── Interfaces/            # Service contracts
│   │   ├── DTOs/                  # Data Transfer Objects
│   │   ├── Helpers/               # Utilities (encryption, etc.)
│   │   └── Validators/            # FluentValidation
│   │
│   └── EMRSystem.Infrastructure/  # Data Access Layer
│       ├── Data/
│       │   ├── ApplicationDbContext.cs
│       │   └── Migrations/
│       ├── Entities/              # EF Core models
│       ├── Services/              # Data-dependent services (AuthService)
│       └── Repositories/          # Data access (future)
```

### 2. Dependency Rules

**QUAN TRỌNG:**
- `Core` KHÔNG được reference `Infrastructure`
- `Infrastructure` CÓ THỂ reference `Core`
- `Web` reference cả `Core` và `Infrastructure`

**Lý do:**
- Services cần truy cập DB (như `AuthService`) phải nằm trong `Infrastructure`, không phải `Core`
- `Core` chỉ chứa business logic thuần túy và interfaces

### 3. Quy ước Đặt tên

#### Entities (Infrastructure/Entities/)
```csharp
[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual Role Role { get; set; } = null!;
}
```

#### DTOs (Core/DTOs/)
```csharp
public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserInfoDto User { get; set; } = null!;
}
```

#### API Response Format
```csharp
// Success
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

// Error
public class ApiErrorResponse
{
    public bool Success { get; set; } = false;
    public ErrorDetail Error { get; set; } = null!;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
```

### 4. Database Migration Workflow

```bash
# Tạo migration mới
dotnet ef migrations add MigrationName --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web

# Apply migration
dotnet ef database update --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web

# Rollback migration
dotnet ef database update PreviousMigrationName --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web

# Remove last migration (chưa apply)
dotnet ef migrations remove --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

### 5. Seed Data trong DbContext

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    
    // Fluent API configuration
    modelBuilder.Entity<User>(entity =>
    {
        entity.HasIndex(e => e.Username).IsUnique();
        entity.HasOne(e => e.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    });
    
    // Seed data
    SeedData(modelBuilder);
}

private void SeedData(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Role>().HasData(
        new Role { RoleId = 1, RoleName = "Admin", ... }
    );
}
```

## Bảo mật

### 1. Mã hóa Dữ liệu Nhạy cảm (AES-256)

**Các trường cần mã hóa:**
- `Patients.IdCard` (CCCD)
- `Patients.Phone`
- Backup files (`.bak`)

**Quy trình:**
1. Client gửi dữ liệu thô qua HTTPS
2. Service Layer mã hóa trước khi lưu DB
3. Service Layer giải mã khi trả về cho client có quyền

**Khóa mã hóa:**
- Lưu trong biến môi trường `AES_ENCRYPTION_KEY`
- KHÔNG hardcode trong code
- KHÔNG commit vào Git

### 2. JWT Configuration

**Access Token:**
- Expiration: 60 phút
- Algorithm: HS256
- Claims: UserId, Username, Role

**Refresh Token:**
- Expiration: 7 ngày
- Random 64-byte base64 string
- Lưu trong DB với trạng thái `IsRevoked`

**Secret Key:**
- Tối thiểu 32 ký tự
- Lưu trong biến môi trường `JWT_SECRET_KEY`

### 3. Password Hashing

```csharp
// Hash password (khi tạo user)
string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 11);

// Verify password (khi login)
bool isValid = BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
```

## UI Design System (Clinical Clarity)

### Color Palette
```css
:root {
  --primary: #002596;      /* Navy Blue - sidebar, buttons */
  --secondary: #E8FAFC;    /* Light cyan - backgrounds */
  --accent: #10D981;       /* Green - success, highlights */
  --text-primary: #1F2937; /* Dark gray - body text */
  --text-secondary: #6B7280; /* Medium gray - labels */
}
```

### Typography
- **Font Family:** Inter
- **Headings:** 600 weight
- **Body:** 400 weight
- **Labels:** 500 weight

### Sidebar
- Width: 200px
- Background: `#002596` (Navy)
- Text: White
- Active item: `#10D981` accent

### Components
- **Buttons:** Rounded corners (6px), primary color
- **Inputs:** Border `#D1D5DB`, focus ring accent color
- **Cards:** White background, subtle shadow
- **Tables:** Striped rows, hover effect

## Workflow Phát triển

### Phase 3: Module Bệnh nhân & Lịch hẹn

**Entities cần tạo:**
1. `Patient` (với mã hóa `IdCard`, `Phone`)
2. `Department`
3. `Doctor`
4. `Appointment`
5. `AppointmentStatus`

**Services cần implement:**
1. `IEncryptionService` - AES-256 encryption/decryption
2. `IPatientService` - CRUD bệnh nhân
3. `IAppointmentService` - Quản lý lịch hẹn

**API Endpoints:**
- `GET /api/patients` - Danh sách bệnh nhân (phân trang, tìm kiếm)
- `POST /api/patients` - Đăng ký bệnh nhân mới
- `GET /api/patients/{id}` - Chi tiết bệnh nhân
- `PATCH /api/patients/{id}` - Cập nhật thông tin
- `GET /api/appointments` - Danh sách lịch hẹn
- `POST /api/appointments` - Tạo lịch hẹn
- `PATCH /api/appointments/{id}/status` - Cập nhật trạng thái

### Phase 4: AI Service & Module Khám bệnh

**Python Flask Service:**
```
src/EMRSystem.AI/
├── app.py                 # Flask app
├── models/                # Trained ML models
├── services/
│   └── prediction_service.py
├── requirements.txt
└── config.py
```

**ML Models:**
- Random Forest
- SVM
- Logistic Regression

**API Integration:**
- `POST /api/medical-records/{id}/ai-predict` - Gọi AI service
- `POST /api/medical-records/{id}/ai-feedback` - Feedback từ bác sĩ

## Testing

### Unit Tests
```bash
dotnet test tests/EMRSystem.Tests.Unit
```

### Integration Tests (Future)
```bash
dotnet test tests/EMRSystem.Tests.Integration
```

## Deployment

### Development
```bash
dotnet run --project src/EMRSystem.Web
```

### Production
```bash
dotnet publish src/EMRSystem.Web -c Release -o ./publish
```

**Environment Variables (Production):**
```bash
CONNECTION_STRING="Server=prod-server;Database=EMRSystem;..."
JWT_SECRET_KEY="production-secret-key-64-characters-minimum"
AES_ENCRYPTION_KEY="base64-encoded-32-byte-key"
ASPNETCORE_ENVIRONMENT="Production"
```

## Troubleshooting

### Build Errors

**Error:** `The type or namespace name 'Infrastructure' does not exist`
- **Cause:** Core đang reference Infrastructure
- **Fix:** Di chuyển service sang Infrastructure layer

**Error:** `dotnet-ef does not exist`
- **Fix:** `dotnet tool install --global dotnet-ef`

**Error:** `Microsoft.EntityFrameworkCore.Design not found`
- **Fix:** `dotnet add src/EMRSystem.Web package Microsoft.EntityFrameworkCore.Design`

### Migration Errors

**Error:** `Build failed`
- Chạy `dotnet build` để xem lỗi chi tiết
- Fix lỗi compile trước khi tạo migration

**Error:** `No DbContext found`
- Đảm bảo `ApplicationDbContext` được register trong `Program.cs`
- Kiểm tra connection string

## Git Workflow

### .gitignore
```
bin/
obj/
*.user
*.suo
appsettings.Development.json
.env
.vs/
```

### Commit Messages
```
feat: Add patient registration API
fix: Resolve JWT token expiration issue
docs: Update README with deployment guide
refactor: Move AuthService to Infrastructure layer
```

### Branch Strategy
- `main` - Production-ready code
- `develop` - Development branch
- `feature/patient-module` - Feature branches
- `hotfix/security-patch` - Hotfix branches

## Tài liệu Tham khảo

- `knowledge_part_1.md` đến `knowledge_part_5.md` - Kiến thức từ luận văn
- `development_plan.md` - Lộ trình phát triển chi tiết
- `api_spec.md` - Đặc tả API đầy đủ
- `auth_matrix.md` - Ma trận phân quyền
- `seed_data.sql` - Dữ liệu mẫu
- `designs/` - UI mockups (reference only)

## Lưu ý Quan trọng

1. **KHÔNG commit secrets** vào Git (connection strings, JWT keys, encryption keys)
2. **Luôn hash password** với BCrypt trước khi lưu DB
3. **Mã hóa dữ liệu nhạy cảm** (CCCD, SĐT) với AES-256
4. **Ghi audit log** cho mọi hành động của Admin và Doctor
5. **Validate input** ở cả client và server
6. **Use parameterized queries** để tránh SQL injection (EF Core tự động làm)
7. **HTTPS bắt buộc** trong production
8. **UI mockups chỉ là tham khảo** - xây dựng UI system nhất quán theo Clinical Clarity

## External Tools Reference

### MarkItDown (microsoft/markitdown)
- **Repo:** https://github.com/microsoft/markitdown
- **Công dụng:** Convert PDF, Word, Excel, PowerPoint, HTML, images, audio sang Markdown
- **Cài đặt:** `pip install 'markitdown[all]'`
- **Dùng CLI:** `markitdown file.pdf -o output.md`
- **Dùng Python:** `from markitdown import MarkItDown`
- **Sao:** 112K+

## Contact

Nếu có vấn đề khi phát triển, tham khảo:
1. README.md - Hướng dẫn cài đặt và API
2. File này (CLAUDE.md) - Quy ước và kiến trúc
3. development_plan.md - Lộ trình chi tiết
4. api_spec.md - Đặc tả API đầy đủ
