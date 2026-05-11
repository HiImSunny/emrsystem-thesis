# Kế hoạch Phát triển Hệ thống EMRSystem

Tài liệu này chi tiết lộ trình triển khai hệ thống Quản lý Bệnh án Điện tử tích hợp AI (EMRSystem) dựa trên các yêu cầu và thiết kế đã được trích xuất từ luận văn.

## 1. Công nghệ Sử dụng (Tech Stack)
Dựa trên đặc tả tại [[knowledge_part_1.md]] và [[knowledge_part_3.md]]:
- **Backend Framework:** ASP.NET Core MVC (C#).
- **Database:** Microsoft SQL Server 2019+.
- **ORM:** Entity Framework Core.
- **AI/ML Service:** 
    - Ngôn ngữ: Python 3.8+.
    - Framework: Flask (Microservice).
    - Thư viện: Scikit-learn (Random Forest, SVM, Logistic Regression), Pandas, NumPy.
- **Frontend:** HTML5, CSS3, JavaScript, Bootstrap 5.
- **Kiến trúc:** 3-Tier Architecture (Presentation, Business Logic, Data Access) kết hợp Microservice AI.

## 2. Các Giai đoạn Phát triển (Development Phases)

### Giai đoạn 1: Thiết lập Hạ tầng và Cơ sở Dữ liệu
- **Nhiệm vụ:** Khởi tạo cấu trúc dự án ASP.NET Core, thiết lập SQL Server và triển khai Migration.
- **Tham chiếu:** [[knowledge_part_4.md]], [[knowledge_part_5.md]].

### Giai đoạn 2: Phát triển Module Quản trị và Xác thực
- **Nhiệm vụ:** Triển khai Identity, phân quyền RBAC, quản lý User, Roles và Departments.
- **Tham chiếu:** [[knowledge_part_2.md]], [[knowledge_part_3.md]].

### Giai đoạn 3: Phát triển Module Bệnh nhân và Lịch hẹn
- **Nhiệm vụ:** Đăng ký bệnh nhân (mã hóa dữ liệu), quản lý hồ sơ cá nhân và đặt lịch hẹn khám.
- **Tham chiếu:** [[knowledge_part_2.md]], [[knowledge_part_3.md]].

### Giai đoạn 4: Phát triển Module Khám bệnh và AI Service
- **Nhiệm vụ:** 
    - Xây dựng Flask AI Service phục vụ dự đoán.
    - Triển khai giao diện nhập triệu chứng, chỉ số sinh tồn (JSON) và nhận gợi ý từ AI.
    - Tích hợp vòng phản hồi (Feedback loop) cho bác sĩ.
- **Tham chiếu:** [[knowledge_part_1.md]], [[knowledge_part_3.md]].

### Giai đoạn 5: Module Kê đơn, Báo cáo và Nhật ký hệ thống
- **Nhiệm vụ:** Kê đơn thuốc điện tử (in PDF), Dashboard thống kê và Audit Log (SystemLogs).
- **Tham chiếu:** [[knowledge_part_2.md]], [[knowledge_part_4.md]].

## 3. Thứ tự Thiết lập Bảng Cơ sở Dữ liệu
Dưới đây là thứ tự tạo bảng để đảm bảo không vi phạm ràng buộc khóa ngoại (Foreign Keys):
1.  **Roles** (Không phụ thuộc)
2.  **Departments** (Không phụ thuộc)
3.  **AppointmentStatuses** (Không phụ thuộc)
4.  **MedicalRecordStatuses** (Không phụ thuộc)
5.  **LogActions** (Không phụ thuộc)
6.  **Symptoms** (Không phụ thuộc)
7.  **Diseases** (Không phụ thuộc)
8.  **Medicines** (Không phụ thuộc)
9.  **Users** (Phụ thuộc Roles)
10. **Patients** (Không phụ thuộc - có trường mã hóa)
11. **Doctors** (Phụ thuộc Departments, Users)
12. **Appointments** (Phụ thuộc Patients, Doctors, AppointmentStatuses)
13. **MedicalRecords** (Phụ thuộc Patients, Doctors, Users, Diseases, MedicalRecordStatuses)
14. **RecordSymptoms** (Phụ thuộc MedicalRecords, Symptoms)
15. **AISuggestions** (Phụ thuộc MedicalRecords)
16. **AIFeedbacks** (Phụ thuộc AISuggestions, Doctors, Diseases)
17. **Prescriptions** (Phụ thuộc MedicalRecords, Doctors)
18. **PrescriptionDetails** (Phụ thuộc Prescriptions, Medicines)
19. **SystemLogs** (Phụ thuộc Users, LogActions)

## 4. Các Trường cần Mã hóa (AES-256)
Theo quy định bảo mật tại [[knowledge_part_4.md]], các trường sau phải được mã hóa trước khi lưu vào DB:
| Bảng | Trường | Ghi chú |
| :--- | :--- | :--- |
| **Patients** | `IdCard` | Số CCCD |
| **Patients** | `Phone` | Số điện thoại bệnh nhân |
| **(Backup Files)** | Toàn bộ tệp `.bak` | Mã hóa khi thực hiện UC-15 |

*Lưu ý: API Layer cần có Service xử lý mã hóa/giải mã và Seed Data phải cung cấp giá trị đã được mã hóa tương ứng.*

## 5. Các Câu hỏi và Vấn đề cần Làm rõ (Open Questions)
1. **Quản lý Khóa mã hóa:** Khóa AES sẽ được lưu trữ ở đâu (Azure Key Vault, Environment Variables, hay File cấu hình)?
2. **Phiên bản ICD-10:** Hệ thống sẽ sử dụng toàn bộ danh mục hay chỉ một tập con các bệnh phổ biến cho phòng khám nhỏ?
3. **Chữ ký số:** Mặc dù luận văn ghi là "ngoài phạm vi", nhưng Thông tư 27/2021 bắt buộc đơn thuốc điện tử phải có chữ ký số. Cần quyết định có giả lập tính năng này hay không?
4. **Hiệu năng AI:** Flask API sẽ chạy đồng bộ hay bất đồng bộ (async)? Với lưu lượng 50 người dùng đồng thời, cần cân nhắc khả năng chịu tải của Flask.
5. **Dữ liệu huấn luyện:** Bộ dữ liệu 500-1000 mẫu mô phỏng sẽ được lưu trữ dưới dạng file `.csv` hay trong DB để AI Module đọc?
