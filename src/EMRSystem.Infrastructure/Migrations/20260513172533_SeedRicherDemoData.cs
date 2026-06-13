using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMRSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedRicherDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE FROM [PrescriptionDetails];
                DELETE FROM [Prescriptions];
                DELETE FROM [AiFeedbacks];
                DELETE FROM [AiSuggestions];
                DELETE FROM [RecordSymptoms];
                DELETE FROM [MedicalRecords];
                DELETE FROM [Appointments];
                DELETE FROM [SystemLogs];
                DELETE FROM [Patients];
                DELETE FROM [Medicines];
                DELETE FROM [Diseases];
                DELETE FROM [Symptoms];
                DELETE FROM [RefreshTokens];
                DELETE FROM [Doctors] WHERE [DoctorId] > 1;
                DELETE FROM [Users] WHERE [UserId] > 3;
                """);

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1,
                column: "Description",
                value: "Theo dõi bệnh mạn tính, nội tổng quát và điều trị nội khoa");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "Description",
                value: "Khám ngoại tổng quát, vết thương phần mềm và theo dõi sau thủ thuật");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "Description",
                value: "Chăm sóc trẻ em, sốt siêu vi viêm họng và bệnh lý hô hấp nhi");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "Description",
                value: "Tăng huyết áp, rối loạn nhịp và theo dõi bệnh mạch vành");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "Description",
                value: "Đau đầu, chóng mặt, tê yếu chi và các bệnh lý thần kinh nội khoa");

            migrationBuilder.InsertData(
                table: "Diseases",
                columns: new[] { "DiseaseId", "Category", "Description", "DiseaseName", "DiseaseNameEn", "Icd10Code" },
                values: new object[,]
                {
                    { 1, "Hô hấp", "Thường gặp khi thay đổi thời tiết, có sốt nhẹ, ho và đau họng.", "Nhiễm trùng đường hô hấp trên", "Upper respiratory tract infection", "J06.9" },
                    { 2, "Tim mạch", "Cần theo dõi huyết áp tại nhà và tuân thủ thuốc đều.", "Tăng huyết áp nguyên phát", "Essential hypertension", "I10" },
                    { 3, "Nội tiết", "Cần kiểm soát đường huyết, chế độ ăn và vận động.", "Đái tháo đường type 2", "Type 2 diabetes mellitus", "E11.9" },
                    { 4, "Tiêu hóa", "Hay tái phát khi bỏ bữa, ăn cay nóng hoặc sử dụng cà phê.", "Viêm dạ dày", "Gastritis", "K29.7" },
                    { 5, "Hô hấp", "Cần theo dõi sát ho, sốt, SpO2 và đáp ứng kháng sinh.", "Viêm phổi", "Pneumonia", "J18.9" },
                    { 6, "Thần kinh", "Thường khởi phát khi thiếu ngủ, căng thẳng hoặc bỏ bữa.", "Đau nửa đầu", "Migraine", "G43.9" },
                    { 7, "Da liễu", "Cần dưỡng ẩm da, tránh xà phòng có mùi mạnh và tác nhân kích ứng.", "Viêm da cơ địa", "Atopic dermatitis", "L20.9" },
                    { 8, "Cơ xương khớp", "Phù hợp điều trị bảo tồn, kiểm soát cân nặng và tập phục hồi.", "Thoái hóa khớp gối", "Knee osteoarthritis", "M17.9" },
                    { 9, "Tiêu hóa", "Dễ gây mất nước, cần bù điện giải sớm.", "Viêm dạ dày ruột cấp", "Acute gastroenteritis", "A09" },
                    { 10, "Tiết niệu", "Cần uống nhiều nước, điều trị đủ kháng sinh và tái khám nếu tái phát.", "Nhiễm trùng tiết niệu", "Urinary tract infection", "N39.0" }
                });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1,
                columns: new[] { "FullName", "LicenseNumber" },
                values: new object[] { "BS. Nguyen Minh An", "BS-260001" });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "DepartmentId", "DoctorCode", "FullName", "IsActive", "LicenseNumber", "Specialty", "UserId" },
                values: new object[] { 2, 2, "BS000002", "BS. Tran Quoc Bao", true, "BS-260002", "Ngoại khoa tổng quát", 3 });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 30, 0, 0, DateTimeKind.Utc), "Ghi nhận phiên đăng nhập vào hệ thống" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 33, 0, 0, DateTimeKind.Utc), "Tạo mới bệnh nhân, lịch hẹn hoặc bệnh án" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 36, 0, 0, DateTimeKind.Utc), "Cập nhật thông tin nghiệp vụ hoặc dữ liệu bệnh án" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 39, 0, 0, DateTimeKind.Utc), "Xóa mềm hoặc vô hiệu hóa dữ liệu" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 42, 0, 0, DateTimeKind.Utc), "Sao lưu dữ liệu hệ thống định kỳ" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 45, 0, 0, DateTimeKind.Utc), "Khôi phục dữ liệu từ bản sao lưu" });

            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "MedicineId", "ActiveIngredient", "IsActive", "Manufacturer", "MedicineCode", "MedicineName", "Unit" },
                values: new object[,]
                {
                    { 1, "Paracetamol", true, "DHG Pharma", "MED001", "Paracetamol 500mg", "Vien" },
                    { 2, "Amoxicillin", true, "Imexpharm", "MED002", "Amoxicillin 500mg", "Vien" },
                    { 3, "Losartan potassium", true, "Pymepharco", "MED003", "Losartan 50mg", "Vien" },
                    { 4, "Metformin hydrochloride", true, "Domesco", "MED004", "Metformin 500mg", "Vien" },
                    { 5, "Omeprazole", true, "Traphaco", "MED005", "Omeprazole 20mg", "Vien" },
                    { 6, "Salbutamol", true, "GSK", "MED006", "Salbutamol xit", "Binh" },
                    { 7, "Cefuroxime", true, "SaviPharm", "MED007", "Cefuroxime 500mg", "Vien" },
                    { 8, "Loratadine", true, "STADA", "MED008", "Loratadine 10mg", "Vien" },
                    { 9, "Dien giai oresol", true, "OPV", "MED009", "ORS", "Goi" },
                    { 10, "Meloxicam", true, "Mekophar", "MED010", "Meloxicam 7.5mg", "Vien" },
                    { 11, "Atorvastatin", true, "Boston Pharma", "MED011", "Atorvastatin 20mg", "Vien" },
                    { 12, "Nitrofurantoin", true, "Vidipha", "MED012", "Nitrofurantoin 100mg", "Vien" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "Address", "Allergies", "CreatedAt", "DateOfBirth", "FullName", "Gender", "IdCard", "IsActive", "MedicalHistory", "PatientCode", "Phone" },
                values: new object[,]
                {
                    { 1, "45 Nguyen Du, Ben Nghe, Quan 1, TP.HCM", "Di ung penicillin", new DateTime(2026, 2, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1988, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Thi Lan Anh", "Female", "m5yETdhDlohnjNlCL//Ihg==", true, "Tăng huyết áp 5 năm, đã uống thuốc đều", "BN20260001", "e+iWQ7T8jhD1tJN1o3avdw==" },
                    { 2, "188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM", null, new DateTime(2026, 2, 2, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1975, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le Van Binh", "Male", "e4mOuXWbfLcZYQtfxF/ZAA==", true, "Đái tháo đường type 2, HbA1c dao dong", "BN20260002", "dPYnmank0KRctZRQ2J6iGw==" },
                    { 3, "22 Quang Trung, Phuong 10, Go Vap, TP.HCM", "Di ung hai san", new DateTime(2026, 2, 3, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1996, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tran Hoai Thu", "Female", "L7/qUZ8eb71u+FfGyy8vjg==", true, "Viêm mũi dị ứng mỗi khi đổi mùa", "BN20260003", "DxFwJkJEKS52BIGJq6YaEQ==" },
                    { 4, "91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM", null, new DateTime(2026, 2, 4, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1982, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pham Quoc Dat", "Male", "79YYxTohjJPejI55Kj/9/g==", true, "Hút thuốc 10 năm, đã giảm còn 5 điếu mỗi ngày", "BN20260004", "I+aVX94pYQNDjMpml1AIAw==" },
                    { 5, "12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM", "Di ung bui", new DateTime(2026, 2, 5, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2001, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vo My Duyen", "Female", "R2/+4q6FIDxT3/PHKb24tA==", true, "Hen phế quản từ nhỏ, mang theo bình xịt khi cần", "BN20260005", "9rg+xHlWZGSd9vEWSy48Uw==" },
                    { 6, "7 Luong The Vinh, Son Ky, Tan Phu, TP.HCM", null, new DateTime(2026, 2, 6, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2010, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoang Gia Huy", "Male", "xDurdz77gxQircDf8Vd5ZA==", true, "Khám nhi định kỳ, thể trạng tốt", "BN20260006", "aK6ONaw3+5SBupwvi82SWQ==" },
                    { 7, "63 Hoa Lan, Phuong 2, Phu Nhuan, TP.HCM", "Di ung my pham co mui", new DateTime(2026, 2, 7, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1992, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bui Khanh Linh", "Female", "sSJ6PM9amSudhcr1PAz09Q==", true, "Viêm da cơ địa tai phat vung co va cang tay", "BN20260007", "57rWdD1M4LnIJGzK0kAdKQ==" },
                    { 8, "118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM", null, new DateTime(2026, 2, 8, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1968, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dang Tuan Kiet", "Male", "wJRGZUaI/zs3uEWrdCuQWQ==", true, "Thoái hóa khớp gối hai ben, di lai cham", "BN20260008", "FuLS2N/50KTY+79urDVNOA==" },
                    { 9, "5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM", null, new DateTime(2026, 2, 9, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1985, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phan Nhu Quynh", "Female", "M4rdDtC9oegBIKNwhHrxzw==", true, "Đã cắt túi mật năm 2023", "BN20260009", "Ml2/dJPLDEGY9cRjd3TaFQ==" },
                    { 10, "240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM", null, new DateTime(2026, 2, 10, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1999, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Do Minh Khoa", "Male", "Jche5FjRLv7QFLN9GMEnJw==", true, "Đau dạ dày tái phát khi thức khuya", "BN20260010", "8RgY0RyYd3v1tShvnM5Ihw==" },
                    { 11, "31 To Hien Thanh, Hiep Phu, Thu Duc, TP.HCM", null, new DateTime(2026, 2, 11, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1979, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Bao Tram", "Female", "rBe3EuJ8qHMcB/QjnL1VuA==", true, "Rối loạn lipid máu, từng bỏ thuốc 1 tháng", "BN20260011", "atC0aWHKBKaOdz8Uw7rHmw==" },
                    { 12, "66 Cao Thang, Phuong 4, Quan 10, TP.HCM", null, new DateTime(2026, 2, 12, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1987, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le Anh Quan", "Male", "Autcp6puadrnxFN2KaWHUQ==", true, "Migraine 3 năm, tăng khi căng thẳng", "BN20260012", "wmRpbTJJF2DUhP0R0xSBPA==" },
                    { 13, "81 Tran Hung Dao, Phuong 2, Quan 5, TP.HCM", "Di ung tom cua", new DateTime(2026, 2, 13, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2016, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tran Gia Han", "Female", "4wTqIwUPVYUS3QIpe25wSA==", true, "Trẻ dễ viêm họng khi học cả ngày trong phòng lạnh", "BN20260013", "QwXb1EC9PWfUWiAAntIt7g==" },
                    { 14, "142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM", null, new DateTime(2026, 2, 14, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1959, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pham Huu Nhan", "Male", "JXFTckMX7zkaNUDyUGLWNw==", true, "Tăng huyết áp, bệnh mạch vành đã đặt stent năm 2022", "BN20260014", "GVpUgpFSDwmotpJkpafeyQ==" },
                    { 15, "19 Dao Su Tich, Phuoc Kien, Nha Be, TP.HCM", null, new DateTime(2026, 2, 15, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1994, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vu Ngoc Mai", "Female", "0J101ubgZg6hnyksKkFi3g==", true, "Thiếu máu thiếu sắt sau sinh, hay mệt khi mất ngủ", "BN20260015", "5LnKT6RGqITVnpBpuTlKPg==" },
                    { 16, "88 Le Loi, Thi Tran Hoc Mon, TP.HCM", null, new DateTime(2026, 2, 16, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2004, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Huynh Duc Thinh", "Male", "ijIay/fpbGs2FOgolGvllQ==", true, "Viêm mũi xoang mạn, hay nghẹt mũi về đêm", "BN20260016", "zEYkNnDA0ExdQk1fzCgvQQ==" },
                    { 17, "205 Au Co, Phuong 9, Tan Binh, TP.HCM", null, new DateTime(2026, 2, 17, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1972, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Thu Phuong", "Female", "Zfm7cuBQmoSGKyl4m/UNmg==", true, "Đái tháo đường type 2, tung bo bua sang nhieu", "BN20260017", "LJFBDZ/+WwrQZXn4Y3qD+A==" },
                    { 18, "47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM", null, new DateTime(2026, 2, 18, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1980, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mai Thanh Son", "Male", "ewGpPYY+2fFLbzO3KkPvuw==", true, "Gan nhiễm mỡ và tăng men gan nhẹ", "BN20260018", "s3ENk9Xq7c9AxbjSlE9+gw==" },
                    { 19, "73 Vinh Khanh, Phuong 8, Quan 4, TP.HCM", "Di ung sua bo", new DateTime(2026, 2, 19, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cao Bảo Châu", "Female", "hMjet0EDGYGZS08Xj1dKCA==", true, "Hội chứng ruột kích thích, dễ đau bụng khi stress", "BN20260019", "jOqr4T9O20a9gsEIWI0qhg==" },
                    { 20, "14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM", null, new DateTime(2026, 2, 20, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2013, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lam Gia Bao", "Male", "PpxtwrHGDOVrWlIzcDEkwQ==", true, "Tiền sử viêm phổi năm 2025, cần theo dõi hô hấp", "BN20260020", "gMtlTdmQ8nl4VPZ8Prdi1A==" }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 0, 0, 0, DateTimeKind.Utc), "Quản trị vận hành toàn bộ hệ thống EMR" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 5, 0, 0, DateTimeKind.Utc), "Bác sĩ thăm khám, lập bệnh án và kê đơn" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 10, 0, 0, DateTimeKind.Utc), "Nhân viên tiếp đón, tạo lịch hẹn và hồ sơ tiếp nhận" });

            migrationBuilder.InsertData(
                table: "Symptoms",
                columns: new[] { "SymptomId", "Description", "SymptomCode", "SymptomName" },
                values: new object[,]
                {
                    { 1, "Thân nhiệt tăng, cơ thể kèm mệt mỏi và ớn lạnh", "SYM001", "Sốt" },
                    { 2, "Ho khan hoặc ho có đờm kéo dài", "SYM002", "Ho" },
                    { 3, "Cảm giác thiếu hơi, thở nhanh hoặc thở gấp", "SYM003", "Khó thở" },
                    { 4, "Đau tức ngực, có thể lan vai trái hoặc lưngưng", "SYM004", "Đau ngực" },
                    { 5, "Đau âm ỉ hoặc giật từng cơn vùng đầu", "SYM005", "Đau đầu" },
                    { 6, "Hoa mắt, quay cuồng, dễ mất thăng bằng", "SYM006", "Chóng mặt" },
                    { 7, "Đau vùng thượng vị, quanh rốn hoặc hạ vị", "SYM007", "Đau bụng" },
                    { 8, "Có cảm giác nôn nao hoặc nôn thực sự", "SYM008", "Buồn nôn" },
                    { 9, "Đi ngoài phân lỏng nhiều lần trong ngày", "SYM009", "Tiêu chảy" },
                    { 10, "Đau khi vận động, cứng khớp vào buổi sáng", "SYM010", "Đau khớp" },
                    { 11, "Nổi sẩn đỏ, ngứa hoặc kích ứng trên da", "SYM011", "Phát ban" },
                    { 12, "Ngủ không sâu, thức giấc nhiều lần trong đêm", "SYM012", "Khó ngủ" },
                    { 13, "Rát họng, đau tăng khi nuốt hoặc nói", "SYM013", "Đau họng" },
                    { 14, "Chảy nước mũi hoặc nghẹt mũi kéo dài", "SYM014", "Sổ mũi" },
                    { 15, "Cảm giác uể oải, giảm sức làm việc và sinh hoạt", "SYM015", "Mệt mỏi" },
                    { 16, "Khát nhiều hơn bình thường, phải uống nước liên tục", "SYM016", "Khát nước" },
                    { 17, "Đi tiểu nhiều lần trong ngày hoặc về đêm", "SYM017", "Tiểu nhiều lần" },
                    { 18, "Đau rát hoặc khó chịu khi đi tiểu", "SYM018", "Tiểu buốt" },
                    { 19, "Sưng nề vùng cẳng chân hoặc cổ chân", "SYM019", "Phù chân" },
                    { 20, "Nóng rát sau xương ức, tăng sau ăn hoặc khi nằm", "SYM020", "Ợ nóng" },
                    { 21, "Ngứa dai dẳng hoặc từng cơn trên da", "SYM021", "Ngứa da" },
                    { 22, "Đau nhức cơ toàn thân hoặc khu trú", "SYM022", "Đau mỏi cơ" },
                    { 23, "Ăn kém, không thấy ngon miệng", "SYM023", "Chán ăn" },
                    { 24, "Cảm giác lạnh run, rét dù nhiệt độ môi trường bình thường", "SYM024", "Ớn lạnh" },
                    { 25, "Thở ra có tiếng rít hoặc ran ngáy", "SYM025", "Khò khè" },
                    { 26, "Hắt hơi liên tục hoặc từng cơn, thường liên quan dị ứng", "SYM026", "Hắt hơi" },
                    { 27, "Hạch bạch huyết vùng cổ sưng to, có thể đau hoặc không", "SYM027", "Sưng hạch cổ" },
                    { 28, "Đau nhức trong tai hoặc quanh tai", "SYM028", "Đau tai" },
                    { 29, "Đi tiêu khó, phân cứng, khoảng cách giữa các lần đi tiêu dài", "SYM029", "Táo bón" },
                    { 30, "Cảm giác căng tức bụng, ợ hơi nhiều", "SYM030", "Đầy bụng chướng hơi" },
                    { 31, "Nôn ra dịch có máu đỏ tươi hoặc máu đen", "SYM031", "Nôn ra máu" },
                    { 32, "Phân màu đen như bã cà phê, dấu hiệu xuất huyết tiêu hóa trên", "SYM032", "Đi ngoài phân đen" },
                    { 33, "Cảm giác tim đập nhanh, mạnh hoặc không đều", "SYM033", "Hồi hộp đánh trống ngực" },
                    { 34, "Đau từ ngực lan xuống cánh tay trái, dấu hiệu thiếu máu cơ tim", "SYM034", "Đau lan xuống cánh tay trái" },
                    { 35, "Cứng khớp kéo dài >30 phút vào buổi sáng, đặc trưng viêm khớp dạng thấp", "SYM035", "Cứng khớp buổi sáng" },
                    { 36, "Khớp sưng to, nóng đỏ, có thể kèm tràn dịch", "SYM036", "Sưng khớp" },
                    { 37, "Đau lan từ thắt lưng xuống mông và chân, dọc đường đi dây thần kinh tọa", "SYM037", "Đau thần kinh tọa" },
                    { 38, "Nước tiểu có màu hồng hoặc đỏ, có thể nhìn thấy bằng mắt thường", "SYM038", "Tiểu máu" },
                    { 39, "Nước tiểu đục, có thể có mùi hôi bất thường", "SYM039", "Tiểu đục" },
                    { 40, "Giảm cân nhanh không rõ nguyên nhân, >5% trọng lượng trong 1 tháng", "SYM040", "Sụt cân không chủ ý" }
                });

            migrationBuilder.InsertData(
                table: "SystemLogs",
                columns: new[] { "LogId", "ActionId", "CreatedAt", "IpAddress", "NewValue", "OldValue", "RecordId", "TableName", "UserId" },
                values: new object[,]
                {
                    { 1L, 1, new DateTime(2026, 5, 1, 1, 0, 0, 0, DateTimeKind.Utc), "127.0.0.1", "{\"username\":\"admin_khang\"}", null, 1, "Users", 1 },
                    { 4L, 3, new DateTime(2026, 5, 2, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.11", "{\"status\":\"COMPLETED\"}", "{\"status\":\"IN_PROGRESS\"}", 1, "MedicalRecords", 2 },
                    { 5L, 3, new DateTime(2026, 5, 3, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.12", "{\"treatmentPlan\":\"updated\"}", "{\"treatmentPlan\":\"pending\"}", 8, "MedicalRecords", 3 },
                    { 11L, 5, new DateTime(2026, 5, 7, 1, 0, 0, 0, DateTimeKind.Utc), "127.0.0.1", "{\"backup\":\"nightly_20260506.bak\"}", null, null, "System", 1 },
                    { 12L, 5, new DateTime(2026, 5, 8, 1, 0, 0, 0, DateTimeKind.Utc), "127.0.0.1", "{\"backup\":\"nightly_20260507.bak\",\"source\":\"scheduler\"}", null, null, "System", null },
                    { 14L, 2, new DateTime(2026, 5, 10, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.11", "{\"prescriptionCode\":\"RX20260312001\"}", null, 1, "Prescriptions", 2 },
                    { 16L, 3, new DateTime(2026, 5, 12, 1, 0, 0, 0, DateTimeKind.Utc), "127.0.0.1", "{\"lastLoginAt\":\"2026-05-13T22:05:00Z\"}", "{\"isActive\":true}", 8, "Users", 1 },
                    { 19L, 2, new DateTime(2026, 5, 15, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.12", "{\"prescriptionCode\":\"RX20260315004\"}", null, 4, "Prescriptions", 3 },
                    { 20L, 6, new DateTime(2026, 5, 16, 1, 0, 0, 0, DateTimeKind.Utc), "127.0.0.1", "{\"status\":\"verified\"}", "{\"restorePoint\":\"nightly_20260501.bak\"}", null, "System", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LastLoginAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 1, 8, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 0, 40, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Email", "FullName", "LastLoginAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 1, 9, 1, 0, 0, 0, DateTimeKind.Utc), "nguyen.minhan@emr.vn", "BS. Nguyen Minh An", new DateTime(2026, 5, 13, 23, 10, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Email", "FullName", "LastLoginAt", "PasswordHash", "RoleId", "Username" },
                values: new object[] { new DateTime(2026, 1, 10, 1, 0, 0, 0, DateTimeKind.Utc), "tran.quocbao@emr.vn", "BS. Tran Quoc Bao", new DateTime(2026, 5, 13, 22, 50, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 2, "doctor_tranbao" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FullName", "IsActive", "LastLoginAt", "PasswordHash", "RoleId", "Username" },
                values: new object[,]
                {
                    { 4, new DateTime(2026, 1, 11, 1, 0, 0, 0, DateTimeKind.Utc), "le.thuha@emr.vn", "BS. Le Thu Ha", true, new DateTime(2026, 5, 13, 21, 55, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 2, "doctor_lethuha" },
                    { 5, new DateTime(2026, 1, 12, 1, 0, 0, 0, DateTimeKind.Utc), "pham.duclong@emr.vn", "BS. Pham Duc Long", true, new DateTime(2026, 5, 13, 20, 40, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 2, "doctor_phamlong" },
                    { 6, new DateTime(2026, 1, 13, 1, 0, 0, 0, DateTimeKind.Utc), "vo.haiyen@emr.vn", "BS. Vo Hai Yen", true, new DateTime(2026, 5, 13, 20, 15, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 2, "doctor_vohaiyen" },
                    { 7, new DateTime(2026, 1, 14, 1, 0, 0, 0, DateTimeKind.Utc), "tran.binh@emr.vn", "Tran Thi Binh", true, new DateTime(2026, 5, 13, 23, 25, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_tran" },
                    { 8, new DateTime(2026, 1, 15, 1, 0, 0, 0, DateTimeKind.Utc), "phan.baongoc@emr.vn", "Phan Bao Ngoc", true, new DateTime(2026, 5, 13, 22, 5, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_ngoc" },
                    { 9, new DateTime(2026, 1, 16, 1, 0, 0, 0, DateTimeKind.Utc), "dang.hoainam@emr.vn", "Dang Hoai Nam", true, new DateTime(2026, 5, 13, 21, 30, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_nam" },
                    { 10, new DateTime(2026, 1, 17, 1, 0, 0, 0, DateTimeKind.Utc), "ho.khanhlinh@emr.vn", "Ho Khanh Linh", true, new DateTime(2026, 5, 13, 21, 5, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_linh" },
                    { 11, new DateTime(2026, 1, 18, 1, 0, 0, 0, DateTimeKind.Utc), "bui.giahan@emr.vn", "Bui Gia Han", true, new DateTime(2026, 5, 13, 20, 55, 0, 0, DateTimeKind.Utc), "$2a$11$nYjBDgieGW0kDmCo9meoEux6Cx7YYs4qbQ/aQM5VzblhrQrti19v.", 3, "receptionist_han" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "CreatedAt", "DoctorId", "Note", "PatientId", "Reason", "StatusId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 5, 6, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 6, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Người nhà xin sắp xếp khung giờ sau 9h sáng.", 2, "Ho dai dẳng và sốt nhẹ từ cuối tuần trước", 3 },
                    { 4, new DateTime(2026, 5, 8, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Lễ tân đã đổi lịch 1 lần theo yêu cầu bệnh nhân.", 4, "Đau bụng âm ỉ sau bữa tối", 2 },
                    { 6, new DateTime(2026, 5, 10, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 1, 50, 0, 0, DateTimeKind.Utc), 2, "Người nhà xin sắp xếp khung giờ sau 9h sáng.", 6, "Đau khớp gối khi leo cầu thang", 3 },
                    { 7, new DateTime(2026, 5, 11, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Cần mang theo đơn thuốc cũ và kết quả xét nghiệm gần nhất.", 7, "Tái khám da liễu sau 10 ngày bôi thuốc", 2 },
                    { 8, new DateTime(2026, 5, 12, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Lễ tân đã đổi lịch 1 lần theo yêu cầu bệnh nhân.", 8, "Theo dõi đường huyết và chế độ ăn", 3 },
                    { 10, new DateTime(2026, 5, 14, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Người nhà xin sắp xếp khung giờ sau 9h sáng.", 10, "Tiểu buốt và tiểu nhiều lần", 2 },
                    { 15, new DateTime(2026, 5, 19, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Cần mang theo đơn thuốc cũ và kết quả xét nghiệm gần nhất.", 15, "Chóng mặt thoáng qua vào buổi sáng", 3 },
                    { 16, new DateTime(2026, 5, 20, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Lễ tân đã đổi lịch 1 lần theo yêu cầu bệnh nhân.", 16, "Đau khớp gối khi leo cầu thang", 2 },
                    { 17, new DateTime(2026, 5, 21, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Đã nhắc hẹn qua Zalo, bệnh nhân xác nhận sẽ tới.", 17, "Tái khám da liễu sau 10 ngày bôi thuốc", 3 },
                    { 18, new DateTime(2026, 5, 22, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 1, 50, 0, 0, DateTimeKind.Utc), 2, "Người nhà xin sắp xếp khung giờ sau 9h sáng.", 18, "Theo dõi đường huyết và chế độ ăn", 4 },
                    { 19, new DateTime(2026, 5, 23, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Cần mang theo đơn thuốc cũ và kết quả xét nghiệm gần nhất.", 19, "Đánh giá lại hô hấp sau đợt viêm phổi", 2 }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "DepartmentId", "DoctorCode", "FullName", "IsActive", "LicenseNumber", "Specialty", "UserId" },
                values: new object[,]
                {
                    { 3, 3, "BS000003", "BS. Le Thu Ha", true, "BS-260003", "Nhi hô hấp", 4 },
                    { 4, 4, "BS000004", "BS. Pham Duc Long", true, "BS-260004", "Tim mạch can thiệp", 5 },
                    { 5, 5, "BS000005", "BS. Vo Hai Yen", true, "BS-260005", "Thần kinh nội khoa", 6 }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "RecordId", "ChiefComplaint", "ClinicalNotes", "CreatedAt", "DiagnosisText", "DiseaseId", "DoctorId", "PatientId", "RecordCode", "StatusId", "TreatmentPlan", "UserId", "VisitDate", "VitalSigns" },
                values: new object[,]
                {
                    { 1, "Sốt nhẹ, đau họng và ho khan 3 ngày", "Họng sưng đỏ nhẹ, nghe phổi chưa ghi nhận ran.", new DateTime(2026, 3, 1, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng đường hô hấp trên", 1, 1, 1, "MR202603010001", 3, "Nghỉ ngơi, uống nhiều nước ấm, hạ sốt và theo dõi nếu ho tăng.", 7, new DateTime(2026, 3, 1, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.8C, mạch 88, HA 118/76, SpO2 98%" },
                    { 3, "Khát nước nhiều, tiểu đêm 2 lần, mệt sau bữa trưa", "Cần tư vấn lại về bữa phụ và chế độ ăn ít tinh bột nhanh.", new DateTime(2026, 3, 5, 4, 25, 0, 0, DateTimeKind.Utc), "Đái tháo đường type 2", 3, 1, 3, "MR202603050003", 3, "Tiếp tục thuốc nền, hẹn làm HbA1c và xét nghiệm vi đạm niệm.", 9, new DateTime(2026, 3, 5, 4, 0, 0, 0, DateTimeKind.Utc), "Đường huyết mao mạch 11.2 mmol/L, HA 130/82" },
                    { 4, "Đau thượng vị sau khi bỏ bữa sáng, ợ hơi", "Đau tăng rõ sau cà phê và đồ ăn cay.", new DateTime(2026, 3, 7, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày", 4, 1, 4, "MR202603070004", 3, "Ức chế tiết acid, ăn chia nhỏ bữa và tránh ăn đêm.", 10, new DateTime(2026, 3, 7, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mạch 79, bụng mềm" },
                    { 7, "Da khô ngứa vùng cổ và nếp gấp tay", "Tổn thuong không rõ dấu hiệu nhiem trung thu phat.", new DateTime(2026, 3, 13, 3, 25, 0, 0, DateTimeKind.Utc), "Viêm da cơ địa", 7, 1, 7, "MR202603130007", 3, "Dưỡng ẩm da, bôi thuốc đúng đợt ngắn và tránh xuất hiện tác nhân kích ứng.", 8, new DateTime(2026, 3, 13, 3, 0, 0, 0, DateTimeKind.Utc), "Mạch 74, nhiệt 36.8C, khám da có mảng hồng ban" },
                    { 8, "Đau khớp gối phải khi đứng lên ngồi xuống", "Tiếng lạo nhẹ khi gập duỗi, không tràn dịch rõ.", new DateTime(2026, 3, 15, 4, 25, 0, 0, DateTimeKind.Utc), "Thoái hóa khớp gối", 8, 2, 8, "MR202603150008", 3, "Thuốc giảm đau khi cần, tập cơ đùi và giảm leo cầu thang nhiều.", 9, new DateTime(2026, 3, 15, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mạch 78, khớp gối không nóng đỏ" },
                    { 10, "Tiểu rát, nước tiểu đục và hơi tức bụng dưới", "Cần nhắc uống nước ít trong những ngày làm việc liên tục.", new DateTime(2026, 3, 19, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng tiết niệu", 10, 1, 10, "MR202603190010", 3, "Kháng sinh đủ liệu trình, tăng nước uống và hẹn tái khám nếu không giảm.", 11, new DateTime(2026, 3, 19, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.5C, HA 114/70, không đau hông lưng" },
                    { 11, "Sốt nhẹ, đau họng và ho khan 3 ngày", "Họng sưng đỏ nhẹ, nghe phổi chưa ghi nhận ran.", new DateTime(2026, 3, 21, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng đường hô hấp trên", 1, 1, 11, "MR202603210011", 3, "Nghỉ ngơi, uống nhiều nước ấm, hạ sốt và theo dõi nếu ho tăng.", 7, new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.8C, mạch 88, HA 118/76, SpO2 98%" },
                    { 13, "Khát nước nhiều, tiểu đêm 2 lần, mệt sau bữa trưa", "Cần tư vấn lại về bữa phụ và chế độ ăn ít tinh bột nhanh.", new DateTime(2026, 3, 25, 4, 25, 0, 0, DateTimeKind.Utc), "Đái tháo đường type 2", 3, 1, 13, "MR202603250013", 3, "Tiếp tục thuốc nền, hẹn làm HbA1c và xét nghiệm vi đạm niệm.", 9, new DateTime(2026, 3, 25, 4, 0, 0, 0, DateTimeKind.Utc), "Đường huyết mao mạch 11.2 mmol/L, HA 130/82" },
                    { 14, "Đau thượng vị sau khi bỏ bữa sáng, ợ hơi", "Đau tăng rõ sau cà phê và đồ ăn cay.", new DateTime(2026, 3, 27, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày", 4, 1, 14, "MR202603270014", 3, "Ức chế tiết acid, ăn chia nhỏ bữa và tránh ăn đêm.", 10, new DateTime(2026, 3, 27, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mạch 79, bụng mềm" },
                    { 17, "Da khô ngứa vùng cổ và nếp gấp tay", "Tổn thuong không rõ dấu hiệu nhiem trung thu phat.", new DateTime(2026, 4, 2, 3, 25, 0, 0, DateTimeKind.Utc), "Viêm da cơ địa", 7, 1, 17, "MR202604020017", 3, "Dưỡng ẩm da, bôi thuốc đúng đợt ngắn và tránh xuất hiện tác nhân kích ứng.", 8, new DateTime(2026, 4, 2, 3, 0, 0, 0, DateTimeKind.Utc), "Mạch 74, nhiệt 36.8C, khám da có mảng hồng ban" },
                    { 18, "Đau khớp gối phải khi đứng lên ngồi xuống", "Tiếng lạo nhẹ khi gập duỗi, không tràn dịch rõ.", new DateTime(2026, 4, 4, 4, 25, 0, 0, DateTimeKind.Utc), "Thoái hóa khớp gối", 8, 2, 18, "MR202604040018", 3, "Thuốc giảm đau khi cần, tập cơ đùi và giảm leo cầu thang nhiều.", 9, new DateTime(2026, 4, 4, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mạch 78, khớp gối không nóng đỏ" },
                    { 20, "Tiểu rát, nước tiểu đục và hơi tức bụng dưới", "Cần nhắc uống nước ít trong những ngày làm việc liên tục.", new DateTime(2026, 4, 8, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng tiết niệu", 10, 1, 20, "MR202604080020", 3, "Kháng sinh đủ liệu trình, tăng nước uống và hẹn tái khám nếu không giảm.", 11, new DateTime(2026, 4, 8, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.5C, HA 114/70, không đau hông lưng" },
                    { 21, "Sốt nhẹ, đau họng và ho khan 3 ngày", "Họng sưng đỏ nhẹ, nghe phổi chưa ghi nhận ran.", new DateTime(2026, 4, 10, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng đường hô hấp trên", 1, 1, 1, "MR202604100021", 3, "Nghỉ ngơi, uống nhiều nước ấm, hạ sốt và theo dõi nếu ho tăng.", 7, new DateTime(2026, 4, 10, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.8C, mạch 88, HA 118/76, SpO2 98%" },
                    { 23, "Khát nước nhiều, tiểu đêm 2 lần, mệt sau bữa trưa", "Cần tư vấn lại về bữa phụ và chế độ ăn ít tinh bột nhanh.", new DateTime(2026, 4, 14, 4, 25, 0, 0, DateTimeKind.Utc), "Đái tháo đường type 2", 3, 1, 3, "MR202604140023", 3, "Tiếp tục thuốc nền, hẹn làm HbA1c và xét nghiệm vi đạm niệm.", 9, new DateTime(2026, 4, 14, 4, 0, 0, 0, DateTimeKind.Utc), "Đường huyết mao mạch 11.2 mmol/L, HA 130/82" },
                    { 24, "Đau thượng vị sau khi bỏ bữa sáng, ợ hơi", "Đau tăng rõ sau cà phê và đồ ăn cay.", new DateTime(2026, 4, 16, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày", 4, 1, 4, "MR202604160024", 3, "Ức chế tiết acid, ăn chia nhỏ bữa và tránh ăn đêm.", 10, new DateTime(2026, 4, 16, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mạch 79, bụng mềm" },
                    { 27, "Da khô ngứa vùng cổ và nếp gấp tay", "Tổn thuong không rõ dấu hiệu nhiem trung thu phat.", new DateTime(2026, 4, 22, 3, 25, 0, 0, DateTimeKind.Utc), "Viêm da cơ địa", 7, 1, 7, "MR202604220027", 3, "Dưỡng ẩm da, bôi thuốc đúng đợt ngắn và tránh xuất hiện tác nhân kích ứng.", 8, new DateTime(2026, 4, 22, 3, 0, 0, 0, DateTimeKind.Utc), "Mạch 74, nhiệt 36.8C, khám da có mảng hồng ban" },
                    { 28, "Đau khớp gối phải khi đứng lên ngồi xuống", "Tiếng lạo nhẹ khi gập duỗi, không tràn dịch rõ.", new DateTime(2026, 4, 24, 4, 25, 0, 0, DateTimeKind.Utc), "Thoái hóa khớp gối", 8, 2, 8, "MR202604240028", 3, "Thuốc giảm đau khi cần, tập cơ đùi và giảm leo cầu thang nhiều.", 9, new DateTime(2026, 4, 24, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mạch 78, khớp gối không nóng đỏ" },
                    { 30, "Tiểu rát, nước tiểu đục và hơi tức bụng dưới", "Cần nhắc uống nước ít trong những ngày làm việc liên tục.", new DateTime(2026, 4, 28, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng tiết niệu", 10, 1, 10, "MR202604280030", 4, "Kháng sinh đủ liệu trình, tăng nước uống và hẹn tái khám nếu không giảm.", 11, new DateTime(2026, 4, 28, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.5C, HA 114/70, không đau hông lưng" },
                    { 31, "Sốt nhẹ, đau họng và ho khan 3 ngày", "Họng sưng đỏ nhẹ, nghe phổi chưa ghi nhận ran.", new DateTime(2026, 4, 30, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng đường hô hấp trên", 1, 1, 11, "MR202604300031", 4, "Nghỉ ngơi, uống nhiều nước ấm, hạ sốt và theo dõi nếu ho tăng.", 7, new DateTime(2026, 4, 30, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.8C, mạch 88, HA 118/76, SpO2 98%" },
                    { 33, "Khát nước nhiều, tiểu đêm 2 lần, mệt sau bữa trưa", "Cần tư vấn lại về bữa phụ và chế độ ăn ít tinh bột nhanh.", new DateTime(2026, 5, 4, 4, 25, 0, 0, DateTimeKind.Utc), "Đái tháo đường type 2", 3, 1, 13, "MR202605040033", 4, "Tiếp tục thuốc nền, hẹn làm HbA1c và xét nghiệm vi đạm niệm.", 9, new DateTime(2026, 5, 4, 4, 0, 0, 0, DateTimeKind.Utc), "Đường huyết mao mạch 11.2 mmol/L, HA 130/82" },
                    { 34, "Đau thượng vị sau khi bỏ bữa sáng, ợ hơi", "Đau tăng rõ sau cà phê và đồ ăn cay.", new DateTime(2026, 5, 6, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày", 4, 1, 14, "MR202605060034", 4, "Ức chế tiết acid, ăn chia nhỏ bữa và tránh ăn đêm.", 10, new DateTime(2026, 5, 6, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mạch 79, bụng mềm" },
                    { 37, "Da khô ngứa vùng cổ và nếp gấp tay", "Tổn thuong không rõ dấu hiệu nhiem trung thu phat.", new DateTime(2026, 5, 12, 3, 25, 0, 0, DateTimeKind.Utc), "Viêm da cơ địa", 7, 1, 17, "MR202605120037", 4, "Dưỡng ẩm da, bôi thuốc đúng đợt ngắn và tránh xuất hiện tác nhân kích ứng.", 8, new DateTime(2026, 5, 12, 3, 0, 0, 0, DateTimeKind.Utc), "Mạch 74, nhiệt 36.8C, khám da có mảng hồng ban" },
                    { 38, "Đau khớp gối phải khi đứng lên ngồi xuống", "Tiếng lạo nhẹ khi gập duỗi, không tràn dịch rõ.", new DateTime(2026, 5, 14, 4, 25, 0, 0, DateTimeKind.Utc), "Thoái hóa khớp gối", 8, 2, 18, "MR202605140038", 4, "Thuốc giảm đau khi cần, tập cơ đùi và giảm leo cầu thang nhiều.", 9, new DateTime(2026, 5, 14, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mạch 78, khớp gối không nóng đỏ" },
                    { 40, "Tiểu rát, nước tiểu đục và hơi tức bụng dưới", "Cần nhắc uống nước ít trong những ngày làm việc liên tục.", new DateTime(2026, 5, 18, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng tiết niệu", 10, 1, 20, "MR202605180040", 4, "Kháng sinh đủ liệu trình, tăng nước uống và hẹn tái khám nếu không giảm.", 11, new DateTime(2026, 5, 18, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.5C, HA 114/70, không đau hông lưng" },
                    { 41, "Sốt nhẹ, đau họng và ho khan 3 ngày", "Họng sưng đỏ nhẹ, nghe phổi chưa ghi nhận ran.", new DateTime(2026, 5, 20, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiễm trùng đường hô hấp trên", 1, 1, 1, "MR202605200041", 2, "Nghỉ ngơi, uống nhiều nước ấm, hạ sốt và theo dõi nếu ho tăng.", 7, new DateTime(2026, 5, 20, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.8C, mạch 88, HA 118/76, SpO2 98%" },
                    { 43, "Khát nước nhiều, tiểu đêm 2 lần, mệt sau bữa trưa", "Cần tư vấn lại về bữa phụ và chế độ ăn ít tinh bột nhanh.", new DateTime(2026, 5, 24, 4, 25, 0, 0, DateTimeKind.Utc), "Đái tháo đường type 2", 3, 1, 3, "MR202605240043", 2, "Tiếp tục thuốc nền, hẹn làm HbA1c và xét nghiệm vi đạm niệm.", 9, new DateTime(2026, 5, 24, 4, 0, 0, 0, DateTimeKind.Utc), "Đường huyết mao mạch 11.2 mmol/L, HA 130/82" },
                    { 44, "Đau thượng vị sau khi bỏ bữa sáng, ợ hơi", "Đau tăng rõ sau cà phê và đồ ăn cay.", new DateTime(2026, 5, 26, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày", 4, 1, 4, "MR202605260044", 2, "Ức chế tiết acid, ăn chia nhỏ bữa và tránh ăn đêm.", 10, new DateTime(2026, 5, 26, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mạch 79, bụng mềm" },
                    { 47, "Da khô ngứa vùng cổ và nếp gấp tay", "Tổn thuong không rõ dấu hiệu nhiem trung thu phat.", new DateTime(2026, 6, 1, 3, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 1, 7, "MR202606010047", 1, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 8, new DateTime(2026, 6, 1, 3, 0, 0, 0, DateTimeKind.Utc), "Mạch 74, nhiệt 36.8C, khám da có mảng hồng ban" },
                    { 48, "Đau khớp gối phải khi đứng lên ngồi xuống", "Tiếng lạo nhẹ khi gập duỗi, không tràn dịch rõ.", new DateTime(2026, 6, 3, 4, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 2, 8, "MR202606030048", 1, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 9, new DateTime(2026, 6, 3, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mạch 78, khớp gối không nóng đỏ" },
                    { 50, "Tiểu rát, nước tiểu đục và hơi tức bụng dưới", "Cần nhắc uống nước ít trong những ngày làm việc liên tục.", new DateTime(2026, 6, 7, 6, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 1, 10, "MR202606070050", 1, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 11, new DateTime(2026, 6, 7, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 37.5C, HA 114/70, không đau hông lưng" }
                });

            migrationBuilder.InsertData(
                table: "SystemLogs",
                columns: new[] { "LogId", "ActionId", "CreatedAt", "IpAddress", "NewValue", "OldValue", "RecordId", "TableName", "UserId" },
                values: new object[,]
                {
                    { 2L, 2, new DateTime(2026, 5, 1, 3, 0, 0, 0, DateTimeKind.Utc), "10.10.1.21", "{\"patientCode\":\"BN20260001\",\"fullName\":\"Nguyen Thi Lan Anh\"}", null, 1, "Patients", 7 },
                    { 3L, 2, new DateTime(2026, 5, 1, 6, 0, 0, 0, DateTimeKind.Utc), "10.10.1.22", "{\"doctorId\":4,\"status\":\"PENDING\"}", null, 1, "Appointments", 8 },
                    { 6L, 3, new DateTime(2026, 5, 4, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.13", "{\"status\":\"CONFIRMED\"}", "{\"status\":\"PENDING\"}", 3, "Appointments", 4 },
                    { 7L, 2, new DateTime(2026, 5, 5, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.1.24", "{\"patientCode\":\"BN20260006\",\"fullName\":\"Hoang Gia Huy\"}", null, 6, "Patients", 9 },
                    { 8L, 2, new DateTime(2026, 5, 5, 3, 0, 0, 0, DateTimeKind.Utc), "10.10.1.25", "{\"recordCode\":\"MR202603291015\"}", null, 15, "MedicalRecords", 10 },
                    { 9L, 3, new DateTime(2026, 5, 6, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.14", "{\"diagnosis\":\"migraine\"}", "{\"diagnosis\":\"suspected migraine\"}", 16, "MedicalRecords", 5 },
                    { 10L, 3, new DateTime(2026, 5, 6, 2, 0, 0, 0, DateTimeKind.Utc), "10.10.2.15", "{\"aiFeedback\":\"accepted\"}", "{\"aiFeedback\":null}", 6, "MedicalRecords", 6 },
                    { 13L, 2, new DateTime(2026, 5, 9, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.1.26", "{\"status\":\"CONFIRMED\"}", null, 12, "Appointments", 11 },
                    { 15L, 2, new DateTime(2026, 5, 11, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.13", "{\"modelVersion\":\"EMR-AI-2026.05\"}", null, 5, "AISuggestions", 4 },
                    { 17L, 3, new DateTime(2026, 5, 13, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.2.14", "{\"status\":\"COMPLETED\"}", "{\"status\":\"PENDING\"}", 15, "Appointments", 5 },
                    { 18L, 3, new DateTime(2026, 5, 14, 1, 0, 0, 0, DateTimeKind.Utc), "10.10.1.21", "{\"address\":\"188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM\"}", "{\"address\":\"old\"}", 2, "Patients", 7 }
                });

            migrationBuilder.InsertData(
                table: "AISuggestions",
                columns: new[] { "SuggestionId", "CreatedAt", "ModelVersion", "RecordId", "SuggestedDiagnosis" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 1, "Nghi nhiễm trùng đường hô hấp trên do virus, cần theo dõi bội nhiễm." },
                    { 3, new DateTime(2026, 3, 12, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 3, "Đái tháo đường type 2 kiem soat chua tot, can danh gia HbA1c." },
                    { 4, new DateTime(2026, 3, 13, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 4, "Viêm dạ dày liên quan chế độ ăn thất thường và stress." },
                    { 7, new DateTime(2026, 3, 16, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 7, "Nghi nhiễm trùng đường hô hấp trên do virus, cần theo dõi bội nhiễm." },
                    { 8, new DateTime(2026, 3, 17, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 8, "Tăng huyết áp chưa kiểm soát ổn định, ưu tiên điều chỉnh thuốc và nhật ký HA." },
                    { 10, new DateTime(2026, 3, 19, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 10, "Viêm dạ dày liên quan chế độ ăn thất thường và stress." },
                    { 11, new DateTime(2026, 3, 20, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 11, "Viêm phổi cong dong muc do nhe den vua." }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "CreatedAt", "DoctorId", "Note", "PatientId", "Reason", "StatusId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 5, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 5, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Đã nhắc hẹn qua Zalo, bệnh nhân xác nhận sẽ tới.", 1, "Tái khám huyết áp sau 2 tuần điều chỉnh thuốc", 2 },
                    { 3, new DateTime(2026, 5, 7, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Cần mang theo đơn thuốc cũ và kết quả xét nghiệm gần nhất.", 3, "Trẻ sốt về đêm, ăn kém", 1 },
                    { 5, new DateTime(2026, 5, 9, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 1, 50, 0, 0, DateTimeKind.Utc), 5, "Đã nhắc hẹn qua Zalo, bệnh nhân xác nhận sẽ tới.", 5, "Chóng mặt thoáng qua vào buổi sáng", 4 },
                    { 9, new DateTime(2026, 5, 13, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Đã nhắc hẹn qua Zalo, bệnh nhân xác nhận sẽ tới.", 9, "Đánh giá lại hô hấp sau đợt viêm phổi", 5 },
                    { 11, new DateTime(2026, 5, 15, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Cần mang theo đơn thuốc cũ và kết quả xét nghiệm gần nhất.", 11, "Tái khám huyết áp sau 2 tuần điều chỉnh thuốc", 2 },
                    { 12, new DateTime(2026, 5, 16, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 1, 50, 0, 0, DateTimeKind.Utc), 5, "Lễ tân đã đổi lịch 1 lần theo yêu cầu bệnh nhân.", 12, "Ho dai dẳng và sốt nhẹ từ cuối tuần trước", 3 },
                    { 13, new DateTime(2026, 5, 17, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Đã nhắc hẹn qua Zalo, bệnh nhân xác nhận sẽ tới.", 13, "Trẻ sốt về đêm, ăn kém", 1 },
                    { 14, new DateTime(2026, 5, 18, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Người nhà xin sắp xếp khung giờ sau 9h sáng.", 14, "Đau bụng âm ỉ sau bữa tối", 2 },
                    { 20, new DateTime(2026, 5, 24, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Lễ tân đã đổi lịch 1 lần theo yêu cầu bệnh nhân.", 20, "Tiểu buốt và tiểu nhiều lần", 1 }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "RecordId", "ChiefComplaint", "ClinicalNotes", "CreatedAt", "DiagnosisText", "DiseaseId", "DoctorId", "PatientId", "RecordCode", "StatusId", "TreatmentPlan", "UserId", "VisitDate", "VitalSigns" },
                values: new object[,]
                {
                    { 2, "Nhức đầu vùng gáy, huyết áp buổi sáng tăng", "Bệnh nhân thừa nhận có lúc quên thuốc khi đi công tác.", new DateTime(2026, 3, 3, 3, 25, 0, 0, DateTimeKind.Utc), "Tăng huyết áp nguyên phát", 2, 4, 2, "MR202603030002", 3, "Điều chỉnh thuốc, hướng dẫn ghi nhật ký huyết áp tại nhà.", 8, new DateTime(2026, 3, 3, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mạch 82, nhịp thở 18" },
                    { 5, "Trẻ sốt 2 ngày, ho đờm vàng, thở nhanh khi ngủ", "Nghe phổi có ran ẩm đáy hai bên đáy dưới.", new DateTime(2026, 3, 9, 6, 25, 0, 0, DateTimeKind.Utc), "Viêm phổi", 5, 3, 5, "MR202603090005", 3, "Kháng sinh, khí dung mũi, hướng dẫn theo dõi sát nhiệt độ.", 11, new DateTime(2026, 3, 9, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 38.6C, mạch 110, nhịp thở 26, SpO2 95%" },
                    { 6, "Đau nửa đầu ben trai, so anh sang, buon non", "Cơn đau khởi phát sau 2 dem ngu muon lien tiep.", new DateTime(2026, 3, 11, 2, 25, 0, 0, DateTimeKind.Utc), "Đau nửa đầu", 6, 5, 6, "MR202603110006", 3, "Thuốc giảm đau sớm khi khởi phát, vệ sinh giấc ngủ và giảm cafein.", 7, new DateTime(2026, 3, 11, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mạch 76, thần kinh khu trú âm tính" },
                    { 9, "Đi ngoài 5 lần trong ngày, bụng quặn và mệt", "Có ăn hàng rong trước ngày khởi phát triệu chứng.", new DateTime(2026, 3, 17, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày ruột cấp", 9, 3, 9, "MR202603170009", 3, "Bù điện giải, ăn mềm, theo dõi nếu còn sốt hoặc tiểu máu.", 10, new DateTime(2026, 3, 17, 5, 0, 0, 0, DateTimeKind.Utc), "Mạch 92, HA 110/70, dấu hiệu mất nước nhẹ" },
                    { 12, "Nhức đầu vùng gáy, huyết áp buổi sáng tăng", "Bệnh nhân thừa nhận có lúc quên thuốc khi đi công tác.", new DateTime(2026, 3, 23, 3, 25, 0, 0, DateTimeKind.Utc), "Tăng huyết áp nguyên phát", 2, 4, 12, "MR202603230012", 3, "Điều chỉnh thuốc, hướng dẫn ghi nhật ký huyết áp tại nhà.", 8, new DateTime(2026, 3, 23, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mạch 82, nhịp thở 18" },
                    { 15, "Trẻ sốt 2 ngày, ho đờm vàng, thở nhanh khi ngủ", "Nghe phổi có ran ẩm đáy hai bên đáy dưới.", new DateTime(2026, 3, 29, 6, 25, 0, 0, DateTimeKind.Utc), "Viêm phổi", 5, 3, 15, "MR202603290015", 3, "Kháng sinh, khí dung mũi, hướng dẫn theo dõi sát nhiệt độ.", 11, new DateTime(2026, 3, 29, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 38.6C, mạch 110, nhịp thở 26, SpO2 95%" },
                    { 16, "Đau nửa đầu ben trai, so anh sang, buon non", "Cơn đau khởi phát sau 2 dem ngu muon lien tiep.", new DateTime(2026, 3, 31, 2, 25, 0, 0, DateTimeKind.Utc), "Đau nửa đầu", 6, 5, 16, "MR202603310016", 3, "Thuốc giảm đau sớm khi khởi phát, vệ sinh giấc ngủ và giảm cafein.", 7, new DateTime(2026, 3, 31, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mạch 76, thần kinh khu trú âm tính" },
                    { 19, "Đi ngoài 5 lần trong ngày, bụng quặn và mệt", "Có ăn hàng rong trước ngày khởi phát triệu chứng.", new DateTime(2026, 4, 6, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày ruột cấp", 9, 3, 19, "MR202604060019", 3, "Bù điện giải, ăn mềm, theo dõi nếu còn sốt hoặc tiểu máu.", 10, new DateTime(2026, 4, 6, 5, 0, 0, 0, DateTimeKind.Utc), "Mạch 92, HA 110/70, dấu hiệu mất nước nhẹ" },
                    { 22, "Nhức đầu vùng gáy, huyết áp buổi sáng tăng", "Bệnh nhân thừa nhận có lúc quên thuốc khi đi công tác.", new DateTime(2026, 4, 12, 3, 25, 0, 0, DateTimeKind.Utc), "Tăng huyết áp nguyên phát", 2, 4, 2, "MR202604120022", 3, "Điều chỉnh thuốc, hướng dẫn ghi nhật ký huyết áp tại nhà.", 8, new DateTime(2026, 4, 12, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mạch 82, nhịp thở 18" },
                    { 25, "Trẻ sốt 2 ngày, ho đờm vàng, thở nhanh khi ngủ", "Nghe phổi có ran ẩm đáy hai bên đáy dưới.", new DateTime(2026, 4, 18, 6, 25, 0, 0, DateTimeKind.Utc), "Viêm phổi", 5, 3, 5, "MR202604180025", 3, "Kháng sinh, khí dung mũi, hướng dẫn theo dõi sát nhiệt độ.", 11, new DateTime(2026, 4, 18, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 38.6C, mạch 110, nhịp thở 26, SpO2 95%" },
                    { 26, "Đau nửa đầu ben trai, so anh sang, buon non", "Cơn đau khởi phát sau 2 dem ngu muon lien tiep.", new DateTime(2026, 4, 20, 2, 25, 0, 0, DateTimeKind.Utc), "Đau nửa đầu", 6, 5, 6, "MR202604200026", 3, "Thuốc giảm đau sớm khi khởi phát, vệ sinh giấc ngủ và giảm cafein.", 7, new DateTime(2026, 4, 20, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mạch 76, thần kinh khu trú âm tính" },
                    { 29, "Đi ngoài 5 lần trong ngày, bụng quặn và mệt", "Có ăn hàng rong trước ngày khởi phát triệu chứng.", new DateTime(2026, 4, 26, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày ruột cấp", 9, 3, 9, "MR202604260029", 4, "Bù điện giải, ăn mềm, theo dõi nếu còn sốt hoặc tiểu máu.", 10, new DateTime(2026, 4, 26, 5, 0, 0, 0, DateTimeKind.Utc), "Mạch 92, HA 110/70, dấu hiệu mất nước nhẹ" },
                    { 32, "Nhức đầu vùng gáy, huyết áp buổi sáng tăng", "Bệnh nhân thừa nhận có lúc quên thuốc khi đi công tác.", new DateTime(2026, 5, 2, 3, 25, 0, 0, DateTimeKind.Utc), "Tăng huyết áp nguyên phát", 2, 4, 12, "MR202605020032", 4, "Điều chỉnh thuốc, hướng dẫn ghi nhật ký huyết áp tại nhà.", 8, new DateTime(2026, 5, 2, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mạch 82, nhịp thở 18" },
                    { 35, "Trẻ sốt 2 ngày, ho đờm vàng, thở nhanh khi ngủ", "Nghe phổi có ran ẩm đáy hai bên đáy dưới.", new DateTime(2026, 5, 8, 6, 25, 0, 0, DateTimeKind.Utc), "Viêm phổi", 5, 3, 15, "MR202605080035", 4, "Kháng sinh, khí dung mũi, hướng dẫn theo dõi sát nhiệt độ.", 11, new DateTime(2026, 5, 8, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 38.6C, mạch 110, nhịp thở 26, SpO2 95%" },
                    { 36, "Đau nửa đầu ben trai, so anh sang, buon non", "Cơn đau khởi phát sau 2 dem ngu muon lien tiep.", new DateTime(2026, 5, 10, 2, 25, 0, 0, DateTimeKind.Utc), "Đau nửa đầu", 6, 5, 16, "MR202605100036", 4, "Thuốc giảm đau sớm khi khởi phát, vệ sinh giấc ngủ và giảm cafein.", 7, new DateTime(2026, 5, 10, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mạch 76, thần kinh khu trú âm tính" },
                    { 39, "Đi ngoài 5 lần trong ngày, bụng quặn và mệt", "Có ăn hàng rong trước ngày khởi phát triệu chứng.", new DateTime(2026, 5, 16, 5, 25, 0, 0, DateTimeKind.Utc), "Viêm dạ dày ruột cấp", 9, 3, 19, "MR202605160039", 4, "Bù điện giải, ăn mềm, theo dõi nếu còn sốt hoặc tiểu máu.", 10, new DateTime(2026, 5, 16, 5, 0, 0, 0, DateTimeKind.Utc), "Mạch 92, HA 110/70, dấu hiệu mất nước nhẹ" },
                    { 42, "Nhức đầu vùng gáy, huyết áp buổi sáng tăng", "Bệnh nhân thừa nhận có lúc quên thuốc khi đi công tác.", new DateTime(2026, 5, 22, 3, 25, 0, 0, DateTimeKind.Utc), "Tăng huyết áp nguyên phát", 2, 4, 2, "MR202605220042", 2, "Điều chỉnh thuốc, hướng dẫn ghi nhật ký huyết áp tại nhà.", 8, new DateTime(2026, 5, 22, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mạch 82, nhịp thở 18" },
                    { 45, "Trẻ sốt 2 ngày, ho đờm vàng, thở nhanh khi ngủ", "Nghe phổi có ran ẩm đáy hai bên đáy dưới.", new DateTime(2026, 5, 28, 6, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 3, 5, "MR202605280045", 2, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 11, new DateTime(2026, 5, 28, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiệt 38.6C, mạch 110, nhịp thở 26, SpO2 95%" },
                    { 46, "Đau nửa đầu ben trai, so anh sang, buon non", "Cơn đau khởi phát sau 2 dem ngu muon lien tiep.", new DateTime(2026, 5, 30, 2, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 5, 6, "MR202605300046", 2, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 7, new DateTime(2026, 5, 30, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mạch 76, thần kinh khu trú âm tính" },
                    { 49, "Đi ngoài 5 lần trong ngày, bụng quặn và mệt", "Có ăn hàng rong trước ngày khởi phát triệu chứng.", new DateTime(2026, 6, 5, 5, 25, 0, 0, DateTimeKind.Utc), "Đang theo dõi và chờ thêm cận lâm sàng", null, 3, 9, "MR202606050049", 1, "Hoàn tất xét nghiệm cơ bản, theo dõi triệu chứng trong 24-48 giờ.", 10, new DateTime(2026, 6, 5, 5, 0, 0, 0, DateTimeKind.Utc), "Mạch 92, HA 110/70, dấu hiệu mất nước nhẹ" }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "CreatedAt", "DoctorId", "Notes", "PrescriptionCode", "RecordId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 3, 13, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giải thích kỹ cách dùng thuốc và tác dụng phụ cần theo dõi.", "RX20260313002", 4 },
                    { 4, new DateTime(2026, 3, 15, 2, 0, 0, 0, DateTimeKind.Utc), 2, "Giải thích kỹ cách dùng thuốc và tác dụng phụ cần theo dõi.", "RX20260315004", 8 },
                    { 6, new DateTime(2026, 3, 17, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giải thích kỹ cách dùng thuốc và tác dụng phụ cần theo dõi.", "RX20260317006", 10 },
                    { 8, new DateTime(2026, 3, 19, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giải thích kỹ cách dùng thuốc và tác dụng phụ cần theo dõi.", "RX20260319008", 14 },
                    { 9, new DateTime(2026, 3, 20, 2, 0, 0, 0, DateTimeKind.Utc), 2, "Dặn bệnh nhân dùng đủ liệu trình, quay lại nếu sốt cao hơn hoặc không giảm sau 48h.", "RX20260320009", 18 },
                    { 10, new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giải thích kỹ cách dùng thuốc và tác dụng phụ cần theo dõi.", "RX20260321010", 20 }
                });

            migrationBuilder.InsertData(
                table: "RecordSymptoms",
                columns: new[] { "Id", "AddedAt", "Note", "RecordId", "SymptomId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 3, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 1, 1 },
                    { 2, new DateTime(2026, 3, 1, 3, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 1, 2 },
                    { 5, new DateTime(2026, 3, 1, 5, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 3, 6 },
                    { 6, new DateTime(2026, 3, 1, 5, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 3, 12 },
                    { 7, new DateTime(2026, 3, 1, 6, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 4, 7 },
                    { 8, new DateTime(2026, 3, 1, 6, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 4, 8 },
                    { 13, new DateTime(2026, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 7, 11 },
                    { 14, new DateTime(2026, 3, 1, 9, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 7, 12 },
                    { 15, new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 8, 10 },
                    { 16, new DateTime(2026, 3, 1, 10, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 8, 6 },
                    { 19, new DateTime(2026, 3, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 10, 7 },
                    { 20, new DateTime(2026, 3, 1, 12, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 10, 8 },
                    { 21, new DateTime(2026, 3, 1, 13, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 11, 1 },
                    { 22, new DateTime(2026, 3, 1, 13, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 11, 2 },
                    { 25, new DateTime(2026, 3, 1, 15, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 13, 6 },
                    { 26, new DateTime(2026, 3, 1, 15, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 13, 12 },
                    { 27, new DateTime(2026, 3, 1, 16, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 14, 7 },
                    { 28, new DateTime(2026, 3, 1, 16, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 14, 8 },
                    { 33, new DateTime(2026, 3, 1, 19, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 17, 11 },
                    { 34, new DateTime(2026, 3, 1, 19, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 17, 12 },
                    { 35, new DateTime(2026, 3, 1, 20, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 18, 10 },
                    { 36, new DateTime(2026, 3, 1, 20, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 18, 6 },
                    { 39, new DateTime(2026, 3, 1, 22, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 20, 7 },
                    { 40, new DateTime(2026, 3, 1, 22, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 20, 8 },
                    { 41, new DateTime(2026, 3, 1, 23, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 21, 1 },
                    { 42, new DateTime(2026, 3, 1, 23, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 21, 2 },
                    { 45, new DateTime(2026, 3, 2, 1, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 23, 6 },
                    { 46, new DateTime(2026, 3, 2, 1, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 23, 12 },
                    { 47, new DateTime(2026, 3, 2, 2, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 24, 7 },
                    { 48, new DateTime(2026, 3, 2, 2, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 24, 8 },
                    { 53, new DateTime(2026, 3, 2, 5, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 27, 11 },
                    { 54, new DateTime(2026, 3, 2, 5, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 27, 12 },
                    { 55, new DateTime(2026, 3, 2, 6, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 28, 10 },
                    { 56, new DateTime(2026, 3, 2, 6, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 28, 6 },
                    { 59, new DateTime(2026, 3, 2, 8, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 30, 7 },
                    { 60, new DateTime(2026, 3, 2, 8, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 30, 8 },
                    { 61, new DateTime(2026, 3, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 31, 1 },
                    { 62, new DateTime(2026, 3, 2, 9, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 31, 2 },
                    { 65, new DateTime(2026, 3, 2, 11, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 33, 6 },
                    { 66, new DateTime(2026, 3, 2, 11, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 33, 12 },
                    { 67, new DateTime(2026, 3, 2, 12, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 34, 7 },
                    { 68, new DateTime(2026, 3, 2, 12, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 34, 8 },
                    { 73, new DateTime(2026, 3, 2, 15, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 37, 11 },
                    { 74, new DateTime(2026, 3, 2, 15, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 37, 12 },
                    { 75, new DateTime(2026, 3, 2, 16, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 38, 10 },
                    { 76, new DateTime(2026, 3, 2, 16, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 38, 6 },
                    { 79, new DateTime(2026, 3, 2, 18, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 40, 7 },
                    { 80, new DateTime(2026, 3, 2, 18, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 40, 8 },
                    { 81, new DateTime(2026, 3, 2, 19, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 41, 1 },
                    { 82, new DateTime(2026, 3, 2, 19, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 41, 2 },
                    { 85, new DateTime(2026, 3, 2, 21, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 43, 6 },
                    { 86, new DateTime(2026, 3, 2, 21, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 43, 12 },
                    { 87, new DateTime(2026, 3, 2, 22, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 44, 7 },
                    { 88, new DateTime(2026, 3, 2, 22, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 44, 8 },
                    { 93, new DateTime(2026, 3, 3, 1, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 47, 11 },
                    { 94, new DateTime(2026, 3, 3, 1, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 47, 12 },
                    { 95, new DateTime(2026, 3, 3, 2, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 48, 10 },
                    { 96, new DateTime(2026, 3, 3, 2, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 48, 6 },
                    { 99, new DateTime(2026, 3, 3, 4, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 50, 7 },
                    { 100, new DateTime(2026, 3, 3, 4, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 50, 8 }
                });

            migrationBuilder.InsertData(
                table: "AIFeedbacks",
                columns: new[] { "FeedbackId", "ActualDiseaseId", "Comment", "DoctorId", "FeedbackAt", "IsAccepted", "SuggestionId" },
                values: new object[,]
                {
                    { 1, 1, "Goi y hop ly, phu hop kham hong va dien tien trieu chung.", 1, new DateTime(2026, 3, 11, 3, 0, 0, 0, DateTimeKind.Utc), true, 1 },
                    { 3, 3, "AI nhan dinh dung, nhung van can lam them HbA1c de chot muc do kiem soat.", 1, new DateTime(2026, 3, 13, 5, 0, 0, 0, DateTimeKind.Utc), true, 3 },
                    { 4, 4, "Phu hop lam sang, da bo sung tu van che do an.", 1, new DateTime(2026, 3, 14, 6, 0, 0, 0, DateTimeKind.Utc), true, 4 },
                    { 7, 7, "AI nghien ve nhiem trung, nhung kham da cho thay viem da co dia ro hon.", 1, new DateTime(2026, 3, 17, 9, 0, 0, 0, DateTimeKind.Utc), false, 7 },
                    { 8, 8, "Can bo sung yeu to co xuong khop va X-quang, AI de xuat chua sat.", 2, new DateTime(2026, 3, 18, 10, 0, 0, 0, DateTimeKind.Utc), false, 8 }
                });

            migrationBuilder.InsertData(
                table: "AISuggestions",
                columns: new[] { "SuggestionId", "CreatedAt", "ModelVersion", "RecordId", "SuggestedDiagnosis" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 3, 11, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 2, "Tăng huyết áp chưa kiểm soát ổn định, ưu tiên điều chỉnh thuốc và nhật ký HA." },
                    { 5, new DateTime(2026, 3, 14, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 5, "Viêm phổi cong dong muc do nhe den vua." },
                    { 6, new DateTime(2026, 3, 15, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 6, "Migraine khong aura, co yeu to thieu ngu kich phat." },
                    { 9, new DateTime(2026, 3, 18, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 9, "Đái tháo đường type 2 kiem soat chua tot, can danh gia HbA1c." },
                    { 12, new DateTime(2026, 3, 21, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 12, "Migraine khong aura, co yeu to thieu ngu kich phat." }
                });

            migrationBuilder.InsertData(
                table: "PrescriptionDetails",
                columns: new[] { "DetailId", "Dosage", "Duration", "Frequency", "MedicineId", "Note", "PrescriptionId" },
                values: new object[,]
                {
                    { 3, "1 vien", "14", "Truoc bua sang", 5, "Tranh bo bua va giam ca phe.", 2 },
                    { 4, "1 vien", "5", "Khi dau", 1, "Khong qua 4 vien moi ngay.", 2 },
                    { 7, "1 vien", "10", "Sau an toi", 10, "Dung khi dau khop tang.", 4 },
                    { 8, "1 vien", "10", "Sau bua sang", 5, "Bao ve da day khi dung NSAID.", 4 },
                    { 11, "1 vien", "5", "Sang - toi", 12, "Uong nhieu nuoc trong ngay.", 6 },
                    { 12, "1 vien", "3", "Khi dau", 1, "Dung khi khong kho chiu bung duoi.", 6 },
                    { 15, "1 vien", "30", "Sang", 3, "Ghi nhat ky huyet ap 2 lan moi ngay.", 8 },
                    { 16, "1 vien", "30", "Toi", 11, "Ket hop an giam muoi.", 8 },
                    { 17, "1 vien", "14", "Truoc bua sang", 5, "Tranh ruou bia va thuc an cay.", 9 },
                    { 18, "1 vien", "7", "Buoi toi", 8, "Giam ngua va kho chiu ve dem.", 9 },
                    { 19, "1 vien", "7", "Sang - toi", 7, "Theo doi nhiet do 2 lan moi ngay.", 10 },
                    { 20, "2 nhat", "5", "Khi kho tho", 6, "Huong dan ky thuat xit cho nguoi nha.", 10 }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "CreatedAt", "DoctorId", "Notes", "PrescriptionCode", "RecordId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 12, 2, 0, 0, 0, DateTimeKind.Utc), 4, "Dặn bệnh nhân dùng đủ liệu trình, quay lại nếu sốt cao hơn hoặc không giảm sau 48h.", "RX20260312001", 2 },
                    { 3, new DateTime(2026, 3, 14, 2, 0, 0, 0, DateTimeKind.Utc), 3, "Dặn bệnh nhân dùng đủ liệu trình, quay lại nếu sốt cao hơn hoặc không giảm sau 48h.", "RX20260314003", 5 },
                    { 5, new DateTime(2026, 3, 16, 2, 0, 0, 0, DateTimeKind.Utc), 3, "Dặn bệnh nhân dùng đủ liệu trình, quay lại nếu sốt cao hơn hoặc không giảm sau 48h.", "RX20260316005", 9 },
                    { 7, new DateTime(2026, 3, 18, 2, 0, 0, 0, DateTimeKind.Utc), 4, "Dặn bệnh nhân dùng đủ liệu trình, quay lại nếu sốt cao hơn hoặc không giảm sau 48h.", "RX20260318007", 12 }
                });

            migrationBuilder.InsertData(
                table: "RecordSymptoms",
                columns: new[] { "Id", "AddedAt", "Note", "RecordId", "SymptomId" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 3, 1, 4, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 2, 5 },
                    { 4, new DateTime(2026, 3, 1, 4, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 2, 6 },
                    { 9, new DateTime(2026, 3, 1, 7, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 5, 1 },
                    { 10, new DateTime(2026, 3, 1, 7, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 5, 3 },
                    { 11, new DateTime(2026, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 6, 5 },
                    { 12, new DateTime(2026, 3, 1, 8, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 6, 8 },
                    { 17, new DateTime(2026, 3, 1, 11, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 9, 7 },
                    { 18, new DateTime(2026, 3, 1, 11, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 9, 9 },
                    { 23, new DateTime(2026, 3, 1, 14, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 12, 5 },
                    { 24, new DateTime(2026, 3, 1, 14, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 12, 6 },
                    { 29, new DateTime(2026, 3, 1, 17, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 15, 1 },
                    { 30, new DateTime(2026, 3, 1, 17, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 15, 3 },
                    { 31, new DateTime(2026, 3, 1, 18, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 16, 5 },
                    { 32, new DateTime(2026, 3, 1, 18, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 16, 8 },
                    { 37, new DateTime(2026, 3, 1, 21, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 19, 7 },
                    { 38, new DateTime(2026, 3, 1, 21, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 19, 9 },
                    { 43, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 22, 5 },
                    { 44, new DateTime(2026, 3, 2, 0, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 22, 6 },
                    { 49, new DateTime(2026, 3, 2, 3, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 25, 1 },
                    { 50, new DateTime(2026, 3, 2, 3, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 25, 3 },
                    { 51, new DateTime(2026, 3, 2, 4, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 26, 5 },
                    { 52, new DateTime(2026, 3, 2, 4, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 26, 8 },
                    { 57, new DateTime(2026, 3, 2, 7, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 29, 7 },
                    { 58, new DateTime(2026, 3, 2, 7, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 29, 9 },
                    { 63, new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 32, 5 },
                    { 64, new DateTime(2026, 3, 2, 10, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 32, 6 },
                    { 69, new DateTime(2026, 3, 2, 13, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 35, 1 },
                    { 70, new DateTime(2026, 3, 2, 13, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 35, 3 },
                    { 71, new DateTime(2026, 3, 2, 14, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 36, 5 },
                    { 72, new DateTime(2026, 3, 2, 14, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 36, 8 },
                    { 77, new DateTime(2026, 3, 2, 17, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 39, 7 },
                    { 78, new DateTime(2026, 3, 2, 17, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 39, 9 },
                    { 83, new DateTime(2026, 3, 2, 20, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 42, 5 },
                    { 84, new DateTime(2026, 3, 2, 20, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 42, 6 },
                    { 89, new DateTime(2026, 3, 2, 23, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 45, 1 },
                    { 90, new DateTime(2026, 3, 2, 23, 8, 0, 0, DateTimeKind.Utc), "Bệnh nhân đã tự dùng thuốc tại nhà nhưng không giảm nhiều.", 45, 3 },
                    { 91, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Khởi phát 2-3 ngày trước khi vào khám.", 46, 5 },
                    { 92, new DateTime(2026, 3, 3, 0, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 46, 8 },
                    { 97, new DateTime(2026, 3, 3, 3, 0, 0, 0, DateTimeKind.Utc), "Triệu chứng tăng rõ về chiều tối.", 49, 7 },
                    { 98, new DateTime(2026, 3, 3, 3, 8, 0, 0, DateTimeKind.Utc), "Mức độ trung bình, ảnh hưởng sinh hoạt hàng ngày.", 49, 9 }
                });

            migrationBuilder.InsertData(
                table: "AIFeedbacks",
                columns: new[] { "FeedbackId", "ActualDiseaseId", "Comment", "DoctorId", "FeedbackAt", "IsAccepted", "SuggestionId" },
                values: new object[,]
                {
                    { 2, 2, "Dung huong xu tri, can nhan manh theo doi HA tai nha.", 4, new DateTime(2026, 3, 12, 4, 0, 0, 0, DateTimeKind.Utc), true, 2 },
                    { 5, 5, "Tre dap ung tot sau 48h, chan doan AI co gia tri tham khao tot.", 3, new DateTime(2026, 3, 15, 7, 0, 0, 0, DateTimeKind.Utc), true, 5 },
                    { 6, 6, "Goi y dung, da khuyen benh nhan theo doi trigger va giac ngu.", 5, new DateTime(2026, 3, 16, 8, 0, 0, 0, DateTimeKind.Utc), true, 6 }
                });

            migrationBuilder.InsertData(
                table: "PrescriptionDetails",
                columns: new[] { "DetailId", "Dosage", "Duration", "Frequency", "MedicineId", "Note", "PrescriptionId" },
                values: new object[,]
                {
                    { 1, "1 vien", "30", "Sang", 3, "Uong sau an sang va do HA tai nha.", 1 },
                    { 2, "1 vien", "30", "Toi", 11, "Uong buoi toi sau an.", 1 },
                    { 5, "1 vien", "7", "Sang - toi", 7, "Uong du lieu trinh.", 3 },
                    { 6, "1 vien", "3", "Sot tren 38.5C", 1, "Can nhac lau nguoi cho tre.", 3 },
                    { 9, "1 goi", "3", "Sau moi lan di ngoai", 9, "Pha dung huong dan, uong thanh tung ngum.", 5 },
                    { 10, "1 vien", "3", "Khi sot", 1, "Khong dung neu het sot.", 5 },
                    { 13, "1 vien", "30", "Sau bua sang va toi", 4, "Khong bo bua, theo doi duong huyet tai nha.", 7 },
                    { 14, "1 vien", "30", "Buoi toi", 11, "Tai kham sau 1 thang.", 7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AIFeedbacks",
                keyColumn: "FeedbackId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "PrescriptionDetails",
                keyColumn: "DetailId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "RecordSymptoms",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "SystemLogs",
                keyColumn: "LogId",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AISuggestions",
                keyColumn: "SuggestionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "PrescriptionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Symptoms",
                keyColumn: "SymptomId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "RecordId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Diseases",
                keyColumn: "DiseaseId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 1,
                column: "Description",
                value: "Khoa Noi tong hop");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "Description",
                value: "Khoa Ngoai tong hop");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "Description",
                value: "Khoa Nhi - So sinh");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "Description",
                value: "Khoa Tim mạch can thiệp");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "Description",
                value: "Khoa Than kinh - Tam than");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1,
                columns: new[] { "FullName", "LicenseNumber" },
                values: new object[] { "BS. Nguyen Van An", "BS-12345" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4533), "Nguoi dung dang nhap" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4536), "Tao moi ban ghi" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4537), "Cap nhat ban ghi" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4539), "Xoa ban ghi" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4540), "Sao luu co so du lieu" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4541), "Khoi phuc co so du lieu" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4361), "Quan tri vien he thong" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4363), "Bac si" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4365), "Nhan vien tiep nhan" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "LastLoginAt" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4575), null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Email", "FullName", "LastLoginAt" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4577), "nguyen.doctor@emr.vn", "BS. Nguyen Van An", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Email", "FullName", "LastLoginAt", "RoleId", "Username" },
                values: new object[] { new DateTime(2026, 5, 13, 17, 4, 50, 837, DateTimeKind.Utc).AddTicks(4579), "tran.receptionist@emr.vn", "Tran Thi Binh", null, 3, "receptionist_tran" });
        }
    }
}
