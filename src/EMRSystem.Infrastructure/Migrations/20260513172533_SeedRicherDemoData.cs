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
                value: "Theo doi benh man tinh, noi tong quat va dieu tri noi khoa");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 2,
                column: "Description",
                value: "Kham ngoai tong quat, vet thuong phan mem va theo doi sau thu thuat");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 3,
                column: "Description",
                value: "Cham soc tre em, sot siu viem hong va benh ly ho hap nhi");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 4,
                column: "Description",
                value: "Tang huyet ap, roi loan nhip va theo doi benh mach vanh");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DepartmentId",
                keyValue: 5,
                column: "Description",
                value: "Dau dau, chong mat, te yeu chi va cac benh ly than kinh noi khoa");

            migrationBuilder.InsertData(
                table: "Diseases",
                columns: new[] { "DiseaseId", "Category", "Description", "DiseaseName", "DiseaseNameEn", "Icd10Code" },
                values: new object[,]
                {
                    { 1, "Ho hap", "Thuong gap khi thay doi thoi tiet, co sot nhe, ho va dau hong.", "Nhiem trung duong ho hap tren", "Upper respiratory tract infection", "J06.9" },
                    { 2, "Tim mach", "Can theo doi huyet ap tai nha va tuan thu thuoc deu.", "Tang huyet ap nguyen phat", "Essential hypertension", "I10" },
                    { 3, "Noi tiet", "Can kiem soat duong huyet, che do an va van dong.", "Dai thao duong type 2", "Type 2 diabetes mellitus", "E11.9" },
                    { 4, "Tieu hoa", "Hay tai phat khi bo bua, an cay nong hoac su dung ca phe.", "Viem da day", "Gastritis", "K29.7" },
                    { 5, "Ho hap", "Can theo doi sat ho, sot, SpO2 va dap ung khang sinh.", "Viem phoi", "Pneumonia", "J18.9" },
                    { 6, "Than kinh", "Thuong khoi phat khi thieu ngu, cang thang hoac bo bua.", "Dau nua dau", "Migraine", "G43.9" },
                    { 7, "Da lieu", "Can duong am da, tranh xa phong co mui manh va tac nhan kich ung.", "Viem da co dia", "Atopic dermatitis", "L20.9" },
                    { 8, "Co xuong khop", "Phu hop dieu tri bao ton, kiem soat can nang va tap phuc hoi.", "Thoai hoa khop goi", "Knee osteoarthritis", "M17.9" },
                    { 9, "Tieu hoa", "De gay mat nuoc, can bu dien giai som.", "Viem da day ruot cap", "Acute gastroenteritis", "A09" },
                    { 10, "Tiet nieu", "Can uong nhieu nuoc, dieu tri du khang sinh va tai kham neu tai phat.", "Nhiem trung tiet nieu", "Urinary tract infection", "N39.0" }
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
                values: new object[] { 2, 2, "BS000002", "BS. Tran Quoc Bao", true, "BS-260002", "Ngoai khoa tong quat", 3 });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 30, 0, 0, DateTimeKind.Utc), "Ghi nhan phien dang nhap vao he thong" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 33, 0, 0, DateTimeKind.Utc), "Tao moi benh nhan, lich hen hoac benh an" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 36, 0, 0, DateTimeKind.Utc), "Cap nhat thong tin nghiep vu hoac du lieu benh an" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 39, 0, 0, DateTimeKind.Utc), "Xoa mem hoac vo hieu hoa du lieu" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 42, 0, 0, DateTimeKind.Utc), "Sao luu du lieu he thong dinh ky" });

            migrationBuilder.UpdateData(
                table: "LogActions",
                keyColumn: "ActionId",
                keyValue: 6,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 45, 0, 0, DateTimeKind.Utc), "Khoi phuc du lieu tu ban sao luu" });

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
                    { 1, "45 Nguyen Du, Ben Nghe, Quan 1, TP.HCM", "Di ung penicillin", new DateTime(2026, 2, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1988, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Thi Lan Anh", "Female", "m5yETdhDlohnjNlCL//Ihg==", true, "Tang huyet ap 5 nam, da uong thuoc deu", "BN20260001", "e+iWQ7T8jhD1tJN1o3avdw==" },
                    { 2, "188 Phan Dang Luu, Phuong 3, Binh Thanh, TP.HCM", null, new DateTime(2026, 2, 2, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1975, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le Van Binh", "Male", "e4mOuXWbfLcZYQtfxF/ZAA==", true, "Dai thao duong type 2, HbA1c dao dong", "BN20260002", "dPYnmank0KRctZRQ2J6iGw==" },
                    { 3, "22 Quang Trung, Phuong 10, Go Vap, TP.HCM", "Di ung hai san", new DateTime(2026, 2, 3, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1996, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tran Hoai Thu", "Female", "L7/qUZ8eb71u+FfGyy8vjg==", true, "Viem mui di ung moi khi doi mua", "BN20260003", "DxFwJkJEKS52BIGJq6YaEQ==" },
                    { 4, "91 Dang Van Bi, Binh Tho, Thu Duc, TP.HCM", null, new DateTime(2026, 2, 4, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1982, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pham Quoc Dat", "Male", "79YYxTohjJPejI55Kj/9/g==", true, "Hut thuoc 10 nam, da giam con 5 dieu moi ngay", "BN20260004", "I+aVX94pYQNDjMpml1AIAw==" },
                    { 5, "12 Nguyen Thi Thap, Tan Phu, Quan 7, TP.HCM", "Di ung bui", new DateTime(2026, 2, 5, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2001, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vo My Duyen", "Female", "R2/+4q6FIDxT3/PHKb24tA==", true, "Hen phe quan tu nho, mang theo binh xit khi can", "BN20260005", "9rg+xHlWZGSd9vEWSy48Uw==" },
                    { 6, "7 Luong The Vinh, Son Ky, Tan Phu, TP.HCM", null, new DateTime(2026, 2, 6, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2010, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoang Gia Huy", "Male", "xDurdz77gxQircDf8Vd5ZA==", true, "Kham nhi dinh ky, the trang tot", "BN20260006", "aK6ONaw3+5SBupwvi82SWQ==" },
                    { 7, "63 Hoa Lan, Phuong 2, Phu Nhuan, TP.HCM", "Di ung my pham co mui", new DateTime(2026, 2, 7, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1992, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bui Khanh Linh", "Female", "sSJ6PM9amSudhcr1PAz09Q==", true, "Viem da co dia tai phat vung co va cang tay", "BN20260007", "57rWdD1M4LnIJGzK0kAdKQ==" },
                    { 8, "118 Cong Hoa, Phuong 4, Tan Binh, TP.HCM", null, new DateTime(2026, 2, 8, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1968, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dang Tuan Kiet", "Male", "wJRGZUaI/zs3uEWrdCuQWQ==", true, "Thoai hoa khop goi hai ben, di lai cham", "BN20260008", "FuLS2N/50KTY+79urDVNOA==" },
                    { 9, "5 Nguyen Thien Thuat, Phuong 6, Quan 3, TP.HCM", null, new DateTime(2026, 2, 9, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1985, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phan Nhu Quynh", "Female", "M4rdDtC9oegBIKNwhHrxzw==", true, "Da cat tui mat nam 2023", "BN20260009", "Ml2/dJPLDEGY9cRjd3TaFQ==" },
                    { 10, "240 Su Van Hanh, Phuong 9, Quan 10, TP.HCM", null, new DateTime(2026, 2, 10, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1999, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Do Minh Khoa", "Male", "Jche5FjRLv7QFLN9GMEnJw==", true, "Dau da day tai phat khi thuc khuya", "BN20260010", "8RgY0RyYd3v1tShvnM5Ihw==" },
                    { 11, "31 To Hien Thanh, Hiep Phu, Thu Duc, TP.HCM", null, new DateTime(2026, 2, 11, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1979, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Bao Tram", "Female", "rBe3EuJ8qHMcB/QjnL1VuA==", true, "Roi loan lipid mau, tung bo thuoc 1 thang", "BN20260011", "atC0aWHKBKaOdz8Uw7rHmw==" },
                    { 12, "66 Cao Thang, Phuong 4, Quan 10, TP.HCM", null, new DateTime(2026, 2, 12, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1987, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le Anh Quan", "Male", "Autcp6puadrnxFN2KaWHUQ==", true, "Migraine 3 nam, tang khi cang thang", "BN20260012", "wmRpbTJJF2DUhP0R0xSBPA==" },
                    { 13, "81 Tran Hung Dao, Phuong 2, Quan 5, TP.HCM", "Di ung tom cua", new DateTime(2026, 2, 13, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2016, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tran Gia Han", "Female", "4wTqIwUPVYUS3QIpe25wSA==", true, "Tre de viem hong khi hoc ca ngay trong phong lanh", "BN20260013", "QwXb1EC9PWfUWiAAntIt7g==" },
                    { 14, "142 Nguyen Anh Thu, Trung My Tay, Quan 12, TP.HCM", null, new DateTime(2026, 2, 14, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1959, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pham Huu Nhan", "Male", "JXFTckMX7zkaNUDyUGLWNw==", true, "Tang huyet ap, benh mach vanh da dat stent nam 2022", "BN20260014", "GVpUgpFSDwmotpJkpafeyQ==" },
                    { 15, "19 Dao Su Tich, Phuoc Kien, Nha Be, TP.HCM", null, new DateTime(2026, 2, 15, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1994, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vu Ngoc Mai", "Female", "0J101ubgZg6hnyksKkFi3g==", true, "Thieu mau thieu sat sau sinh, hay met khi mat ngu", "BN20260015", "5LnKT6RGqITVnpBpuTlKPg==" },
                    { 16, "88 Le Loi, Thi Tran Hoc Mon, TP.HCM", null, new DateTime(2026, 2, 16, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2004, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Huynh Duc Thinh", "Male", "ijIay/fpbGs2FOgolGvllQ==", true, "Viem mui xoang man, hay nghet mui ve dem", "BN20260016", "zEYkNnDA0ExdQk1fzCgvQQ==" },
                    { 17, "205 Au Co, Phuong 9, Tan Binh, TP.HCM", null, new DateTime(2026, 2, 17, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1972, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Thu Phuong", "Female", "Zfm7cuBQmoSGKyl4m/UNmg==", true, "Dai thao duong type 2, tung bo bua sang nhieu", "BN20260017", "LJFBDZ/+WwrQZXn4Y3qD+A==" },
                    { 18, "47 Ta Quang Buu, Phuong 5, Quan 8, TP.HCM", null, new DateTime(2026, 2, 18, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1980, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mai Thanh Son", "Male", "ewGpPYY+2fFLbzO3KkPvuw==", true, "Gan nhiem mo va tang men gan nhe", "BN20260018", "s3ENk9Xq7c9AxbjSlE9+gw==" },
                    { 19, "73 Vinh Khanh, Phuong 8, Quan 4, TP.HCM", "Di ung sua bo", new DateTime(2026, 2, 19, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cao Bao Chau", "Female", "hMjet0EDGYGZS08Xj1dKCA==", true, "Hoi chung ruot kich thich, de dau bung khi stress", "BN20260019", "jOqr4T9O20a9gsEIWI0qhg==" },
                    { 20, "14 Lac Long Quan, Phuong 10, Quan 11, TP.HCM", null, new DateTime(2026, 2, 20, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2013, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lam Gia Bao", "Male", "PpxtwrHGDOVrWlIzcDEkwQ==", true, "Tien su viem phoi nam 2025, can theo doi ho hap", "BN20260020", "gMtlTdmQ8nl4VPZ8Prdi1A==" }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 0, 0, 0, DateTimeKind.Utc), "Quan tri van hanh toan bo he thong EMR" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 5, 0, 0, DateTimeKind.Utc), "Bac si tham kham, lap benh an va ke don" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 1, 5, 1, 10, 0, 0, DateTimeKind.Utc), "Nhan vien tiep don, tao lich hen va ho so tiep nhan" });

            migrationBuilder.InsertData(
                table: "Symptoms",
                columns: new[] { "SymptomId", "Description", "SymptomCode", "SymptomName" },
                values: new object[,]
                {
                    { 1, "Than nhiet tang, co the kem met moi va on lanh", "SYM001", "Sot" },
                    { 2, "Ho khan hoac ho co dom keo dai", "SYM002", "Ho" },
                    { 3, "Cam giac thieu hoi, tho nhanh hoac tho gac", "SYM003", "Kho tho" },
                    { 4, "Dau tuc nguc, co the lan vai trai hoac lưng", "SYM004", "Dau nguc" },
                    { 5, "Dau am i hoac giat tung con vung dau", "SYM005", "Dau dau" },
                    { 6, "Hoa mat, quay cuong, de mat thang bang", "SYM006", "Chong mat" },
                    { 7, "Dau vung thuong vi, quanh ron hoac ha vi", "SYM007", "Dau bung" },
                    { 8, "Co cam giac non nao hoac non thuc su", "SYM008", "Buon non" },
                    { 9, "Di ngoai phan long nhieu lan trong ngay", "SYM009", "Tieu chay" },
                    { 10, "Dau khi van dong, cung khop vao buoi sang", "SYM010", "Dau khop" },
                    { 11, "Noi san do, ngua hoac kich ung tren da", "SYM011", "Phat ban" },
                    { 12, "Ngu khong sau, thuc giac nhieu lan trong dem", "SYM012", "Kho ngu" }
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
                    { 2, new DateTime(2026, 5, 6, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 6, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Nguoi nha xin sap xep khung gio sau 9h sang.", 2, "Ho dai dang va sot nhe tu cuoi tuan truoc", 3 },
                    { 4, new DateTime(2026, 5, 8, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 8, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Le tan da doi lich 1 lan theo yeu cau benh nhan.", 4, "Dau bung am i sau bua toi", 2 },
                    { 6, new DateTime(2026, 5, 10, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 1, 50, 0, 0, DateTimeKind.Utc), 2, "Nguoi nha xin sap xep khung gio sau 9h sang.", 6, "Dau khop goi khi leo cau thang", 3 },
                    { 7, new DateTime(2026, 5, 11, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 11, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.", 7, "Tai kham da lieu sau 10 ngay boi thuoc", 2 },
                    { 8, new DateTime(2026, 5, 12, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 12, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Le tan da doi lich 1 lan theo yeu cau benh nhan.", 8, "Theo doi duong huyet va che do an", 3 },
                    { 10, new DateTime(2026, 5, 14, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 14, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Nguoi nha xin sap xep khung gio sau 9h sang.", 10, "Tieu buot va tieu nhieu lan", 2 },
                    { 15, new DateTime(2026, 5, 19, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 19, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.", 15, "Chong mat thoang qua vao buoi sang", 3 },
                    { 16, new DateTime(2026, 5, 20, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Le tan da doi lich 1 lan theo yeu cau benh nhan.", 16, "Dau khop goi khi leo cau thang", 2 },
                    { 17, new DateTime(2026, 5, 21, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 21, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Da nhac hen qua Zalo, benh nhan xac nhan se toi.", 17, "Tai kham da lieu sau 10 ngay boi thuoc", 3 },
                    { 18, new DateTime(2026, 5, 22, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 22, 1, 50, 0, 0, DateTimeKind.Utc), 2, "Nguoi nha xin sap xep khung gio sau 9h sang.", 18, "Theo doi duong huyet va che do an", 4 },
                    { 19, new DateTime(2026, 5, 23, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 23, 1, 50, 0, 0, DateTimeKind.Utc), 1, "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.", 19, "Danh gia lai ho hap sau dot viem phoi", 2 }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "DepartmentId", "DoctorCode", "FullName", "IsActive", "LicenseNumber", "Specialty", "UserId" },
                values: new object[,]
                {
                    { 3, 3, "BS000003", "BS. Le Thu Ha", true, "BS-260003", "Nhi ho hap", 4 },
                    { 4, 4, "BS000004", "BS. Pham Duc Long", true, "BS-260004", "Tim mach can thiep", 5 },
                    { 5, 5, "BS000005", "BS. Vo Hai Yen", true, "BS-260005", "Than kinh noi khoa", 6 }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "RecordId", "ChiefComplaint", "ClinicalNotes", "CreatedAt", "DiagnosisText", "DiseaseId", "DoctorId", "PatientId", "RecordCode", "StatusId", "TreatmentPlan", "UserId", "VisitDate", "VitalSigns" },
                values: new object[,]
                {
                    { 1, "Sot nhe, dau hong va ho khan 3 ngay", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", new DateTime(2026, 3, 1, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung duong ho hap tren", 1, 1, 1, "MR202603010001", 3, "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", 7, new DateTime(2026, 3, 1, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%" },
                    { 3, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", new DateTime(2026, 3, 5, 4, 25, 0, 0, DateTimeKind.Utc), "Dai thao duong type 2", 3, 1, 3, "MR202603050003", 3, "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", 9, new DateTime(2026, 3, 5, 4, 0, 0, 0, DateTimeKind.Utc), "Duong huyet mao mach 11.2 mmol/L, HA 130/82" },
                    { 4, "Dau thượng vi sau khi bo bua sang, o hoi", "Dau tang ro sau ca phe va do an cay.", new DateTime(2026, 3, 7, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day", 4, 1, 4, "MR202603070004", 3, "Uc che tiet acid, an chia nho bua va tranh an dem.", 10, new DateTime(2026, 3, 7, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mach 79, bung mem" },
                    { 7, "Da kho ngua vung co va nep gap tay", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", new DateTime(2026, 3, 13, 3, 25, 0, 0, DateTimeKind.Utc), "Viem da co dia", 7, 1, 7, "MR202603130007", 3, "Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.", 8, new DateTime(2026, 3, 13, 3, 0, 0, 0, DateTimeKind.Utc), "Mach 74, nhiet 36.8C, kham da co mang hong ban" },
                    { 8, "Dau khop goi phai khi dung len ngoi xuong", "Tieng lac nhe khi gap duoi, khong tran dich ro.", new DateTime(2026, 3, 15, 4, 25, 0, 0, DateTimeKind.Utc), "Thoai hoa khop goi", 8, 2, 8, "MR202603150008", 3, "Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.", 9, new DateTime(2026, 3, 15, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mach 78, khop goi khong nong do" },
                    { 10, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", new DateTime(2026, 3, 19, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung tiet nieu", 10, 1, 10, "MR202603190010", 3, "Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.", 11, new DateTime(2026, 3, 19, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.5C, HA 114/70, khong dau hong lung" },
                    { 11, "Sot nhe, dau hong va ho khan 3 ngay", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", new DateTime(2026, 3, 21, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung duong ho hap tren", 1, 1, 11, "MR202603210011", 3, "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", 7, new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%" },
                    { 13, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", new DateTime(2026, 3, 25, 4, 25, 0, 0, DateTimeKind.Utc), "Dai thao duong type 2", 3, 1, 13, "MR202603250013", 3, "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", 9, new DateTime(2026, 3, 25, 4, 0, 0, 0, DateTimeKind.Utc), "Duong huyet mao mach 11.2 mmol/L, HA 130/82" },
                    { 14, "Dau thượng vi sau khi bo bua sang, o hoi", "Dau tang ro sau ca phe va do an cay.", new DateTime(2026, 3, 27, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day", 4, 1, 14, "MR202603270014", 3, "Uc che tiet acid, an chia nho bua va tranh an dem.", 10, new DateTime(2026, 3, 27, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mach 79, bung mem" },
                    { 17, "Da kho ngua vung co va nep gap tay", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", new DateTime(2026, 4, 2, 3, 25, 0, 0, DateTimeKind.Utc), "Viem da co dia", 7, 1, 17, "MR202604020017", 3, "Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.", 8, new DateTime(2026, 4, 2, 3, 0, 0, 0, DateTimeKind.Utc), "Mach 74, nhiet 36.8C, kham da co mang hong ban" },
                    { 18, "Dau khop goi phai khi dung len ngoi xuong", "Tieng lac nhe khi gap duoi, khong tran dich ro.", new DateTime(2026, 4, 4, 4, 25, 0, 0, DateTimeKind.Utc), "Thoai hoa khop goi", 8, 2, 18, "MR202604040018", 3, "Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.", 9, new DateTime(2026, 4, 4, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mach 78, khop goi khong nong do" },
                    { 20, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", new DateTime(2026, 4, 8, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung tiet nieu", 10, 1, 20, "MR202604080020", 3, "Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.", 11, new DateTime(2026, 4, 8, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.5C, HA 114/70, khong dau hong lung" },
                    { 21, "Sot nhe, dau hong va ho khan 3 ngay", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", new DateTime(2026, 4, 10, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung duong ho hap tren", 1, 1, 1, "MR202604100021", 3, "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", 7, new DateTime(2026, 4, 10, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%" },
                    { 23, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", new DateTime(2026, 4, 14, 4, 25, 0, 0, DateTimeKind.Utc), "Dai thao duong type 2", 3, 1, 3, "MR202604140023", 3, "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", 9, new DateTime(2026, 4, 14, 4, 0, 0, 0, DateTimeKind.Utc), "Duong huyet mao mach 11.2 mmol/L, HA 130/82" },
                    { 24, "Dau thượng vi sau khi bo bua sang, o hoi", "Dau tang ro sau ca phe va do an cay.", new DateTime(2026, 4, 16, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day", 4, 1, 4, "MR202604160024", 3, "Uc che tiet acid, an chia nho bua va tranh an dem.", 10, new DateTime(2026, 4, 16, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mach 79, bung mem" },
                    { 27, "Da kho ngua vung co va nep gap tay", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", new DateTime(2026, 4, 22, 3, 25, 0, 0, DateTimeKind.Utc), "Viem da co dia", 7, 1, 7, "MR202604220027", 3, "Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.", 8, new DateTime(2026, 4, 22, 3, 0, 0, 0, DateTimeKind.Utc), "Mach 74, nhiet 36.8C, kham da co mang hong ban" },
                    { 28, "Dau khop goi phai khi dung len ngoi xuong", "Tieng lac nhe khi gap duoi, khong tran dich ro.", new DateTime(2026, 4, 24, 4, 25, 0, 0, DateTimeKind.Utc), "Thoai hoa khop goi", 8, 2, 8, "MR202604240028", 3, "Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.", 9, new DateTime(2026, 4, 24, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mach 78, khop goi khong nong do" },
                    { 30, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", new DateTime(2026, 4, 28, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung tiet nieu", 10, 1, 10, "MR202604280030", 4, "Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.", 11, new DateTime(2026, 4, 28, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.5C, HA 114/70, khong dau hong lung" },
                    { 31, "Sot nhe, dau hong va ho khan 3 ngay", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", new DateTime(2026, 4, 30, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung duong ho hap tren", 1, 1, 11, "MR202604300031", 4, "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", 7, new DateTime(2026, 4, 30, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%" },
                    { 33, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", new DateTime(2026, 5, 4, 4, 25, 0, 0, DateTimeKind.Utc), "Dai thao duong type 2", 3, 1, 13, "MR202605040033", 4, "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", 9, new DateTime(2026, 5, 4, 4, 0, 0, 0, DateTimeKind.Utc), "Duong huyet mao mach 11.2 mmol/L, HA 130/82" },
                    { 34, "Dau thượng vi sau khi bo bua sang, o hoi", "Dau tang ro sau ca phe va do an cay.", new DateTime(2026, 5, 6, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day", 4, 1, 14, "MR202605060034", 4, "Uc che tiet acid, an chia nho bua va tranh an dem.", 10, new DateTime(2026, 5, 6, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mach 79, bung mem" },
                    { 37, "Da kho ngua vung co va nep gap tay", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", new DateTime(2026, 5, 12, 3, 25, 0, 0, DateTimeKind.Utc), "Viem da co dia", 7, 1, 17, "MR202605120037", 4, "Duong am da, boi thuoc dung dot ngan va tranh xuat hien tac nhan kich ung.", 8, new DateTime(2026, 5, 12, 3, 0, 0, 0, DateTimeKind.Utc), "Mach 74, nhiet 36.8C, kham da co mang hong ban" },
                    { 38, "Dau khop goi phai khi dung len ngoi xuong", "Tieng lac nhe khi gap duoi, khong tran dich ro.", new DateTime(2026, 5, 14, 4, 25, 0, 0, DateTimeKind.Utc), "Thoai hoa khop goi", 8, 2, 18, "MR202605140038", 4, "Thuoc giam dau khi can, tap co dui va giam leo cau thang nhieu.", 9, new DateTime(2026, 5, 14, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mach 78, khop goi khong nong do" },
                    { 40, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", new DateTime(2026, 5, 18, 6, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung tiet nieu", 10, 1, 20, "MR202605180040", 4, "Khang sinh du lieu trinh, tang nuoc uong va hen tai kham neu khong giam.", 11, new DateTime(2026, 5, 18, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.5C, HA 114/70, khong dau hong lung" },
                    { 41, "Sot nhe, dau hong va ho khan 3 ngay", "Hong sung do nhe, nghe phoi chua ghi nhan ran.", new DateTime(2026, 5, 20, 2, 25, 0, 0, DateTimeKind.Utc), "Nhiem trung duong ho hap tren", 1, 1, 1, "MR202605200041", 2, "Nghi ngoi, uong nhieu nuoc am, ha sot va theo doi neu ho tang.", 7, new DateTime(2026, 5, 20, 2, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.8C, mach 88, HA 118/76, SpO2 98%" },
                    { 43, "Khat nuoc nhieu, tieu dem 2 lan, met sau bua trua", "Can tu van lai ve bua phu va che do an it tinh bot nhanh.", new DateTime(2026, 5, 24, 4, 25, 0, 0, DateTimeKind.Utc), "Dai thao duong type 2", 3, 1, 3, "MR202605240043", 2, "Tiep tuc thuoc nen, hen lam HbA1c va xet nghiem vi dam niem.", 9, new DateTime(2026, 5, 24, 4, 0, 0, 0, DateTimeKind.Utc), "Duong huyet mao mach 11.2 mmol/L, HA 130/82" },
                    { 44, "Dau thượng vi sau khi bo bua sang, o hoi", "Dau tang ro sau ca phe va do an cay.", new DateTime(2026, 5, 26, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day", 4, 1, 4, "MR202605260044", 2, "Uc che tiet acid, an chia nho bua va tranh an dem.", 10, new DateTime(2026, 5, 26, 5, 0, 0, 0, DateTimeKind.Utc), "HA 116/72, mach 79, bung mem" },
                    { 47, "Da kho ngua vung co va nep gap tay", "Tổn thuong khong ro dau hieu nhiem trung thu phat.", new DateTime(2026, 6, 1, 3, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 1, 7, "MR202606010047", 1, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 8, new DateTime(2026, 6, 1, 3, 0, 0, 0, DateTimeKind.Utc), "Mach 74, nhiet 36.8C, kham da co mang hong ban" },
                    { 48, "Dau khop goi phai khi dung len ngoi xuong", "Tieng lac nhe khi gap duoi, khong tran dich ro.", new DateTime(2026, 6, 3, 4, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 2, 8, "MR202606030048", 1, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 9, new DateTime(2026, 6, 3, 4, 0, 0, 0, DateTimeKind.Utc), "HA 128/80, mach 78, khop goi khong nong do" },
                    { 50, "Tieu rat, nuoc tieu duc va hoi tuc bung duoi", "Can nhac uong nuoc it trong nhung ngay lam viec lien tuc.", new DateTime(2026, 6, 7, 6, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 1, 10, "MR202606070050", 1, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 11, new DateTime(2026, 6, 7, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 37.5C, HA 114/70, khong dau hong lung" }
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
                    { 1, new DateTime(2026, 3, 10, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 1, "Nghi nhiem trung duong ho hap tren do virus, can theo doi boi nhiem." },
                    { 3, new DateTime(2026, 3, 12, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 3, "Dai thao duong type 2 kiem soat chua tot, can danh gia HbA1c." },
                    { 4, new DateTime(2026, 3, 13, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 4, "Viem da day lien quan che do an that thuong va stress." },
                    { 7, new DateTime(2026, 3, 16, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 7, "Nghi nhiem trung duong ho hap tren do virus, can theo doi boi nhiem." },
                    { 8, new DateTime(2026, 3, 17, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 8, "Tang huyet ap chua kiem soat on dinh, uu tien dieu chinh thuoc va nhat ky HA." },
                    { 10, new DateTime(2026, 3, 19, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 10, "Viem da day lien quan che do an that thuong va stress." },
                    { 11, new DateTime(2026, 3, 20, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 11, "Viem phoi cong dong muc do nhe den vua." }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "CreatedAt", "DoctorId", "Note", "PatientId", "Reason", "StatusId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 5, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 5, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Da nhac hen qua Zalo, benh nhan xac nhan se toi.", 1, "Tai kham huyet ap sau 2 tuan dieu chinh thuoc", 2 },
                    { 3, new DateTime(2026, 5, 7, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 7, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.", 3, "Tre sot ve dem, an kem", 1 },
                    { 5, new DateTime(2026, 5, 9, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 9, 1, 50, 0, 0, DateTimeKind.Utc), 5, "Da nhac hen qua Zalo, benh nhan xac nhan se toi.", 5, "Chong mat thoang qua vao buoi sang", 4 },
                    { 9, new DateTime(2026, 5, 13, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 13, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Da nhac hen qua Zalo, benh nhan xac nhan se toi.", 9, "Danh gia lai ho hap sau dot viem phoi", 5 },
                    { 11, new DateTime(2026, 5, 15, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 15, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Can mang theo don thuoc cu va ket qua xet nghiem gan nhat.", 11, "Tai kham huyet ap sau 2 tuan dieu chinh thuoc", 2 },
                    { 12, new DateTime(2026, 5, 16, 3, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 16, 1, 50, 0, 0, DateTimeKind.Utc), 5, "Le tan da doi lich 1 lan theo yeu cau benh nhan.", 12, "Ho dai dang va sot nhe tu cuoi tuan truoc", 3 },
                    { 13, new DateTime(2026, 5, 17, 1, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Da nhac hen qua Zalo, benh nhan xac nhan se toi.", 13, "Tre sot ve dem, an kem", 1 },
                    { 14, new DateTime(2026, 5, 18, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 18, 1, 50, 0, 0, DateTimeKind.Utc), 4, "Nguoi nha xin sap xep khung gio sau 9h sang.", 14, "Dau bung am i sau bua toi", 2 },
                    { 20, new DateTime(2026, 5, 24, 2, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 24, 1, 50, 0, 0, DateTimeKind.Utc), 3, "Le tan da doi lich 1 lan theo yeu cau benh nhan.", 20, "Tieu buot va tieu nhieu lan", 1 }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "RecordId", "ChiefComplaint", "ClinicalNotes", "CreatedAt", "DiagnosisText", "DiseaseId", "DoctorId", "PatientId", "RecordCode", "StatusId", "TreatmentPlan", "UserId", "VisitDate", "VitalSigns" },
                values: new object[,]
                {
                    { 2, "Nhuc dau vung gay, huyet ap buoi sang tang", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", new DateTime(2026, 3, 3, 3, 25, 0, 0, DateTimeKind.Utc), "Tang huyet ap nguyen phat", 2, 4, 2, "MR202603030002", 3, "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", 8, new DateTime(2026, 3, 3, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mach 82, nhip tho 18" },
                    { 5, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nghe phoi co ran am day hai ben day duoi.", new DateTime(2026, 3, 9, 6, 25, 0, 0, DateTimeKind.Utc), "Viem phoi", 5, 3, 5, "MR202603090005", 3, "Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.", 11, new DateTime(2026, 3, 9, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%" },
                    { 6, "Dau nua dau ben trai, so anh sang, buon non", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", new DateTime(2026, 3, 11, 2, 25, 0, 0, DateTimeKind.Utc), "Dau nua dau", 6, 5, 6, "MR202603110006", 3, "Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.", 7, new DateTime(2026, 3, 11, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mach 76, than kinh khu tru am tinh" },
                    { 9, "Di ngoai 5 lan trong ngay, bung quai va met", "Co an hang rong truoc ngay khoi phat trieu chung.", new DateTime(2026, 3, 17, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day ruot cap", 9, 3, 9, "MR202603170009", 3, "Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.", 10, new DateTime(2026, 3, 17, 5, 0, 0, 0, DateTimeKind.Utc), "Mach 92, HA 110/70, dau hieu mat nuoc nhe" },
                    { 12, "Nhuc dau vung gay, huyet ap buoi sang tang", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", new DateTime(2026, 3, 23, 3, 25, 0, 0, DateTimeKind.Utc), "Tang huyet ap nguyen phat", 2, 4, 12, "MR202603230012", 3, "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", 8, new DateTime(2026, 3, 23, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mach 82, nhip tho 18" },
                    { 15, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nghe phoi co ran am day hai ben day duoi.", new DateTime(2026, 3, 29, 6, 25, 0, 0, DateTimeKind.Utc), "Viem phoi", 5, 3, 15, "MR202603290015", 3, "Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.", 11, new DateTime(2026, 3, 29, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%" },
                    { 16, "Dau nua dau ben trai, so anh sang, buon non", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", new DateTime(2026, 3, 31, 2, 25, 0, 0, DateTimeKind.Utc), "Dau nua dau", 6, 5, 16, "MR202603310016", 3, "Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.", 7, new DateTime(2026, 3, 31, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mach 76, than kinh khu tru am tinh" },
                    { 19, "Di ngoai 5 lan trong ngay, bung quai va met", "Co an hang rong truoc ngay khoi phat trieu chung.", new DateTime(2026, 4, 6, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day ruot cap", 9, 3, 19, "MR202604060019", 3, "Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.", 10, new DateTime(2026, 4, 6, 5, 0, 0, 0, DateTimeKind.Utc), "Mach 92, HA 110/70, dau hieu mat nuoc nhe" },
                    { 22, "Nhuc dau vung gay, huyet ap buoi sang tang", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", new DateTime(2026, 4, 12, 3, 25, 0, 0, DateTimeKind.Utc), "Tang huyet ap nguyen phat", 2, 4, 2, "MR202604120022", 3, "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", 8, new DateTime(2026, 4, 12, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mach 82, nhip tho 18" },
                    { 25, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nghe phoi co ran am day hai ben day duoi.", new DateTime(2026, 4, 18, 6, 25, 0, 0, DateTimeKind.Utc), "Viem phoi", 5, 3, 5, "MR202604180025", 3, "Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.", 11, new DateTime(2026, 4, 18, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%" },
                    { 26, "Dau nua dau ben trai, so anh sang, buon non", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", new DateTime(2026, 4, 20, 2, 25, 0, 0, DateTimeKind.Utc), "Dau nua dau", 6, 5, 6, "MR202604200026", 3, "Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.", 7, new DateTime(2026, 4, 20, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mach 76, than kinh khu tru am tinh" },
                    { 29, "Di ngoai 5 lan trong ngay, bung quai va met", "Co an hang rong truoc ngay khoi phat trieu chung.", new DateTime(2026, 4, 26, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day ruot cap", 9, 3, 9, "MR202604260029", 4, "Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.", 10, new DateTime(2026, 4, 26, 5, 0, 0, 0, DateTimeKind.Utc), "Mach 92, HA 110/70, dau hieu mat nuoc nhe" },
                    { 32, "Nhuc dau vung gay, huyet ap buoi sang tang", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", new DateTime(2026, 5, 2, 3, 25, 0, 0, DateTimeKind.Utc), "Tang huyet ap nguyen phat", 2, 4, 12, "MR202605020032", 4, "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", 8, new DateTime(2026, 5, 2, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mach 82, nhip tho 18" },
                    { 35, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nghe phoi co ran am day hai ben day duoi.", new DateTime(2026, 5, 8, 6, 25, 0, 0, DateTimeKind.Utc), "Viem phoi", 5, 3, 15, "MR202605080035", 4, "Khang sinh, khi dung mui, huong dan theo doi sat nhiet do.", 11, new DateTime(2026, 5, 8, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%" },
                    { 36, "Dau nua dau ben trai, so anh sang, buon non", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", new DateTime(2026, 5, 10, 2, 25, 0, 0, DateTimeKind.Utc), "Dau nua dau", 6, 5, 16, "MR202605100036", 4, "Thuoc giam dau som khi khoi phat, ve sinh giac ngu va giam cafein.", 7, new DateTime(2026, 5, 10, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mach 76, than kinh khu tru am tinh" },
                    { 39, "Di ngoai 5 lan trong ngay, bung quai va met", "Co an hang rong truoc ngay khoi phat trieu chung.", new DateTime(2026, 5, 16, 5, 25, 0, 0, DateTimeKind.Utc), "Viem da day ruot cap", 9, 3, 19, "MR202605160039", 4, "Bu dien giai, an mem, theo doi neu con sot hoac tieu mau.", 10, new DateTime(2026, 5, 16, 5, 0, 0, 0, DateTimeKind.Utc), "Mach 92, HA 110/70, dau hieu mat nuoc nhe" },
                    { 42, "Nhuc dau vung gay, huyet ap buoi sang tang", "Benh nhan thua nhan co luc quen thuoc khi di cong tac.", new DateTime(2026, 5, 22, 3, 25, 0, 0, DateTimeKind.Utc), "Tang huyet ap nguyen phat", 2, 4, 2, "MR202605220042", 2, "Dieu chinh thuoc, huong dan ghi nhat ky huyet ap tai nha.", 8, new DateTime(2026, 5, 22, 3, 0, 0, 0, DateTimeKind.Utc), "HA 154/94, mach 82, nhip tho 18" },
                    { 45, "Tre sot 2 ngay, ho dom vang, tho nhanh khi ngu", "Nghe phoi co ran am day hai ben day duoi.", new DateTime(2026, 5, 28, 6, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 3, 5, "MR202605280045", 2, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 11, new DateTime(2026, 5, 28, 6, 0, 0, 0, DateTimeKind.Utc), "Nhiet 38.6C, mach 110, nhip tho 26, SpO2 95%" },
                    { 46, "Dau nua dau ben trai, so anh sang, buon non", "Con dau khởi phat sau 2 dem ngu muon lien tiep.", new DateTime(2026, 5, 30, 2, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 5, 6, "MR202605300046", 2, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 7, new DateTime(2026, 5, 30, 2, 0, 0, 0, DateTimeKind.Utc), "HA 122/78, mach 76, than kinh khu tru am tinh" },
                    { 49, "Di ngoai 5 lan trong ngay, bung quai va met", "Co an hang rong truoc ngay khoi phat trieu chung.", new DateTime(2026, 6, 5, 5, 25, 0, 0, DateTimeKind.Utc), "Dang theo doi va cho them can lam sang", null, 3, 9, "MR202606050049", 1, "Hoan tat xet nghiem co ban, theo doi trieu chung trong 24-48 gio.", 10, new DateTime(2026, 6, 5, 5, 0, 0, 0, DateTimeKind.Utc), "Mach 92, HA 110/70, dau hieu mat nuoc nhe" }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "CreatedAt", "DoctorId", "Notes", "PrescriptionCode", "RecordId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 3, 13, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giai thich ky cach dung thuoc va tac dung phu can theo doi.", "RX20260313002", 4 },
                    { 4, new DateTime(2026, 3, 15, 2, 0, 0, 0, DateTimeKind.Utc), 2, "Giai thich ky cach dung thuoc va tac dung phu can theo doi.", "RX20260315004", 8 },
                    { 6, new DateTime(2026, 3, 17, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giai thich ky cach dung thuoc va tac dung phu can theo doi.", "RX20260317006", 10 },
                    { 8, new DateTime(2026, 3, 19, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giai thich ky cach dung thuoc va tac dung phu can theo doi.", "RX20260319008", 14 },
                    { 9, new DateTime(2026, 3, 20, 2, 0, 0, 0, DateTimeKind.Utc), 2, "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.", "RX20260320009", 18 },
                    { 10, new DateTime(2026, 3, 21, 2, 0, 0, 0, DateTimeKind.Utc), 1, "Giai thich ky cach dung thuoc va tac dung phu can theo doi.", "RX20260321010", 20 }
                });

            migrationBuilder.InsertData(
                table: "RecordSymptoms",
                columns: new[] { "Id", "AddedAt", "Note", "RecordId", "SymptomId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 3, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 1, 1 },
                    { 2, new DateTime(2026, 3, 1, 3, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 1, 2 },
                    { 5, new DateTime(2026, 3, 1, 5, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 3, 6 },
                    { 6, new DateTime(2026, 3, 1, 5, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 3, 12 },
                    { 7, new DateTime(2026, 3, 1, 6, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 4, 7 },
                    { 8, new DateTime(2026, 3, 1, 6, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 4, 8 },
                    { 13, new DateTime(2026, 3, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 7, 11 },
                    { 14, new DateTime(2026, 3, 1, 9, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 7, 12 },
                    { 15, new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 8, 10 },
                    { 16, new DateTime(2026, 3, 1, 10, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 8, 6 },
                    { 19, new DateTime(2026, 3, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 10, 7 },
                    { 20, new DateTime(2026, 3, 1, 12, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 10, 8 },
                    { 21, new DateTime(2026, 3, 1, 13, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 11, 1 },
                    { 22, new DateTime(2026, 3, 1, 13, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 11, 2 },
                    { 25, new DateTime(2026, 3, 1, 15, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 13, 6 },
                    { 26, new DateTime(2026, 3, 1, 15, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 13, 12 },
                    { 27, new DateTime(2026, 3, 1, 16, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 14, 7 },
                    { 28, new DateTime(2026, 3, 1, 16, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 14, 8 },
                    { 33, new DateTime(2026, 3, 1, 19, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 17, 11 },
                    { 34, new DateTime(2026, 3, 1, 19, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 17, 12 },
                    { 35, new DateTime(2026, 3, 1, 20, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 18, 10 },
                    { 36, new DateTime(2026, 3, 1, 20, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 18, 6 },
                    { 39, new DateTime(2026, 3, 1, 22, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 20, 7 },
                    { 40, new DateTime(2026, 3, 1, 22, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 20, 8 },
                    { 41, new DateTime(2026, 3, 1, 23, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 21, 1 },
                    { 42, new DateTime(2026, 3, 1, 23, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 21, 2 },
                    { 45, new DateTime(2026, 3, 2, 1, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 23, 6 },
                    { 46, new DateTime(2026, 3, 2, 1, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 23, 12 },
                    { 47, new DateTime(2026, 3, 2, 2, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 24, 7 },
                    { 48, new DateTime(2026, 3, 2, 2, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 24, 8 },
                    { 53, new DateTime(2026, 3, 2, 5, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 27, 11 },
                    { 54, new DateTime(2026, 3, 2, 5, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 27, 12 },
                    { 55, new DateTime(2026, 3, 2, 6, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 28, 10 },
                    { 56, new DateTime(2026, 3, 2, 6, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 28, 6 },
                    { 59, new DateTime(2026, 3, 2, 8, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 30, 7 },
                    { 60, new DateTime(2026, 3, 2, 8, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 30, 8 },
                    { 61, new DateTime(2026, 3, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 31, 1 },
                    { 62, new DateTime(2026, 3, 2, 9, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 31, 2 },
                    { 65, new DateTime(2026, 3, 2, 11, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 33, 6 },
                    { 66, new DateTime(2026, 3, 2, 11, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 33, 12 },
                    { 67, new DateTime(2026, 3, 2, 12, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 34, 7 },
                    { 68, new DateTime(2026, 3, 2, 12, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 34, 8 },
                    { 73, new DateTime(2026, 3, 2, 15, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 37, 11 },
                    { 74, new DateTime(2026, 3, 2, 15, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 37, 12 },
                    { 75, new DateTime(2026, 3, 2, 16, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 38, 10 },
                    { 76, new DateTime(2026, 3, 2, 16, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 38, 6 },
                    { 79, new DateTime(2026, 3, 2, 18, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 40, 7 },
                    { 80, new DateTime(2026, 3, 2, 18, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 40, 8 },
                    { 81, new DateTime(2026, 3, 2, 19, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 41, 1 },
                    { 82, new DateTime(2026, 3, 2, 19, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 41, 2 },
                    { 85, new DateTime(2026, 3, 2, 21, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 43, 6 },
                    { 86, new DateTime(2026, 3, 2, 21, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 43, 12 },
                    { 87, new DateTime(2026, 3, 2, 22, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 44, 7 },
                    { 88, new DateTime(2026, 3, 2, 22, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 44, 8 },
                    { 93, new DateTime(2026, 3, 3, 1, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 47, 11 },
                    { 94, new DateTime(2026, 3, 3, 1, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 47, 12 },
                    { 95, new DateTime(2026, 3, 3, 2, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 48, 10 },
                    { 96, new DateTime(2026, 3, 3, 2, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 48, 6 },
                    { 99, new DateTime(2026, 3, 3, 4, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 50, 7 },
                    { 100, new DateTime(2026, 3, 3, 4, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 50, 8 }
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
                    { 2, new DateTime(2026, 3, 11, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 2, "Tang huyet ap chua kiem soat on dinh, uu tien dieu chinh thuoc va nhat ky HA." },
                    { 5, new DateTime(2026, 3, 14, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 5, "Viem phoi cong dong muc do nhe den vua." },
                    { 6, new DateTime(2026, 3, 15, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05", 6, "Migraine khong aura, co yeu to thieu ngu kich phat." },
                    { 9, new DateTime(2026, 3, 18, 1, 0, 0, 0, DateTimeKind.Utc), "EMR-AI-2026.05-r2", 9, "Dai thao duong type 2 kiem soat chua tot, can danh gia HbA1c." },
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
                    { 1, new DateTime(2026, 3, 12, 2, 0, 0, 0, DateTimeKind.Utc), 4, "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.", "RX20260312001", 2 },
                    { 3, new DateTime(2026, 3, 14, 2, 0, 0, 0, DateTimeKind.Utc), 3, "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.", "RX20260314003", 5 },
                    { 5, new DateTime(2026, 3, 16, 2, 0, 0, 0, DateTimeKind.Utc), 3, "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.", "RX20260316005", 9 },
                    { 7, new DateTime(2026, 3, 18, 2, 0, 0, 0, DateTimeKind.Utc), 4, "Dan benh nhan dung du lieu trinh, quay lai neu sot cao hon hoac khong giam sau 48h.", "RX20260318007", 12 }
                });

            migrationBuilder.InsertData(
                table: "RecordSymptoms",
                columns: new[] { "Id", "AddedAt", "Note", "RecordId", "SymptomId" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 3, 1, 4, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 2, 5 },
                    { 4, new DateTime(2026, 3, 1, 4, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 2, 6 },
                    { 9, new DateTime(2026, 3, 1, 7, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 5, 1 },
                    { 10, new DateTime(2026, 3, 1, 7, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 5, 3 },
                    { 11, new DateTime(2026, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 6, 5 },
                    { 12, new DateTime(2026, 3, 1, 8, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 6, 8 },
                    { 17, new DateTime(2026, 3, 1, 11, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 9, 7 },
                    { 18, new DateTime(2026, 3, 1, 11, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 9, 9 },
                    { 23, new DateTime(2026, 3, 1, 14, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 12, 5 },
                    { 24, new DateTime(2026, 3, 1, 14, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 12, 6 },
                    { 29, new DateTime(2026, 3, 1, 17, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 15, 1 },
                    { 30, new DateTime(2026, 3, 1, 17, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 15, 3 },
                    { 31, new DateTime(2026, 3, 1, 18, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 16, 5 },
                    { 32, new DateTime(2026, 3, 1, 18, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 16, 8 },
                    { 37, new DateTime(2026, 3, 1, 21, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 19, 7 },
                    { 38, new DateTime(2026, 3, 1, 21, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 19, 9 },
                    { 43, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 22, 5 },
                    { 44, new DateTime(2026, 3, 2, 0, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 22, 6 },
                    { 49, new DateTime(2026, 3, 2, 3, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 25, 1 },
                    { 50, new DateTime(2026, 3, 2, 3, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 25, 3 },
                    { 51, new DateTime(2026, 3, 2, 4, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 26, 5 },
                    { 52, new DateTime(2026, 3, 2, 4, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 26, 8 },
                    { 57, new DateTime(2026, 3, 2, 7, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 29, 7 },
                    { 58, new DateTime(2026, 3, 2, 7, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 29, 9 },
                    { 63, new DateTime(2026, 3, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 32, 5 },
                    { 64, new DateTime(2026, 3, 2, 10, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 32, 6 },
                    { 69, new DateTime(2026, 3, 2, 13, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 35, 1 },
                    { 70, new DateTime(2026, 3, 2, 13, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 35, 3 },
                    { 71, new DateTime(2026, 3, 2, 14, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 36, 5 },
                    { 72, new DateTime(2026, 3, 2, 14, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 36, 8 },
                    { 77, new DateTime(2026, 3, 2, 17, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 39, 7 },
                    { 78, new DateTime(2026, 3, 2, 17, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 39, 9 },
                    { 83, new DateTime(2026, 3, 2, 20, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 42, 5 },
                    { 84, new DateTime(2026, 3, 2, 20, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 42, 6 },
                    { 89, new DateTime(2026, 3, 2, 23, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 45, 1 },
                    { 90, new DateTime(2026, 3, 2, 23, 8, 0, 0, DateTimeKind.Utc), "Benh nhan da tu dung thuoc tai nha nhung khong giam nhieu.", 45, 3 },
                    { 91, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Khoi phat 2-3 ngay truoc khi vao kham.", 46, 5 },
                    { 92, new DateTime(2026, 3, 3, 0, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 46, 8 },
                    { 97, new DateTime(2026, 3, 3, 3, 0, 0, 0, DateTimeKind.Utc), "Trieu chung tang ro ve chieu toi.", 49, 7 },
                    { 98, new DateTime(2026, 3, 3, 3, 8, 0, 0, DateTimeKind.Utc), "Muc do trung binh, anh huong sinh hoat hang ngay.", 49, 9 }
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
                value: "Khoa Tim mach can thiep");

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
