# Thiết kế Vật lý và Mã nguồn SQL EMRSystem — Phần 5

## Summary
Phần cuối cùng của tài liệu cung cấp chi tiết Mô hình dữ liệu vật lý (PDM) cho các bảng danh mục và liên kết (Diseases, Medicines, Prescriptions, LogActions, v.v.). Đặc biệt, phần này bao gồm toàn bộ kịch bản SQL (SQL Script) để khởi tạo cơ sở dữ liệu EMRSystem, thiết lập các ràng buộc khóa ngoại (Foreign Keys) và tối ưu hóa hiệu năng thông qua hệ thống chỉ mục (Indexes) đa dạng.

## Key Concepts
- **PDM Chi tiết:** Đặc tả kỹ thuật cho các bảng danh mục như Roles, Departments, Symptoms, Medicines và Diseases (ICD-10).
- **SQL Script:** Bộ mã nguồn khởi tạo 19 bảng và các ràng buộc toàn vẹn trên SQL Server.
- **Foreign Key Constraints:** Các quy tắc liên kết giữa các bảng (ví dụ: `ON DELETE CASCADE` cho triệu chứng khi xóa hồ sơ).
- **Tối ưu hóa Index:** Chiến lược tạo chỉ mục trên các trường thời gian (`VisitDate`, `CreatedAt`) và các khóa ngoại để tăng tốc độ truy vấn báo cáo và tìm kiếm.
- **Seed Data:** Thiết lập các giá trị mặc định cho vai trò, khoa phòng và trạng thái hệ thống.

## Details
### 1. PDM các bảng danh mục và liên kết
- **Bảng Diseases:** Lưu mã ICD-10, tên bệnh (Việt/Anh) và nhóm bệnh.
- **Bảng Medicines & Prescriptions:** Quản lý danh mục thuốc và thông tin kê đơn điện tử, liên kết 1-1 với hồ sơ khám.
- **Bảng Trạng thái:** `AppointmentStatuses` (Lịch hẹn) và `MedicalRecordStatuses` (Hồ sơ khám) giúp chuẩn hóa luồng nghiệp vụ.
- **Bảng LogActions:** Định nghĩa các hành động hệ thống (CREATE, UPDATE, DELETE, BACKUP, RESTORE).

### 2. Kịch bản SQL khởi tạo (Script SQL)
- **Cấu trúc:** Kiểm tra sự tồn tại của DB -> Tạo bảng -> Thiết lập Khóa ngoại -> Tạo Chỉ mục.
- **Bảo mật:** Thiết lập các ràng buộc `UNIQUE` cho CCCD, mã bệnh nhân và mã hồ sơ.
- **Ràng buộc toàn vẹn:** Sử dụng `REFERENCES` để đảm bảo dữ liệu luôn nhất quán giữa các bảng.
- **Tối ưu hóa:** 
    - `IX_MedicalRecords_VisitDate`: Tối ưu hóa việc xem lịch sử khám theo thời gian giảm dần.
    - `IX_SystemLogs_CreatedAt`: Tối ưu hóa truy vấn nhật ký hệ thống gần nhất.
    - `IX_Patients_IdCard_Active`: Chỉ mục lọc trên CCCD của những bệnh nhân chưa bị xóa mềm.

### 3. Phụ lục và Tài liệu tham khảo
- Tài liệu đính kèm đầy đủ các biểu đồ UML (Use Case, Activity, Sequence, Class Diagram).
- Danh mục tài liệu tham khảo bao gồm các thông tư Bộ Y tế (46/2018, 27/2021) và các nền tảng công nghệ (ASP.NET Core, EF Core, SQL Server, Scikit-learn).

## Related
- [[knowledge_part_3.md]] (Thiết kế hệ thống)
- [[knowledge_part_4.md]] (Thiết kế dữ liệu vật lý)
