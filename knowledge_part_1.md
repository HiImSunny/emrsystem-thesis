# Giới thiệu và Cơ sở Lý luận Hệ thống Quản lý Bệnh án Điện tử tích hợp AI — Phần 1

## Summary
Phần này giới thiệu tổng quan về đề tài xây dựng hệ thống quản lý bệnh án điện tử (BAĐT) tích hợp trí tuệ nhân tạo (AI) dành cho các phòng khám quy mô nhỏ. Tài liệu nêu rõ thực trạng quản lý thủ công hiện nay, mục tiêu số hóa quy trình khám chữa bệnh, và các cơ sở lý luận kỹ thuật cốt lõi bao gồm kiến trúc web 3 tầng, ASP.NET Core, SQL Server, và các thư viện Machine Learning trong Python như Scikit-learn và Flask.

## Key Concepts
- **Bệnh án điện tử (BAĐT/EMR):** Số hóa hồ sơ y tế theo Thông tư 46/2018/TT-BYT.
- **Hệ thống hỗ trợ quyết định lâm sàng (CDSS):** Sử dụng AI để gợi ý chẩn đoán dựa trên triệu chứng.
- **Kiến trúc 3 tầng (3-Layer Architecture):** Presentation, Business Logic, và Data Access.
- **ASP.NET Core & Entity Framework Core:** Nền tảng phát triển backend và quản trị dữ liệu (ORM).
- **Machine Learning (ML):** Sử dụng Scikit-learn với các thuật toán Logistic Regression, Random Forest, và SVM.
- **Chuẩn mã bệnh ICD-10:** Tiêu chuẩn phân loại bệnh tật quốc tế.

## Details
### 1. Giới thiệu đề tài
- **Thực trạng:** Các phòng khám nhỏ vẫn dùng sổ tay, phiếu giấy gây khó khăn trong tìm kiếm, thống kê và dễ nhầm lẫn. Các hệ thống thương mại (như FPT.EMR) thường quá lớn và đắt đỏ.
- **Mục tiêu:** Xây dựng hệ thống web số hóa quy trình từ tiếp nhận đến kê đơn, tích hợp AI gợi ý chẩn đoán ban đầu (top 3-5 kết quả) giúp bác sĩ ra quyết định.
- **Phạm vi:** Tập trung vào phòng khám nhỏ, sử dụng dữ liệu mô phỏng, tuân thủ pháp lý Việt Nam (Thông tư 46/2018, 27/2021).

### 2. Cơ sở lý luận kỹ thuật
- **Kiến trúc Web:** Sử dụng mô hình MVC (Model-View-Controller) giúp tách biệt dữ liệu, giao diện và logic xử lý.
- **Backend:** ASP.NET Core kết hợp với SQL Server. Sử dụng Entity Framework Core làm ORM để ánh xạ các lớp domain vào cơ sở dữ liệu.
- **Cơ sở dữ liệu:** MS SQL Server với các tính năng bảo mật như Always Encrypted và Row-Level Security để bảo vệ thông tin bệnh nhân.
- **Module AI:** 
    - Ngôn ngữ: Python 3.8+.
    - Thư viện: Pandas, NumPy (xử lý dữ liệu), Scikit-learn (huấn luyện mô hình).
    - Triển khai: Sử dụng Flask làm micro web framework để tạo REST API cung cấp dịch vụ dự đoán cho backend chính.
- **Thuật toán ML:** So sánh hiệu năng giữa Logistic Regression, Random Forest và SVM. Yêu cầu độ chính xác tối thiểu 75%.

### 3. Phương pháp nghiên cứu
- Thu thập thông tin từ các văn bản pháp quy y tế, bài báo học thuật và khảo sát các hệ thống EMR tham khảo như FPT.EMR, OpenEMR và AthenaOne.

## Related
- [[knowledge_part_2.md]] (Pháp lý và Yêu cầu)
- [[knowledge_part_3.md]] (Thiết kế hệ thống)
