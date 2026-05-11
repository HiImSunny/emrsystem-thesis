# Yêu cầu Giao diện (UI Requirements) - Giai đoạn 1 & 2

Tài liệu này đặc tả các yêu cầu giao diện cho Giai đoạn thiết lập hạ tầng, xác thực và quản trị cơ bản của hệ thống EMRSystem.

## 1. Danh sách Màn hình (Screen List)

### Vai trò: Hệ thống (Public)
- **Màn hình Đăng nhập:** Cho phép tất cả người dùng truy cập vào hệ thống.

### Vai trò: Quản trị viên (Admin)
- **Bảng điều khiển (Dashboard):** Tổng quan trạng thái hệ thống, tài khoản và dữ liệu.
- **Quản lý Tài khoản (User Management):** Danh sách, thêm, sửa, khóa tài khoản người dùng.
- **Quản lý Vai trò & Phòng ban:** Thiết lập danh mục Roles và Departments.
- **Xem Nhật ký Hệ thống (System Logs):** Truy vết các thao tác của người dùng.
- **Sao lưu & Khôi phục:** Giao diện thực hiện backup/restore CSDL.

### Vai trò: Bác sĩ & Nhân viên tiếp nhận (Doctor & Receptionist)
- **Trang cá nhân (Profile):** Xem và cập nhật thông tin cá nhân cơ bản.
- **Màn hình chuyển hướng (Home):** Điều hướng nhanh đến các chức năng chuyên môn (sẽ phát triển ở Giai đoạn 3).

## 2. Đặc tả Chi tiết Màn hình (Phase 1 & 2 Focus)

### 2.1 Màn hình Đăng nhập
- **Mục đích:** Xác thực người dùng và cấp Token JWT.
- **Dữ liệu đầu vào:** Tên đăng nhập (Username), Mật khẩu (Password).
- **Hành động:** 
    - Nút "Đăng nhập".
    - Liên kết "Quên mật khẩu" (Gửi yêu cầu đến Admin).
- **Điều hướng:** Thành công -> Dashboard (Admin) hoặc Home (Doctor/Receptionist).

### 2.2 Màn hình Quản lý Tài khoản (Admin)
- **Mục đích:** Quản lý toàn bộ nhân sự sử dụng hệ thống.
- **Dữ liệu hiển thị:** 
    - Họ tên, Username, Email, Vai trò, Khoa/Phòng, Trạng thái (Hoạt động/Khóa).
- **Hành động:** 
    - Nút "Thêm tài khoản mới".
    - Nút "Sửa" (Cập nhật thông tin, đổi vai trò).
    - Nút "Khóa/Mở khóa" (Xử lý `IsActive`).
    - Nút "Đặt lại mật khẩu".
- **Điều hướng:** Click "Thêm/Sửa" -> Mở Modal hoặc Trang Form chi tiết.

### 2.3 Màn hình Sao lưu & Khôi phục (Admin)
- **Mục đích:** Bảo vệ dữ liệu hệ thống (UC-15, UC-16).
- **Dữ liệu hiển thị:** Danh sách các bản sao lưu (Tên file, Ngày tạo, Kích thước, Người thực hiện).
- **Hành động:** 
    - Nút "Tạo bản sao lưu mới" (Yêu cầu xác nhận).
    - Nút "Khôi phục" (Yêu cầu xác thực kép - Password + OTP/Xác nhận qua Email).
- **Quy tắc bảo mật:** Tệp `.bak` được liệt kê nhưng không cho phép tải trực tiếp về máy trạm không an toàn.

### 2.4 Màn hình Dashboard (Admin)
- **Mục đích:** Theo dõi sức khỏe hệ thống và thống kê nhanh.
- **Thành phần trạng thái hệ thống:**
    - **Web Server:** Trạng thái hoạt động của ứng dụng ASP.NET Core.
    - **AI Service (Flask):** Trạng thái kết nối tới module AI (Cổng 5000).
    - **Database Server:** Trạng thái kết nối SQL Server và phiên bản DB.
    - **Lưu trữ cục bộ (Local Storage):** Dung lượng ổ đĩa dùng cho các bản sao lưu hệ thống.
- **Dữ liệu thống kê:** Tổng số bệnh nhân, hồ sơ khám trong ngày, số lượng tài khoản đang hoạt động.
- **Hành động:** Nút "Làm mới trạng thái" (Refresh).

## 3. Quy tắc Hiển thị Dữ liệu Nhạy cảm (Sensitive Fields)

Dựa trên [[auth_matrix.md]], các trường đã mã hóa AES-256 (CCCD, Số điện thoại) khi hiển thị trên UI phải tuân thủ:

- **Nguyên tắc:** UI không bao giờ nhận được chuỗi `AES_ENCRYPTED::...`. API sẽ trả về dữ liệu đã giải mã cho người dùng hợp lệ.
- **Hiển thị mặc định:** 
    - **Che một phần (Masking):** Ví dụ Số điện thoại hiển thị `090****456`, CCCD hiển thị `079******234`.
- **Hành động xem chi tiết:** 
    - Thêm biểu tượng "Mắt" (Show/Hide) bên cạnh các trường nhạy cảm.
    - Khi click vào "Mắt", hệ thống ghi nhận một bản ghi log vào `SystemLogs` (Action: VIEW_SENSITIVE_DATA).
- **Quyền hạn:** 
    - Admin/Receptionist/Doctor đều thấy dữ liệu đã giải mã (đã mask) nhưng Admin có thể bị hạn chế xem chi tiết thông tin y tế sâu nếu không cần thiết.

## 4. Sơ đồ Luồng Điều hướng (Navigation Flow)

```text
[Trang Đăng nhập]
       |
       |--- (Thành công) ---> [Màn hình Home (Chung)]
                                     |
       |-----------------------------|-----------------------------|
       |                             |                             |
[Vai trò: Admin]             [Vai trò: Bác sĩ]            [Vai trò: Tiếp nhận]
       |                             |                             |
       |-- Dashboard                 |-- Danh sách Bệnh nhân       |-- Tiếp nhận mới
       |-- Quản lý User              |-- Danh sách Hồ sơ khám      |-- Quản lý Lịch hẹn
       |-- Quản lý Phòng ban         |-- Lập đơn thuốc             |-- Đăng ký Bệnh nhân
       |-- Nhật ký Hệ thống (Log)
       |-- Sao lưu & Khôi phục
```

---
*Ghi chú: Các màn hình chuyên môn sâu như Lập hồ sơ khám bệnh, Tương tác AI sẽ được đặc tả chi tiết trong tài liệu UI của Giai đoạn 3 & 4.*
