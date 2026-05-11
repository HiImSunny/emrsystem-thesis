# Đặc tả API Hệ thống EMRSystem

Tài liệu này quy định các điểm cuối (endpoints) giao tiếp cho hệ thống Quản lý Bệnh án Điện tử tích hợp AI.

## 1. Quy ước Chung (Base Conventions)
- **Base URL:** `https://api.emrsystem.vn/v1`
- **Định dạng dữ liệu:** `application/json`
- **Phương thức HTTP:** 
    - `GET`: Truy xuất dữ liệu.
    - `POST`: Tạo mới tài nguyên.
    - `PUT`: Cập nhật toàn bộ tài nguyên.
    - `PATCH`: Cập nhật một phần tài nguyên.
    - `DELETE`: Xóa tài nguyên (xóa mềm).
- **Cấu trúc Response chuẩn:**
    ```json
    {
      "success": true,
      "data": {},
      "message": "Thông báo thành công",
      "timestamp": "2026-05-11T12:00:00Z"
    }
    ```
- **Cấu trúc Error chuẩn:**
    ```json
    {
      "success": false,
      "error": {
        "code": "ERROR_CODE",
        "details": "Mô tả lỗi chi tiết"
      },
      "timestamp": "2026-05-11T12:00:00Z"
    }
    ```

## 2. Xác thực (Auth Endpoints)
| Method | URL | Mô tả | Request Body | Phân quyền |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/auth/login` | Đăng nhập hệ thống | `{ "username": "", "password": "" }` | Public |
| `POST` | `/auth/logout` | Đăng xuất | `{ "refreshToken": "" }` | All Roles |
| `POST` | `/auth/refresh` | Làm mới Token | `{ "refreshToken": "" }` | All Roles |

## 3. Quản lý Bệnh nhân (Patient Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `GET` | `/patients` | Danh sách bệnh nhân (hỗ trợ phân trang, tìm kiếm) | Admin, Receptionist, Doctor |
| `POST` | `/patients` | Đăng ký bệnh nhân mới | Admin, Receptionist |
| `GET` | `/patients/{id}` | Chi tiết bệnh nhân | Admin, Receptionist, Doctor |
| `PATCH` | `/patients/{id}` | Cập nhật thông tin bệnh nhân | Admin, Receptionist |

**Ghi chú mã hóa:**
- Các trường `IdCard` và `Phone` được trả về dưới dạng giải mã (decrypted) cho client hợp lệ.
- Việc mã hóa/giải mã được xử lý tại **Service Layer**.

## 4. Hồ sơ Bệnh án (Medical Record Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `POST` | `/medical-records` | Khởi tạo hồ sơ khám bệnh mới | Admin, Receptionist, Doctor |
| `GET` | `/medical-records/{id}` | Lấy chi tiết hồ sơ khám | Admin, Doctor |
| `PATCH` | `/medical-records/{id}/vital-signs` | Cập nhật chỉ số sinh tồn (JSON) | Doctor, Receptionist |
| `PATCH` | `/medical-records/{id}/diagnosis` | Cập nhật chẩn đoán và hướng xử trí | Doctor |

## 5. Tích hợp AI (AI Service Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `POST` | `/medical-records/{id}/ai-predict` | Gọi AI gợi ý chẩn đoán dựa trên triệu chứng | Doctor |
| `POST` | `/medical-records/{id}/ai-feedback` | Gửi phản hồi của bác sĩ về kết quả AI | Doctor |

**Request body `/ai-predict`:**
```json
{
  "symptoms": [1, 5, 12], // Danh sách ID triệu chứng
  "age": 25,
  "gender": "Nam"
}
```

## 6. Lịch hẹn (Appointment Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `GET` | `/appointments` | Danh sách lịch hẹn | Admin, Receptionist, Doctor |
| `POST` | `/appointments` | Tạo lịch hẹn mới | Admin, Receptionist |
| `PATCH` | `/appointments/{id}/status` | Cập nhật trạng thái lịch hẹn | Admin, Receptionist, Doctor |

## 7. Kê đơn thuốc (Prescription Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `POST` | `/medical-records/{id}/prescription` | Tạo đơn thuốc điện tử | Doctor |
| `GET` | `/prescriptions/{id}/print` | Lấy dữ liệu in đơn thuốc (PDF/HTML) | Doctor, Receptionist |

## 8. Quản trị và Hệ thống (System Module)
| Method | URL | Mô tả | Role |
| :--- | :--- | :--- | :--- |
| `GET` | `/logs` | Xem nhật ký hệ thống | Admin |
| `POST` | `/system/backup` | Thực hiện sao lưu CSDL (mã hóa tệp) | Admin |
| `POST` | `/system/restore` | Khôi phục CSDL | Admin |

## 9. Lưu ý về Bảo mật và Mã hóa
- **Token:** Sử dụng JWT Bearer Token trong header `Authorization: Bearer <token>`.
- **Mã hóa AES-256:**
    - Áp dụng cho: `Patients.IdCard`, `Patients.Phone`.
    - Quy trình: 
        1. Client gửi dữ liệu thô qua HTTPS.
        2. API Layer nhận dữ liệu.
        3. **Service Layer** mã hóa dữ liệu trước khi chuyển xuống Repository để lưu vào DB.
        4. Khi truy vấn, **Service Layer** giải mã dữ liệu từ DB trước khi trả về DTO cho API.
    - API luôn trả về giá trị đã giải mã cho các client có quyền truy cập tương ứng.
