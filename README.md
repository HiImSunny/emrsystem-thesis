# EMRSystem - Hệ thống Quản lý Bệnh án Điện tử tích hợp AI

Hệ thống quản lý bệnh án điện tử (Electronic Medical Records) với tích hợp AI hỗ trợ chẩn đoán, phát triển cho luận văn tốt nghiệp.

## Công nghệ sử dụng

### Backend
- **Framework:** ASP.NET Core 8.0 (MVC)
- **Database:** Microsoft SQL Server 2019+
- **ORM:** Entity Framework Core 8.0
- **Authentication:** JWT Bearer Token (Access + Refresh Token)
- **Password Hashing:** BCrypt.Net
- **API Documentation:** Swagger/OpenAPI

### AI Service (Phase 4) ✅
- **Language:** Python 3.14
- **Framework:** Flask 3.0
- **ML Libraries:** Scikit-learn 1.8, Pandas, NumPy
- **Models:** Random Forest, SVM, Logistic Regression
- **Ensemble:** Majority voting + confidence tie-break
- **Training data:** 800 synthetic samples generated from curated symptom/diagnosis profiles
- **Catalog:** ICD-10 official workbook `4469/QĐ-BYT 2020` extracted to local JSON and synced into the EMR disease table at startup

### Frontend (Dự kiến - Phase 3+)
- HTML5, CSS3, JavaScript
- Bootstrap 5
- Clinical Clarity Design System
  - Primary: `#002596` (Navy Blue)
  - Secondary: `#E8FAFC`
  - Accent: `#10D981`
  - Font: Inter

## Kiến trúc

```
EMRSystem/
├── src/
│   ├── EMRSystem.Web/              # Presentation Layer (Controllers, Views)
│   ├── EMRSystem.Core/             # Business Logic Layer (Services, DTOs, Interfaces)
│   ├── EMRSystem.Infrastructure/   # Data Access Layer (EF Core, Entities, Repositories)
│   └── EMRSystem.AI/               # AI Service (Flask, ML models)
├── tests/
│   └── EMRSystem.Tests.Unit/       # Unit Tests
└── docs/                           # Tài liệu tham khảo
```

## Tính năng đã hoàn thành

### Phase 1: Hạ tầng ✅
- [x] Khởi tạo solution ASP.NET Core
- [x] Cấu trúc 3-tier architecture
- [x] Cấu hình Entity Framework Core + SQL Server

### Phase 2: Xác thực & Phân quyền ✅
- [x] JWT Authentication (Access Token + Refresh Token)
- [x] 3 vai trò: Admin, Doctor, Receptionist
- [x] API Endpoints:
  - `POST /api/auth/login` - Đăng nhập
  - `POST /api/auth/refresh` - Làm mới token
  - `POST /api/auth/logout` - Đăng xuất
- [x] Seed data: 3 roles, 6 log actions, 1 admin user
- [x] Audit logging (SystemLogs)

### Phase 3: Module Bệnh nhân & Lịch hẹn ✅
- [x] Mã hóa dữ liệu nhạy cảm (AES-256): CCCD, SĐT
- [x] CRUD API bệnh nhân với encryption
- [x] Quản lý khoa (Departments)
- [x] Quản lý bác sĩ (Doctors)
- [x] Đặt lịch hẹn (Appointments)
- [x] 5 trạng thái lịch hẹn: Pending, Confirmed, Completed, Cancelled, No Show

### Phase 4: AI Service & Module Khám bệnh ✅
- [x] Flask AI microservice (Python)
- [x] 3 ML models: Random Forest, SVM, Logistic Regression
- [x] Ensemble voting cho dự đoán cuối
- [x] Synthetic training pipeline + trained runtime artifacts
- [x] ICD-10 catalog sync vào bảng `Disease`
- [x] Admin pages cho `Symptoms`, `Medicines`, `ICD-10`
- [x] API Endpoints:
  - `POST /api/medical-records` - Tạo hồ sơ khám
  - `GET /api/medical-records/{id}` - Chi tiết hồ sơ
  - `PATCH /api/medical-records/{id}/vital-signs` - Cập nhật sinh hiệu
  - `PATCH /api/medical-records/{id}/diagnosis` - Cập nhật chẩn đoán
  - `POST /api/medical-records/{id}/ai-predict` - Gợi ý AI
  - `POST /api/medical-records/{id}/ai-feedback` - Phản hồi từ bác sĩ
- [x] 10 entities: MedicalRecord, Symptom, Disease, AISuggestion, AIFeedback, Medicine, Prescription, etc.
- [x] Integration ASP.NET ↔ Flask qua HTTP

## Cài đặt

### Yêu cầu
- .NET 8.0 SDK
- SQL Server 2019+
- Python 3.14+ (cho AI service)
- Git

### Quick Start (Windows)

**Cách nhanh nhất:**
```bash
# 1. Clone repo
git clone https://github.com/HiImSunny/emrsystem-thesis.git
cd emrsystem-thesis

# 2. Tạo database
dotnet ef database update --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web

# 3. Setup Python venv (chỉ lần đầu)
cd src/EMRSystem.AI
python -m venv venv
venv\Scripts\pip install -r requirements.txt
cd ../..

# 4. Chạy tất cả
start.bat
```

Double-click `start.bat` → mở 2 terminal:
- Flask AI: http://localhost:5000
- ASP.NET: http://localhost:5173/swagger

### Bước 1: Clone repository
```bash
git clone https://github.com/HiImSunny/emrsystem-thesis.git
cd emrsystem-thesis
```

### Bước 2: Cấu hình môi trường

Tạo file `.env` hoặc set biến môi trường:

```bash
# Windows (PowerShell)
$env:CONNECTION_STRING="Server=localhost;Database=EMRSystem;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
$env:JWT_SECRET_KEY="your-secret-key-at-least-32-characters-long-for-security"
$env:AES_ENCRYPTION_KEY="base64-encoded-32-byte-key"

# Linux/Mac
export CONNECTION_STRING="Server=localhost;Database=EMRSystem;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
export JWT_SECRET_KEY="your-secret-key-at-least-32-characters-long-for-security"
export AES_ENCRYPTION_KEY="base64-encoded-32-byte-key"
```

**Lưu ý:** Thay `YourPassword` bằng mật khẩu SQL Server của bạn.

### Bước 3: Tạo database

```bash
dotnet ef database update --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

### Bước 4: Setup Python AI Service

```bash
cd src/EMRSystem.AI
python -m venv venv

# Windows
venv\Scripts\pip install -r requirements.txt

# Train artifacts
venv\Scripts\python train_models.py --samples 800 --seed 20260514

# Linux/Mac
source venv/bin/activate
pip install -r requirements.txt
cd ../..
```

### Bước 5: Chạy ứng dụng

**Option 1: Startup script (khuyến nghị)**
```bash
# Windows
start.bat

# Linux/Mac
chmod +x start.sh
./start.sh
```

**Option 2: Manual**
```bash
# Terminal 1: Flask AI
cd src/EMRSystem.AI
venv\Scripts\python train_models.py --samples 800 --seed 20260514  # chạy một lần khi thiếu models
venv\Scripts\python app.py  # Windows
# source venv/bin/activate && python app.py  # Linux/Mac

# Terminal 2: ASP.NET
dotnet run --project src/EMRSystem.Web
```

Truy cập:
- **Flask AI:** http://localhost:5000
  - Health check: GET /health
  - Predict: POST /api/predict
- **ASP.NET API:** http://localhost:5173
- **Swagger UI:** http://localhost:5173/swagger

## Tài khoản mặc định

**Admin:**
- Username: `admin_khang`
- Password: `Password123`
- Email: `khang.admin@emr.vn`

## API Documentation

### Authentication

#### POST /api/auth/login
Đăng nhập hệ thống.

**Request:**
```json
{
  "username": "admin_khang",
  "password": "Password123"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "base64-encoded-refresh-token",
    "expiresAt": "2026-05-11T13:00:00Z",
    "user": {
      "userId": 1,
      "username": "admin_khang",
      "fullName": "Lương Duy Khang",
      "email": "khang.admin@emr.vn",
      "role": "Admin"
    }
  },
  "message": "Login successful",
  "timestamp": "2026-05-11T12:00:00Z"
}
```

#### POST /api/auth/refresh
Làm mới access token.

**Request:**
```json
{
  "refreshToken": "base64-encoded-refresh-token"
}
```

#### POST /api/auth/logout
Đăng xuất (revoke refresh token).

**Request:**
```json
{
  "refreshToken": "base64-encoded-refresh-token"
}
```

## Phân quyền

| Chức năng | Admin | Doctor | Receptionist |
|-----------|-------|--------|--------------|
| Quản lý tài khoản | ✅ | ❌ | ❌ |
| Đăng ký bệnh nhân | ✅ | 👁️ | ✅ |
| Quản lý lịch hẹn | ✅ | 👁️ | ✅ |
| Khám bệnh & chẩn đoán | ❌ | ✅ | 👁️ |
| Gợi ý AI | ❌ | ✅ | ❌ |
| Kê đơn thuốc | ❌ | ✅ | 👁️ |
| Xem audit logs | ✅ | ❌ | ❌ |
| Sao lưu/Khôi phục DB | ✅ | ❌ | ❌ |

**Chú thích:** ✅ = Write, 👁️ = Read only, ❌ = No access

## Lộ trình phát triển

- [x] **Phase 1:** Thiết lập hạ tầng
- [x] **Phase 2:** Xác thực & phân quyền
- [x] **Phase 3:** Module bệnh nhân & lịch hẹn
- [x] **Phase 4:** AI Service & module khám bệnh
- [ ] **Phase 5:** Kê đơn, báo cáo, audit logs, UI

## Bảo mật

- **Mã hóa mật khẩu:** BCrypt (cost factor 11)
- **JWT:** HS256, access token 60 phút, refresh token 7 ngày
- **Dữ liệu nhạy cảm:** AES-256 cho `Patients.IdCard` và `Patients.Phone` (Phase 3)
- **HTTPS:** Bắt buộc trong production
- **Audit logging:** Tất cả hành động của Admin và Doctor

## Tác giả

**Lương Duy Khang**  
Luận văn tốt nghiệp - Hệ thống Quản lý Bệnh án Điện tử tích hợp AI

## License

Dự án này được phát triển cho mục đích học thuật (luận văn tốt nghiệp).
