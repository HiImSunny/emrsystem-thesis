/* 
   SEED DATA FOR EMRSYSTEM
   -----------------------
   Lưu ý về bảo mật và mã hóa:
   1. Các trường nhạy cảm (Patients.IdCard, Patients.Phone) được lưu dưới dạng placeholder: 
      'AES_ENCRYPTED::[giá trị gốc]'.
   2. Khi triển khai thực tế, tầng Service sẽ mã hóa các giá trị này bằng khóa AES_256_KEY.
   3. Khóa mã hóa placeholder: 'YOUR_SECRET_AES_KEY_BASE64_HERE'
*/

USE [EMRSystem];
GO

-- 1. Roles
INSERT INTO dbo.Roles (RoleName, Description) VALUES 
(N'Admin', N'Quản trị viên toàn quyền hệ thống'),
(N'Doctor', N'Bác sĩ chuyên môn'),
(N'Receptionist', N'Nhân viên tiếp nhận và hành chính');

-- 2. Departments
INSERT INTO dbo.Departments (DepartmentName, Description) VALUES 
(N'Khoa Nội', N'Chẩn đoán và điều trị các bệnh nội khoa'),
(N'Khoa Ngoại', N'Phẫu thuật và thủ thuật ngoại khoa'),
(N'Khoa Nhi', N'Chăm sóc sức khỏe trẻ em'),
(N'Khoa Tim mạch', N'Chẩn đoán và điều trị bệnh lý tim mạch');

-- 3. AppointmentStatuses
INSERT INTO dbo.AppointmentStatuses (StatusCode, StatusName, SortOrder) VALUES 
('PENDING', N'Chờ xác nhận', 1),
('CONFIRMED', N'Đã xác nhận', 2),
('CANCELLED', N'Đã hủy', 3),
('COMPLETED', N'Đã khám', 4);

-- 4. MedicalRecordStatuses
INSERT INTO dbo.MedicalRecordStatuses (StatusCode, StatusName, SortOrder) VALUES 
('WAITING', N'Chờ khám', 1),
('IN_PROGRESS', N'Đang khám', 2),
('COMPLETED', N'Hoàn thành', 3),
('CANCELLED', N'Đã hủy', 4);

-- 5. LogActions
INSERT INTO dbo.LogActions (ActionCode, ActionName, Description) VALUES 
('LOGIN', N'Đăng nhập', N'Người dùng đăng nhập vào hệ thống'),
('CREATE', N'Tạo mới', N'Tạo mới bản ghi dữ liệu'),
('UPDATE', N'Cập nhật', N'Chỉnh sửa bản ghi dữ liệu'),
('DELETE', N'Xóa', N'Xóa bản ghi (thường là xóa mềm)'),
('BACKUP', N'Sao lưu', N'Thực hiện sao lưu cơ sở dữ liệu'),
('RESTORE', N'Khôi phục', N'Thực hiện khôi phục cơ sở dữ liệu');

-- 6. Symptoms
INSERT INTO dbo.Symptoms (SymptomName, SymptomCode, Description) VALUES 
(N'Sốt cao', 'FEVER_H', N'Nhiệt độ cơ thể > 38.5 độ C'),
(N'Ho khan', 'COUGH_D', N'Ho không có đờm'),
(N'Đau đầu', 'HEADACHE', N'Đau nhức vùng đầu'),
(N'Khó thở', 'DYSPNEA', N'Cảm giác hụt hơi, khó hít thở'),
(N'Đau ngực', 'CHEST_PAIN', N'Đau tức vùng ngực trái hoặc giữa');

-- 7. Diseases (ICD-10)
INSERT INTO dbo.Diseases (Icd10Code, DiseaseName, DiseaseNameEn, Category) VALUES 
('J00', N'Viêm mũi họng cấp (Cảm lạnh thường)', 'Acute nasopharyngitis [common cold]', N'Bệnh hệ hô hấp'),
('J18', N'Viêm phổi, tác nhân không xác định', 'Pneumonia, organism unspecified', N'Bệnh hệ hô hấp'),
('I10', N'Tăng huyết áp vô căn (nguyên phát)', 'Essential (primary) hypertension', N'Bệnh hệ tuần hoàn'),
('E11', N'Bệnh đái tháo đường không phụ thuộc insulin', 'Non-insulin-dependent diabetes mellitus', N'Bệnh nội tiết, dinh dưỡng và chuyển hóa');

-- 8. Medicines
INSERT INTO dbo.Medicines (MedicineCode, MedicineName, ActiveIngredient, Unit, Manufacturer) VALUES 
('PARA500', N'Paracetamol 500mg', 'Paracetamol', N'Viên', N'Hậu Giang Pharma'),
('AMOX500', N'Amoxicillin 500mg', 'Amoxicillin', N'Viên', N'Domesco'),
('MET40', N'Metformin 850mg', 'Metformin', N'Viên', N'Stada');

-- 9. Users (Mật khẩu giả lập 'Password123')
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Email, RoleId) VALUES 
('admin_khang', 'HASHED_PASSWORD_BCRYPT', N'Lương Duy Khang', 'khang.admin@emr.vn', (SELECT RoleId FROM Roles WHERE RoleName = 'Admin')),
('dr_minh', 'HASHED_PASSWORD_BCRYPT', N'Nguyễn Văn Minh', 'minh.dr@emr.vn', (SELECT RoleId FROM Roles WHERE RoleName = 'Doctor')),
('dr_huong', 'HASHED_PASSWORD_BCRYPT', N'Trần Thị Hương', 'huong.dr@emr.vn', (SELECT RoleId FROM Roles WHERE RoleName = 'Doctor')),
('rec_lan', 'HASHED_PASSWORD_BCRYPT', N'Lê Thị Lan', 'lan.rec@emr.vn', (SELECT RoleId FROM Roles WHERE RoleName = 'Receptionist'));

-- 10. Patients (Dữ liệu mã hóa placeholder)
INSERT INTO dbo.Patients (PatientCode, FullName, DateOfBirth, Gender, IdCard, Phone, Address) VALUES 
('BN20260001', N'Nguyễn Văn A', '1985-05-20', N'Nam', 
 /* Plaintext: 079185001234 */ 'AES_ENCRYPTED::079185001234', 
 /* Plaintext: 0909123456 */ 'AES_ENCRYPTED::0909123456', 
 N'123 Lê Lợi, Quận 1, TP.HCM'),
('BN20260002', N'Trần Thị B', '1992-11-10', N'Nữ', 
 /* Plaintext: 079192005678 */ 'AES_ENCRYPTED::079192005678', 
 /* Plaintext: 0988112233 */ 'AES_ENCRYPTED::0988112233', 
 N'456 Nguyễn Huệ, Quận 1, TP.HCM');

-- 11. Doctors
INSERT INTO dbo.Doctors (DoctorCode, FullName, Specialty, DepartmentId, UserId) VALUES 
('BS000001', N'Nguyễn Văn Minh', N'Nội tổng quát', (SELECT DepartmentId FROM Departments WHERE DepartmentName = N'Khoa Nội'), (SELECT UserId FROM Users WHERE Username = 'dr_minh')),
('BS000002', N'Trần Thị Hương', N'Tim mạch', (SELECT DepartmentId FROM Departments WHERE DepartmentName = N'Khoa Tim mạch'), (SELECT UserId FROM Users WHERE Username = 'dr_huong'));

-- 12. Appointments
INSERT INTO dbo.Appointments (PatientId, DoctorId, AppointmentDate, StatusId, Reason) VALUES 
((SELECT PatientId FROM Patients WHERE PatientCode = 'BN20260001'), (SELECT DoctorId FROM Doctors WHERE DoctorCode = 'BS000001'), '2026-05-12 08:30:00', (SELECT StatusId FROM AppointmentStatuses WHERE StatusCode = 'CONFIRMED'), N'Sốt cao 2 ngày không giảm');

-- 13. MedicalRecords
INSERT INTO dbo.MedicalRecords (RecordCode, PatientId, DoctorId, UserId, ChiefComplaint, VitalSigns, ClinicalNotes, StatusId) VALUES 
('HSK20260511001', (SELECT PatientId FROM Patients WHERE PatientCode = 'BN20260001'), (SELECT DoctorId FROM Doctors WHERE DoctorCode = 'BS000001'), (SELECT UserId FROM Users WHERE Username = 'dr_minh'), 
 N'Sốt cao, ho khan', N'{"temperature": 39.2, "heart_rate": 95, "blood_pressure": "120/80", "spO2": 98}', 
 N'Bệnh nhân có biểu hiện viêm họng, phổi nghe rên ẩm nhẹ.', (SELECT StatusId FROM MedicalRecordStatuses WHERE StatusCode = 'IN_PROGRESS'));

-- 14. RecordSymptoms
INSERT INTO dbo.RecordSymptoms (RecordId, SymptomId, Note) VALUES 
((SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001'), (SELECT SymptomId FROM Symptoms WHERE SymptomCode = 'FEVER_H'), N'Sốt liên tục'),
((SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001'), (SELECT SymptomId FROM Symptoms WHERE SymptomCode = 'COUGH_D'), N'Ho nhiều về đêm');

-- 15. AISuggestions
INSERT INTO dbo.AISuggestions (RecordId, SuggestedDiagnosis, ModelVersion) VALUES 
((SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001'), 
 N'[{"diseaseName": "Viêm phổi", "icd10Code": "J18", "probability": 0.82}, {"diseaseName": "Viêm mũi họng cấp", "icd10Code": "J00", "probability": 0.15}]', 'v1.2.0');

-- 16. AIFeedbacks
INSERT INTO dbo.AIFeedbacks (SuggestionId, DoctorId, IsAccepted, Comment) VALUES 
((SELECT SuggestionId FROM AISuggestions WHERE RecordId = (SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001')), 
 (SELECT DoctorId FROM Doctors WHERE DoctorCode = 'BS000001'), 1, N'Gợi ý khá chính xác với biểu hiện lâm sàng');

-- 17. Prescriptions
INSERT INTO dbo.Prescriptions (PrescriptionCode, RecordId, DoctorId, Notes) VALUES 
('PRES20260511001', (SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001'), (SELECT DoctorId FROM Doctors WHERE DoctorCode = 'BS000001'), N'Uống nhiều nước, nghỉ ngơi tại chỗ');

-- 18. PrescriptionDetails
INSERT INTO dbo.PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note) VALUES 
((SELECT PrescriptionId FROM Prescriptions WHERE PrescriptionCode = 'PRES20260511001'), (SELECT MedicineId FROM Medicines WHERE MedicineCode = 'PARA500'), N'1 viên', N'3 lần/ngày', N'5 ngày', N'Uống sau ăn, khi sốt > 38.5'),
((SELECT PrescriptionId FROM Prescriptions WHERE PrescriptionCode = 'PRES20260511001'), (SELECT MedicineId FROM Medicines WHERE MedicineCode = 'AMOX500'), N'1 viên', N'2 lần/ngày', N'7 ngày', N'Uống cách nhau 12 tiếng');

-- 19. SystemLogs
INSERT INTO dbo.SystemLogs (UserId, ActionId, TableName, RecordId, NewValue, IpAddress) VALUES 
((SELECT UserId FROM Users WHERE Username = 'admin_khang'), (SELECT ActionId FROM LogActions WHERE ActionCode = 'LOGIN'), NULL, NULL, NULL, '192.168.1.10'),
((SELECT UserId FROM Users WHERE Username = 'dr_minh'), (SELECT ActionId FROM LogActions WHERE ActionCode = 'CREATE'), 'MedicalRecords', (SELECT RecordId FROM MedicalRecords WHERE RecordCode = 'HSK20260511001'), N'{"RecordCode": "HSK20260511001"}', '192.168.1.15');
