# Thiết kế Hệ thống và Mô hình Dữ liệu Khái niệm — Phần 3

## Summary
Phần này trình bày chi tiết về thiết kế kiến trúc và mô hình dữ liệu của hệ thống EMRSystem. Tài liệu bao gồm các biểu đồ quan trọng như Activity Diagram (quy trình khám bệnh), Component Diagram (cấu trúc module), Deployment Diagram (môi trường vận hành), và Sequence Diagram (luồng xử lý AI). Ngoài ra, phần này định nghĩa chi tiết Mô hình dữ liệu khái niệm (CDM) với các thực thể cốt lõi phục vụ quản lý bệnh án và tích hợp AI.

## Key Concepts
- **3-Tier Architecture:** Kiến trúc 3 tầng (Giao diện, Nghiệp vụ, Dữ liệu) kết hợp Microservice AI.
- **Clean Architecture:** Tách biệt Core logic khỏi cơ sở dữ liệu và framework để dễ bảo trì.
- **Activity Diagram:** Luồng nghiệp vụ từ khi bệnh nhân đến, khám bệnh, gợi ý AI đến khi kết thúc.
- **Sequence Diagram UC-10:** Quy trình gọi AI từ Backend C# sang Flask API Python.
- **Entity (Thực thể):** Các đối tượng chính như Patient, MedicalRecord, Symptom, Disease (ICD-10), AISuggestion.
- **Audit Logging:** Cơ chế ghi nhật ký hệ thống (SystemLog) phục vụ bảo mật và kiểm toán.

## Details
### 1. Thiết kế Kiến trúc
- **Tầng Giao diện (Presentation):** ASP.NET Core MVC (Razor Views), Bootstrap 5.
- **Tầng Nghiệp vụ (Business Logic):** C# xử lý logic, điều phối gọi AI Service qua REST API.
- **Tầng Dữ liệu (Data Access):** EF Core kết nối SQL Server 2019.
- **Module AI:** Chạy độc lập trên Flask (Python), cung cấp endpoint `/predict`.
- **Triển khai:** Web Server (IIS) và Database Server (SQL Server) tách biệt hoặc chạy chung tùy cấu hình.

### 2. Thiết kế Xử lý (Sequence & Activity)
- **Quy trình khám bệnh:** Tiếp nhận -> Đo chỉ số sinh tồn -> Nhập triệu chứng -> Gọi gợi ý AI (nếu cần) -> Phản hồi AI -> Chẩn đoán ICD-10 -> Kê đơn thuốc.
- **Luồng xử lý AI (UC-10):**
    1. Backend thu thập triệu chứng và thông tin nhân khẩu học.
    2. Gửi HTTP POST tới Flask API.
    3. Flask tiền xử lý (One-hot vector) và chạy mô hình Random Forest.
    4. Trả về top 3 gợi ý kèm xác suất.
    5. Lưu vào CSDL và hiển thị cho bác sĩ.

### 3. Mô hình dữ liệu khái niệm (CDM)
- **Quản lý hành chính:** Roles, Departments, Users, Patients, Doctors.
- **Khám chữa bệnh:** Appointments, MedicalRecords, Symptoms, Diseases (ICD-10).
- **Trí tuệ nhân tạo:** AISuggestions (lưu top 3 gợi ý), AIFeedbacks (bác sĩ xác nhận/từ chối).
- **Kê đơn thuốc:** Prescriptions, Medicines, PrescriptionDetails.
- **Bảo mật & Vận hành:** LogActions, SystemLogs (lưu vết thao tác người dùng, sao lưu/khôi phục).

### 4. Đặc tả thực thể tiêu biểu
- *MedicalRecord:* Chứa lý do khám, chỉ số sinh tồn (JSON), chẩn đoán, và kế hoạch điều trị.
- *SystemLog:* Sử dụng `BIGINT` cho khóa chính để lưu lượng log lớn, chỉ cho phép chèn (INSERT) để bảo vệ tính toàn vẹn.
- *AISuggestion:* Quan hệ 1-1 với MedicalRecord, lưu kết quả dự đoán dạng JSON.

## Related
- [[knowledge_part_1.md]] (Kiến trúc hệ thống)
- [[knowledge_part_2.md]] (Yêu cầu chức năng)
- [[knowledge_part_4.md]] (Thiết kế dữ liệu vật lý)
- [[knowledge_part_5.md]] (Mã nguồn SQL)
