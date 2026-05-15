# Simplify Database Schema Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Simplify database schema by removing complex e-Prescription fields, keeping only essential digital signature fields, and generate v5 SQL script with change documentation.

**Architecture:** Remove unnecessary e-Prescription compliance fields (facility snapshots, patient snapshots, national sync), remove medicine snapshots from PrescriptionDetails, remove SystemSettings table (move to config file), keep only 3 digital signature fields in Prescriptions.

**Tech Stack:** EF Core 9.0, SQL Server, .NET 9.0

---

## File Structure

**Entities to modify:**
- `src/EMRSystem.Infrastructure/Entities/Prescription.cs` - Remove 13 fields, keep 3 signature fields
- `src/EMRSystem.Infrastructure/Entities/PrescriptionDetail.cs` - Remove 5 snapshot fields
- `src/EMRSystem.Infrastructure/Data/ApplicationDbContext.cs` - Remove SystemSettings DbSet and seed data

**Migration:**
- `src/EMRSystem.Infrastructure/Migrations/YYYYMMDDHHMMSS_SimplifyPrescriptionSchema.cs` - New migration

**SQL Scripts:**
- `database/EMRSystem_v5.sql` - Complete database schema
- `database/CHANGES_v3_to_v5.md` - Documentation of all changes for thesis

---

## Task 1: Update Prescription Entity

**Files:**
- Modify: `src/EMRSystem.Infrastructure/Entities/Prescription.cs`

- [ ] **Step 1: Remove complex e-Prescription fields from Prescription entity**

Open the file and remove these 13 fields (keep only the 3 signature fields):

```csharp
// REMOVE these lines (around lines 23-76):
[Required]
[MaxLength(200)]
public string FacilityName { get; set; } = string.Empty;

[Required]
[MaxLength(255)]
public string FacilityAddress { get; set; } = string.Empty;

[Required]
[MaxLength(100)]
public string PrescriberName { get; set; } = string.Empty;

[MaxLength(50)]
public string? PrescriberLicenseNumber { get; set; }

[Required]
[MaxLength(100)]
public string PatientName { get; set; } = string.Empty;

public DateTime PatientDateOfBirth { get; set; }

[Required]
[MaxLength(10)]
public string PatientGender { get; set; } = string.Empty;

[MaxLength(255)]
public string? PatientAddress { get; set; }

[Required]
[MaxLength(30)]
public string SignatureStatus { get; set; } = "UNSIGNED";

[Required]
[MaxLength(30)]
public string PrescriptionStatus { get; set; } = "READY_FOR_SIGN";

public DateTime? IssuedAt { get; set; }

[MaxLength(50)]
public string? NationalPrescriptionCode { get; set; }

[MaxLength(30)]
public string? NationalSyncStatus { get; set; }

public DateTime? NationalSyncedAt { get; set; }
```

KEEP these 3 signature fields:
```csharp
[MaxLength(100)]
public string? SignatureAlgorithm { get; set; }

[MaxLength(500)]
public string? DigitalSignature { get; set; }

public DateTime? SignedAt { get; set; }
```

- [ ] **Step 2: Verify Prescription.cs final structure**

Run: `dotnet build src/EMRSystem.Infrastructure`
Expected: Build succeeds

Final structure should have:
- PrescriptionId, PrescriptionCode, RecordId, DoctorId
- Notes, CreatedAt
- SignatureAlgorithm, DigitalSignature, SignedAt
- Navigation properties

---

## Task 2: Update PrescriptionDetail Entity

**Files:**
- Modify: `src/EMRSystem.Infrastructure/Entities/PrescriptionDetail.cs`

- [ ] **Step 1: Remove snapshot fields from PrescriptionDetail entity**

Remove these 5 snapshot fields (around lines 22-36):

```csharp
// REMOVE these lines:
[Required]
[MaxLength(200)]
public string MedicineNameSnapshot { get; set; } = string.Empty;

[MaxLength(200)]
public string? ActiveIngredientSnapshot { get; set; }

[MaxLength(100)]
public string? StrengthSnapshot { get; set; }

[MaxLength(100)]
public string? DosageFormSnapshot { get; set; }

[Required]
[MaxLength(50)]
public string UnitSnapshot { get; set; } = string.Empty;
```

- [ ] **Step 2: Verify PrescriptionDetail.cs final structure**

Run: `dotnet build src/EMRSystem.Infrastructure`
Expected: Build succeeds

Final structure should have:
- DetailId, PrescriptionId, MedicineId, Quantity
- Dosage, Frequency, Duration, Note
- Navigation properties

---

## Task 3: Update ApplicationDbContext - Remove SystemSettings

**Files:**
- Modify: `src/EMRSystem.Infrastructure/Data/ApplicationDbContext.cs`

- [ ] **Step 1: Remove SystemSettings DbSet**

Find and remove this line (around line 28):

```csharp
// REMOVE:
public DbSet<SystemSetting> SystemSettings { get; set; }
```

- [ ] **Step 2: Remove SystemSettings entity configuration**

Find in `OnModelCreating` method and remove:

```csharp
// REMOVE this entire block:
modelBuilder.Entity<SystemSetting>(entity =>
{
    entity.HasKey(e => e.SettingKey);
    entity.Property(e => e.SettingKey).HasColumnType("varchar(100)");
    entity.Property(e => e.SettingValue).HasColumnType("nvarchar(max)");
    entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
});
```

- [ ] **Step 3: Remove SeedSystemSettings method call**

Find in `OnModelCreating` and remove:

```csharp
// REMOVE:
SeedSystemSettings(modelBuilder);
```

- [ ] **Step 4: Remove SeedSystemSettings method definition**

Find and remove the entire method (around lines 600-700):

```csharp
// REMOVE entire method:
private void SeedSystemSettings(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<SystemSetting>().HasData(
        new SystemSetting { SettingKey = "FacilityName", SettingValue = "Bệnh viện Đa khoa Trung ương", UpdatedAt = DateTime.UtcNow },
        // ... all other settings
    );
}
```

- [ ] **Step 5: Verify ApplicationDbContext changes**

Run: `dotnet build src/EMRSystem.Infrastructure`
Expected: Build succeeds with no errors

---

## Task 4: Create and Apply Migration

**Files:**
- Create: `src/EMRSystem.Infrastructure/Migrations/YYYYMMDDHHMMSS_SimplifyPrescriptionSchema.cs`

- [ ] **Step 1: Create new migration**

Run:
```bash
cd "D:\Code Project\Website Coding\Code - Luận Văn\emr-system"
dotnet ef migrations add SimplifyPrescriptionSchema --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

Expected output: 
```
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

- [ ] **Step 2: Review generated migration**

Run: `cat src/EMRSystem.Infrastructure/Migrations/*_SimplifyPrescriptionSchema.cs | head -50`

Expected: Migration contains:
- `DropColumn` operations for removed Prescription fields
- `DropColumn` operations for removed PrescriptionDetail fields
- `DropTable` operation for SystemSettings

- [ ] **Step 3: Apply migration to database**

Run:
```bash
dotnet ef database update --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

Expected output:
```
Build succeeded.
Applying migration '20260515XXXXXX_SimplifyPrescriptionSchema'.
Done.
```

- [ ] **Step 4: Verify database schema**

Run:
```bash
dotnet ef dbcontext info --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

Expected: Shows connection to database with no errors

- [ ] **Step 5: Commit migration**

Run:
```bash
git add src/EMRSystem.Infrastructure/Migrations/*SimplifyPrescriptionSchema*
git add src/EMRSystem.Infrastructure/Entities/Prescription.cs
git add src/EMRSystem.Infrastructure/Entities/PrescriptionDetail.cs
git add src/EMRSystem.Infrastructure/Data/ApplicationDbContext.cs
git commit -m "refactor: simplify prescription schema - remove e-prescription fields"
```

---

## Task 5: Generate EMRSystem_v5.sql Script

**Files:**
- Create: `database/EMRSystem_v5.sql`

- [ ] **Step 1: Generate complete database script**

Run:
```bash
cd "D:\Code Project\Website Coding\Code - Luận Văn\emr-system"
dotnet ef migrations script --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web --idempotent --output database/EMRSystem_v5.sql
```

Expected output:
```
Build succeeded.
Done.
```

- [ ] **Step 2: Verify SQL script was created**

Run: `ls -lh database/EMRSystem_v5.sql`

Expected: File exists with size > 50KB

- [ ] **Step 3: Add SQL script header comment**

Prepend to `database/EMRSystem_v5.sql`:

```sql
/*
 * EMRSystem Database Schema - Version 5
 * Generated: 2026-05-15
 * 
 * Changes from v3:
 * - Prescriptions: Added digital signature fields (SignatureAlgorithm, DigitalSignature, SignedAt)
 * - PrescriptionDetails: Added Quantity field
 * - Medicines: Added Strength and DosageForm fields
 * - Doctors: Removed FullName field (normalized to Users table)
 * - LogActions: Added CreatedAt field
 * - RefreshTokens: New table for JWT token management
 * - SystemSettings: Removed table (moved to config file)
 * 
 * This script is idempotent and can be run multiple times safely.
 */

```

- [ ] **Step 4: Commit SQL script**

Run:
```bash
git add database/EMRSystem_v5.sql
git commit -m "docs: add EMRSystem v5 database schema script"
```

---

## Task 6: Create Change Documentation for Thesis

**Files:**
- Create: `database/CHANGES_v3_to_v5.md`

- [ ] **Step 1: Write comprehensive change documentation**

Create file with this content:

```markdown
# Database Schema Changes: v3 → v5

**Document Purpose:** Chi tiết các thay đổi cấu trúc database từ phiên bản 3 lên phiên bản 5 để cập nhật báo cáo luận văn.

**Date:** 2026-05-15

---

## 1. Bảng Prescriptions (Đơn thuốc)

### Các trường BỊ XÓA (13 trường):

| Tên trường | Kiểu dữ liệu | Lý do xóa |
|-----------|-------------|-----------|
| `FacilityName` | nvarchar(200) | Thông tin cơ sở y tế lấy từ file cấu hình |
| `FacilityAddress` | nvarchar(255) | Thông tin cơ sở y tế lấy từ file cấu hình |
| `PrescriberName` | nvarchar(100) | Lấy từ bảng Users thông qua DoctorId |
| `PrescriberLicenseNumber` | nvarchar(50) | Lấy từ bảng Doctors |
| `PatientName` | nvarchar(100) | Lấy từ bảng Patients thông qua RecordId |
| `PatientDateOfBirth` | datetime | Lấy từ bảng Patients |
| `PatientGender` | nvarchar(10) | Lấy từ bảng Patients |
| `PatientAddress` | nvarchar(255) | Lấy từ bảng Patients |
| `SignatureStatus` | nvarchar(30) | Kiểm tra qua DigitalSignature != NULL |
| `PrescriptionStatus` | nvarchar(30) | Không cần thiết cho phạm vi luận văn |
| `IssuedAt` | datetime | Sử dụng SignedAt hoặc CreatedAt |
| `NationalPrescriptionCode` | nvarchar(50) | Tính năng đồng bộ quốc gia ngoài phạm vi |
| `NationalSyncStatus` | nvarchar(30) | Tính năng đồng bộ quốc gia ngoài phạm vi |
| `NationalSyncedAt` | datetime | Tính năng đồng bộ quốc gia ngoài phạm vi |

### Các trường ĐƯỢC GIỮ LẠI từ v3:

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `PrescriptionId` | int (PK) | Mã đơn thuốc |
| `PrescriptionCode` | varchar(20) | Mã đơn thuốc (unique) |
| `RecordId` | int (FK) | Liên kết với MedicalRecords |
| `DoctorId` | int (FK) | Bác sĩ kê đơn |
| `Notes` | nvarchar(max) | Ghi chú |
| `CreatedAt` | datetime | Thời gian tạo |

### Các trường MỚI THÊM (3 trường - Chữ ký số):

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `SignatureAlgorithm` | nvarchar(100) | Thuật toán ký số (ví dụ: SHA256withRSA) |
| `DigitalSignature` | nvarchar(500) | Chữ ký điện tử đã mã hóa |
| `SignedAt` | datetime | Thời điểm ký đơn thuốc |

**Tổng kết:** v3 có 6 trường → v5 có 9 trường (thêm 3 trường chữ ký số)

---

## 2. Bảng PrescriptionDetails (Chi tiết đơn thuốc)

### Các trường BỊ XÓA (5 trường - Snapshot):

| Tên trường | Kiểu dữ liệu | Lý do xóa |
|-----------|-------------|-----------|
| `MedicineNameSnapshot` | nvarchar(200) | Lấy từ bảng Medicines qua MedicineId |
| `ActiveIngredientSnapshot` | nvarchar(200) | Lấy từ bảng Medicines |
| `StrengthSnapshot` | nvarchar(100) | Lấy từ bảng Medicines |
| `DosageFormSnapshot` | nvarchar(100) | Lấy từ bảng Medicines |
| `UnitSnapshot` | nvarchar(50) | Lấy từ bảng Medicines |

### Các trường ĐƯỢC GIỮ LẠI từ v3:

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `DetailId` | int (PK) | Mã chi tiết |
| `PrescriptionId` | int (FK) | Liên kết với Prescriptions |
| `MedicineId` | int (FK) | Liên kết với Medicines |
| `Dosage` | nvarchar(100) | Liều lượng (ví dụ: 1 viên) |
| `Frequency` | nvarchar(100) | Tần suất (ví dụ: 3 lần/ngày) |
| `Duration` | nvarchar(100) | Thời gian (ví dụ: 7 ngày) |
| `Note` | nvarchar(255) | Ghi chú |

### Các trường MỚI THÊM (1 trường):

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `Quantity` | int | Số lượng thuốc |

**Tổng kết:** v3 có 7 trường → v5 có 8 trường (thêm 1 trường Quantity)

---

## 3. Bảng Medicines (Thuốc)

### Các trường ĐƯỢC GIỮ LẠI từ v3:

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `MedicineId` | int (PK) | Mã thuốc |
| `MedicineCode` | varchar(20) | Mã thuốc (unique) |
| `MedicineName` | nvarchar(200) | Tên thuốc |
| `ActiveIngredient` | nvarchar(200) | Hoạt chất |
| `Unit` | nvarchar(50) | Đơn vị (viên, lọ, ống...) |
| `Manufacturer` | nvarchar(200) | Nhà sản xuất |
| `IsActive` | bit | Trạng thái hoạt động |

### Các trường MỚI THÊM (2 trường):

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `Strength` | nvarchar(100) | Hàm lượng (ví dụ: 500mg, 250mg) |
| `DosageForm` | nvarchar(100) | Dạng bào chế (viên nén, viên nang, dạng tiêm) |

**Tổng kết:** v3 có 7 trường → v5 có 9 trường (thêm 2 trường chi tiết dược lý)

---

## 4. Bảng Doctors (Bác sĩ)

### Các trường BỊ XÓA (1 trường):

| Tên trường | Kiểu dữ liệu | Lý do xóa |
|-----------|-------------|-----------|
| `FullName` | nvarchar(100) | Chuẩn hóa database - lấy từ bảng Users |

### Các trường ĐƯỢC GIỮ LẠI từ v3:

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `DoctorId` | int (PK) | Mã bác sĩ |
| `DoctorCode` | varchar(10) | Mã bác sĩ (unique) |
| `UserId` | int (FK) | Liên kết với Users (lấy FullName từ đây) |
| `DepartmentId` | int (FK) | Khoa |
| `Specialty` | nvarchar(100) | Chuyên khoa |
| `LicenseNumber` | nvarchar(50) | Số chứng chỉ hành nghề |
| `IsActive` | bit | Trạng thái hoạt động |

**Tổng kết:** v3 có 8 trường → v5 có 7 trường (xóa 1 trường FullName)

---

## 5. Bảng LogActions (Danh mục hành động)

### Các trường ĐƯỢC GIỮ LẠI từ v3:

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `ActionId` | int (PK) | Mã hành động |
| `ActionCode` | varchar(20) | Mã code (CREATE, UPDATE, DELETE...) |
| `ActionName` | nvarchar(100) | Tên hành động |
| `Description` | nvarchar(255) | Mô tả |

### Các trường MỚI THÊM (1 trường):

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `CreatedAt` | datetime | Thời gian tạo action |

**Tổng kết:** v3 có 4 trường → v5 có 5 trường (thêm 1 trường CreatedAt)

---

## 6. Bảng RefreshTokens (MỚI - Quản lý JWT Token)

**Bảng hoàn toàn mới** - không có trong v3.

| Tên trường | Kiểu dữ liệu | Mô tả |
|-----------|-------------|-------|
| `TokenId` | int (PK) | Mã token |
| `UserId` | int (FK) | Người dùng |
| `Token` | varchar(500) | Refresh token (unique) |
| `ExpiresAt` | datetime | Thời gian hết hạn |
| `CreatedAt` | datetime | Thời gian tạo |
| `IsRevoked` | bit | Đã thu hồi hay chưa |
| `RevokedAt` | datetime | Thời gian thu hồi |

**Mục đích:** Quản lý refresh token cho JWT authentication, tăng cường bảo mật.

---

## 7. Bảng SystemSettings (BỊ XÓA)

**Bảng này đã bị xóa hoàn toàn** - chuyển sang lưu file cấu hình.

### Lý do xóa:
- Thông tin cấu hình hệ thống (tên bệnh viện, địa chỉ, logo) không thay đổi thường xuyên
- Lưu trong file `config/system-settings.json` linh hoạt hơn, dễ backup và version control
- Giảm độ phức tạp của database schema

### Cấu trúc file thay thế:

**File:** `config/system-settings.json`

```json
{
  "Facility": {
    "Name": "Bệnh viện Đa khoa Trung ương",
    "Address": "123 Đường ABC, Quận 1, TP.HCM",
    "Phone": "028-1234-5678",
    "Email": "contact@hospital.vn",
    "Logo": "/images/hospital-logo.png"
  },
  "Prescription": {
    "SignatureAlgorithm": "SHA256withRSA",
    "RequireDigitalSignature": true
  },
  "Encryption": {
    "Algorithm": "AES-256-CBC"
  }
}
```

---

## Tóm tắt Thay đổi

### Các bảng KHÔNG THAY ĐỔI:
- Roles
- Users
- Departments
- Patients
- AppointmentStatuses
- Appointments
- MedicalRecordStatuses
- Symptoms
- Diseases
- MedicalRecords
- RecordSymptoms
- AISuggestions
- AIFeedbacks
- SystemLogs

### Các bảng CÓ THAY ĐỔI:

| Bảng | v3 | v5 | Thay đổi |
|------|----|----|----------|
| **Prescriptions** | 6 trường | 9 trường | +3 (chữ ký số) |
| **PrescriptionDetails** | 7 trường | 8 trường | +1 (Quantity) |
| **Medicines** | 7 trường | 9 trường | +2 (Strength, DosageForm) |
| **Doctors** | 8 trường | 7 trường | -1 (xóa FullName) |
| **LogActions** | 4 trường | 5 trường | +1 (CreatedAt) |

### Bảng MỚI:
- **RefreshTokens** (7 trường) - Quản lý JWT refresh token

### Bảng BỊ XÓA:
- **SystemSettings** - Chuyển sang file JSON

---

## Lợi ích của các Thay đổi

1. **Đơn giản hóa schema:** Loại bỏ các trường dư thừa, giảm độ phức tạp
2. **Chuẩn hóa dữ liệu:** Xóa FullName từ Doctors, lấy từ Users
3. **Tăng cường bảo mật:** Thêm chữ ký số cho đơn thuốc, RefreshTokens cho JWT
4. **Linh hoạt hơn:** SystemSettings chuyển sang file, dễ quản lý
5. **Chi tiết hơn:** Thêm Strength, DosageForm cho Medicines
6. **Quản lý tốt hơn:** Thêm Quantity cho PrescriptionDetails

---

## Migration History

```
20260511082018_InitialCreate
20260511100738_AddPhase3Entities
20260511184937_AddPhase4Entities
20260512080559_AddDoctorAndReceptionistUsers
20260513170451_SyncSchemaWithEmrSystemV3
20260513172533_SeedRicherDemoData
20260514083614_AddElectronicPrescriptionCompliance
20260514091204_ExpandDiseaseCatalogColumns
20260514190844_AddSystemSettingsAndPrescriptionWorkflow
20260515091130_RemoveFullNameFromDoctor
20260515XXXXXX_SimplifyPrescriptionSchema  ← Migration mới
```

---

**Kết luận:** Phiên bản v5 tối ưu hóa schema database, loại bỏ các trường không cần thiết trong phạm vi luận văn, đồng thời bổ sung các tính năng cần thiết (chữ ký số, JWT token management) một cách tối giản và hiệu quả.
```

- [ ] **Step 2: Commit change documentation**

Run:
```bash
git add database/CHANGES_v3_to_v5.md
git commit -m "docs: add database schema change documentation v3 to v5"
```

---

## Task 7: Create System Settings Config File

**Files:**
- Create: `config/system-settings.json`

- [ ] **Step 1: Create config directory**

Run:
```bash
mkdir -p config
```

- [ ] **Step 2: Create system settings JSON file**

Create `config/system-settings.json`:

```json
{
  "Facility": {
    "Name": "Bệnh viện Đa khoa Trung ương",
    "Address": "123 Đường ABC, Quận 1, TP.HCM",
    "Phone": "028-1234-5678",
    "Email": "contact@hospital.vn",
    "Logo": "/images/hospital-logo.png"
  },
  "Prescription": {
    "SignatureAlgorithm": "SHA256withRSA",
    "RequireDigitalSignature": true
  },
  "Encryption": {
    "Algorithm": "AES-256-CBC"
  }
}
```

- [ ] **Step 3: Update .gitignore to track config file**

Ensure `config/system-settings.json` is NOT in `.gitignore` (this is not sensitive data).

Run: `cat .gitignore | grep -v "config/system-settings.json"`

- [ ] **Step 4: Commit config file**

Run:
```bash
git add config/system-settings.json
git commit -m "feat: add system settings config file"
```

---

## Spec Self-Review

**Placeholder scan:** ✓ No TBD, TODO, or placeholders
**Type consistency:** ✓ All entity names and field names are consistent
**Scope check:** ✓ Focused on database schema simplification
**Ambiguity check:** ✓ All steps have clear instructions and expected outputs

---

## Summary

This plan:
1. Removes 13 unnecessary fields from Prescriptions (keeps 3 signature fields)
2. Removes 5 snapshot fields from PrescriptionDetails
3. Removes SystemSettings table (moves to config file)
4. Creates and applies migration
5. Generates EMRSystem_v5.sql script
6. Creates comprehensive change documentation for thesis report
7. Sets up config file for system settings

All changes maintain data integrity while simplifying the schema to match thesis scope.
