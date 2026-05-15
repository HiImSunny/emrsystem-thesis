# Thay đổi từ EMRSystem v3 sang v4

## Ngày: 2025-05-15

## Thay đổi chính

### 1. Bảng Doctors
**Đã xóa:**
- `FullName` (nvarchar(100)) - Không còn lưu trữ tên bác sĩ trực tiếp trong bảng Doctors

**Lý do:**
- Tránh duplicate data giữa bảng Users và Doctors
- FullName giờ được join từ bảng Users thông qua UserId foreign key
- Đảm bảo tính nhất quán: khi User.FullName thay đổi, không cần sync sang Doctor.FullName

### 2. Migration đã apply
- Migration: `20260515091130_RemoveFullNameFromDoctor`
- Đã drop column `FullName` từ bảng `Doctors`

### 3. Code changes
**Services đã cập nhật:**
- `DoctorService.cs`: Queries giờ join `Doctor.User.FullName` thay vì `Doctor.FullName`
- `AppointmentService.cs`: Cập nhật search và mapping để dùng `Doctor.User.FullName`
- `MedicalRecordService.cs`: Cập nhật mapping để dùng `Doctor.User.FullName`
- `PrescriptionService.cs`: Cập nhật queries và mapping để dùng `Doctor.User.FullName`
- `UserService.cs`: Xóa method `SyncDoctorNameAsync()` (không còn cần thiết)

**Seed data đã cập nhật:**
- `BuildSeedDoctors()`: Xóa FullName khỏi seed data
- `BuildSeedPrescriptions()`: Lấy PrescriberName từ Users dictionary thay vì Doctor.FullName

### 4. Cấu trúc Doctors table hiện tại (v4)
```sql
CREATE TABLE [Doctors] (
    [DoctorId] int NOT NULL IDENTITY,
    [DoctorCode] varchar(10) NOT NULL,
    [UserId] int NULL,
    [DepartmentId] int NOT NULL,
    [Specialty] nvarchar(100) NOT NULL,
    [LicenseNumber] varchar(50) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([DoctorId]),
    CONSTRAINT [FK_Doctors_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([DepartmentId]),
    CONSTRAINT [FK_Doctors_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
```

### 5. Cách query FullName của Doctor
**Trước (v3):**
```csharp
var doctorName = doctor.FullName;
```

**Sau (v4):**
```csharp
var doctorName = doctor.User != null ? doctor.User.FullName : string.Empty;
```

## Lưu ý quan trọng
- Tất cả queries liên quan đến Doctor phải include User để lấy FullName
- Seed data giờ không còn FullName trong Doctor entities
- Database schema đã được đồng bộ với code thông qua migration
