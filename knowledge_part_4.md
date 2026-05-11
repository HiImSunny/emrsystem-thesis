# Thiết kế Dữ liệu Logic, Vật lý và Kết quả Nghiên cứu — Phần 4

## Summary
Phần này mô tả quá trình chuyển đổi từ mô hình khái niệm sang mô hình dữ liệu logic (LDM) và vật lý (PDM), đảm bảo chuẩn hóa đến 3NF. Tài liệu cung cấp danh sách 19 bảng dữ liệu, lược đồ quan hệ chi tiết, chiến lược đánh chỉ mục (indexing) để tối ưu hiệu năng, và các trích đoạn mã SQL tạo bảng. Cuối cùng, phần này tóm lược kết quả nghiên cứu, kết luận và danh mục tài liệu tham khảo của luận văn.

## Key Concepts
- **Chuẩn hóa (Normalization):** Đạt chuẩn 3NF để loại bỏ dư thừa dữ liệu và đảm bảo tính nhất quán.
- **LDM (Logical Data Model):** 19 bảng bao quát toàn bộ nghiệp vụ phòng khám và module AI.
- **PDM (Physical Data Model):** Đặc tả kỹ thuật các cột, kiểu dữ liệu (SQL Server) và ràng buộc (PK, FK, UNIQUE, CHECK).
- **Mã hóa AES-256:** Áp dụng cho thông tin nhạy cảm của bệnh nhân (CCCD, SĐT) và tệp sao lưu.
- **Indexing:** Sử dụng Non-clustered index và Filtered index để tối ưu hóa tốc độ truy vấn.
- **JSON Support:** Sử dụng trong SQL Server để lưu trữ dữ liệu bán cấu trúc (chỉ số sinh tồn, gợi ý AI).

## Details
### 1. Chuẩn hóa và Mô hình Logic
- **Chuẩn hóa:** Tách các quan hệ nhiều-nhiều (N:M) thành bảng trung gian như `RecordSymptoms` và `PrescriptionDetails`. Loại bỏ phụ thuộc bắc cầu (ví dụ: không lưu tên bác sĩ trong hồ sơ khám mà chỉ lưu ID).
- **Lược đồ logic:** Phân chia thành 6 module: Người dùng & Phân quyền, Lịch hẹn, Hồ sơ Bệnh án, Đơn thuốc, AI Suggestion & Feedback, và Hệ thống Log.

### 2. Thiết kế Vật lý tiêu biểu
- **Bảng Patients:** Mã bệnh nhân tự động (`PatientCode`), mã hóa CCCD và SĐT.
- **Bảng MedicalRecords:** Lưu mã hồ sơ (`RecordCode`), chẩn đoán ICD-10, và chỉ số sinh tồn dạng JSON.
- **Bảng SystemLogs:** Dùng `BIGINT` cho khóa chính, lưu giá trị cũ và mới (`OldValue`, `NewValue`) dưới dạng JSON để truy vết thay đổi.
- **Tối ưu:** Tạo index trên các trường thường xuyên truy vấn như `VisitDate`, `PatientId`, `DoctorId`.

### 3. Script SQL và Triển khai
- Cung cấp mã nguồn SQL tạo bảng với các ràng buộc `REFERENCES` và `CHECK` (ví dụ: kiểm tra trạng thái hồ sơ phải nằm trong danh mục quy định).
- Tạo `UNIQUE INDEX` có điều kiện (`WHERE IsActive = 1`) để đảm bảo tính duy nhất của CCCD nhưng vẫn cho phép xóa mềm.

### 4. Kết luận và Tài liệu tham khảo
- **Kết quả:** Xây dựng thành công hệ thống EMRSystem đáp ứng đầy đủ yêu cầu pháp lý Việt Nam và tích hợp AI hỗ trợ bác sĩ.
- **Hạn chế:** Hệ thống chưa tích hợp chữ ký số và liên thông trực tiếp với Bộ Y tế.
- **Hướng phát triển:** Tích hợp nhận dạng giọng nói để ghi chú lâm sàng và mở rộng sang ứng dụng di động cho bệnh nhân.
- **Tài liệu tham khảo:** Dựa trên các thông tư của Bộ Y tế, các giáo trình phân tích hệ thống và các tài liệu chuyên ngành về Machine Learning.

## Related
- [[knowledge_part_2.md]] (Yêu cầu phi chức năng)
- [[knowledge_part_3.md]] (Mô hình khái niệm)
- [[knowledge_part_5.md]] (Mã nguồn SQL)
