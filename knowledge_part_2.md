# Phân tích Hiện trạng, Pháp lý và Yêu cầu Hệ thống EMR — Phần 2

## Summary
Phần này tập trung vào phân tích thực trạng quản lý bệnh án tại Việt Nam, các rào cản trong chuyển đổi số y tế và khung pháp lý hiện hành. Đồng thời, tài liệu cung cấp chi tiết về phân tích hệ thống EMRSystem, bao gồm các tác nhân (Admin, Bác sĩ, Nhân viên tiếp nhận, AI Module), các yêu cầu chức năng (16 Use Case) và phi chức năng (bảo mật, hiệu năng, khả dụng).

## Key Concepts
- **Thực trạng y tế:** Khoảng cách lớn giữa chủ trương và thực tế triển khai BAĐT (chỉ ~70 cơ sở hoàn thành tính đến 2024).
- **Mô hình SOR:** Nghiên cứu ý định sử dụng BAĐT của bác sĩ dựa trên tác nhân kích thích, cơ thể và phản hồi.
- **Thông tư 27/2021/TT-BYT:** Quy định bắt buộc kê đơn thuốc điện tử.
- **RBAC (Role-Based Access Control):** Kiểm soát truy cập dựa trên vai trò người dùng.
- **CDSS (Clinical Decision Support System):** Hệ thống hỗ trợ quyết định lâm sàng (chia làm rule-based và ML-based).
- **Use Case cốt lõi:** Đăng ký bệnh nhân, lập hồ sơ khám, gợi ý AI và phản hồi AI.

## Details
### 1. Hiện trạng và Xu hướng
- **Hạn chế bệnh án giấy:** Rủi ro thất lạc, khó tra cứu, không thể phân tích dữ liệu và không hỗ trợ bác sĩ ra quyết định.
- **Chuyển đổi số:** Lộ trình bắt buộc chuyển sang BAĐT trước 2030. Rào cản chính là chi phí, hạ tầng và nhân lực CNTT.
- **So sánh hệ thống:**
    - *FPT.EMR:* Đầy đủ pháp lý nhưng đắt, dành cho bệnh viện lớn.
    - *OpenEMR:* Miễn phí nhưng giao diện cũ, không tuân thủ quy định Việt Nam, AI thô sơ (rule-based).
    - *AthenaOne:* AI tiên tiến (NLP) nhưng không phù hợp ngôn ngữ và pháp lý Việt Nam.

### 2. Quy định pháp lý
- **Thông tư 46/2018/TT-BYT:** Quy chuẩn kỹ thuật BAĐT, yêu cầu chữ ký số và mã hóa dữ liệu.
- **Chuẩn ICD-10:** Hệ thống phân loại bệnh tật quốc tế bắt buộc áp dụng thống nhất tại Việt Nam.
- **Văn bản 365/TTYQG-GPQLCL:** Hướng dẫn bảo mật, nhật ký hệ thống (audit log) và sao lưu dữ liệu.

### 3. Phân tích hệ thống EMRSystem
- **Tác nhân chính:**
    - *Admin:* Quản trị hệ thống, sao lưu dữ liệu.
    - *Bác sĩ:* Khám bệnh, nhập triệu chứng, nhận gợi ý AI và kê đơn.
    - *Nhân viên tiếp nhận:* Đăng ký bệnh nhân, quản lý lịch hẹn.
    - *AI Module:* Đóng vai trò tác nhân hệ thống trả về gợi ý qua API.
- **Yêu cầu chức năng tiêu biểu:**
    - *UC-10 (Gợi ý chẩn đoán AI):* Phân tích triệu chứng và trả về top 3 gợi ý.
    - *UC-11 (Phản hồi kết quả AI):* Bác sĩ xác nhận/từ chối để cải thiện mô hình (feedback loop).
    - *UC-15/16:* Sao lưu và khôi phục cơ sở dữ liệu (AES-256).
- **Yêu cầu phi chức năng:** Thời gian phản hồi < 2 giây, Uptime > 99.5%, tuân thủ bảo mật JWT/HTTPS và RBAC.

## Related
- [[knowledge_part_1.md]] (Cơ sở lý luận)
- [[knowledge_part_3.md]] (Thiết kế hệ thống)
- [[knowledge_part_4.md]] (Mô hình dữ liệu logic)
