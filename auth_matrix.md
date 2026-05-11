# Ma trận Phân quyền Hệ thống EMRSystem

Tài liệu này xác định các vai trò người dùng và quyền hạn tương ứng trong hệ thống EMRSystem dựa trên mô hình Kiểm soát truy cập dựa trên vai trò (RBAC).

## 1. Danh sách Vai trò (Role List)
Hệ thống bao gồm 3 vai trò người dùng chính:
- **Quản trị viên (Admin):** Chịu trách nhiệm vận hành kỹ thuật, quản lý người dùng và an toàn dữ liệu.
- **Bác sĩ (Doctor):** Người sử dụng chính trong quy trình chuyên môn khám chữa bệnh và tương tác với AI.
- **Nhân viên tiếp nhận (Receptionist):** Phụ trách các thủ tục hành chính, đăng ký và điều phối lịch hẹn.

## 2. Ma trận Quyền hạn (Permission Matrix)

| Chức năng / Module | Admin | Bác sĩ | Nhân viên tiếp nhận |
| :--- | :---: | :---: | :---: |
| **Quản lý Tài khoản & Phân quyền** | Write | None | None |
| **Đăng ký & Cập nhật Bệnh nhân** | Write | Read | Write |
| **Quản lý Lịch hẹn (UC-06)** | Write | Read | Write |
| **Lập Hồ sơ khám bệnh (UC-07)** | None | Write | Read |
| **Nhập Triệu chứng & Chỉ số sinh tồn** | None | Write | Read |
| **Gợi ý chẩn đoán AI (UC-10)** | None | Write | None |
| **Phản hồi kết quả AI (UC-11)** | None | Write | None |
| **Kê đơn thuốc điện tử (UC-12)** | None | Write | Read |
| **Xem Nhật ký hệ thống (Audit Log)** | Write | None | None |
| **Sao lưu & Khôi phục CSDL (UC-15/16)** | Write | None | None |

**Chú giải:**
- **Write:** Có quyền Xem, Thêm, Sửa, Xóa (hoặc Xóa mềm).
- **Read:** Chỉ có quyền Xem dữ liệu.
- **None:** Không có quyền truy cập vào chức năng này.

## 3. Quy tắc Truy cập Dữ liệu Mã hóa (Encryption Access)
Hệ thống sử dụng AES-256 để bảo vệ thông tin cá nhân nhạy cảm. Quyền xem dữ liệu giải mã được quy định như sau:

| Trường dữ liệu | Admin | Bác sĩ | Nhân viên tiếp nhận |
| :--- | :---: | :---: | :---: |
| **Số CCCD (IdCard)** | Giải mã | Giải mã | Giải mã |
| **Số Điện thoại (Phone)** | Giải mã | Giải mã | Giải mã |
| **Tệp Sao lưu (.bak)** | Giải mã | None | None |

**Lưu ý kỹ thuật:** 
- Việc giải mã chỉ diễn ra tại tầng **Service** khi người dùng có vai trò hợp lệ yêu cầu.
- Dữ liệu lưu trong Cơ sở dữ liệu luôn ở trạng thái mã hóa.

## 4. Các Quy tắc Đặc biệt (Special Rules)
- **Tính toàn vẹn y tế:** Admin có quyền quản trị hệ thống nhưng **không được phép** chỉnh sửa nội dung chẩn đoán (`DiagnosisText`) hoặc đơn thuốc của Bác sĩ.
- **Sở hữu hồ sơ:** Bác sĩ chỉ được phép chỉnh sửa các hồ sơ khám bệnh do chính mình khởi tạo hoặc được phân công phụ trách.
- **Xác thực kép (2FA):** Bắt buộc đối với vai trò **Admin** khi thực hiện chức năng Khôi phục Cơ sở dữ liệu (UC-16).
- **Ghi nhật ký tự động:** Mọi hành động của Admin liên quan đến cấu trúc hệ thống và mọi hành động của Bác sĩ liên quan đến hồ sơ bệnh nhân đều phải được ghi lại vào bảng `SystemLogs`.
