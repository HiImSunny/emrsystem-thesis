-- ============================================================
-- EMR System - Seed Data for Dashboard (June 29 - July 2, 2026)
-- ============================================================
SET NOCOUNT ON;
GO

-- =============================================
-- 1. PATIENTS: 80 new (IDs 21-100)
-- =============================================
PRINT '==> 1. Them benh nhan...';

DECLARE @i INT = 1;
WHILE @i <= 80
BEGIN
    DECLARE @firstName NVARCHAR(50) = CASE (@i % 40)
        WHEN 1 THEN N'Nguyen Van' WHEN 2 THEN N'Nguyen Thi' WHEN 3 THEN N'Tran Van'
        WHEN 4 THEN N'Tran Thi' WHEN 5 THEN N'Le Van' WHEN 6 THEN N'Le Thi'
        WHEN 7 THEN N'Pham Van' WHEN 8 THEN N'Pham Thi' WHEN 9 THEN N'Hoang Van'
        WHEN 10 THEN N'Hoang Thi' WHEN 11 THEN N'Vo Van' WHEN 12 THEN N'Vo Thi'
        WHEN 13 THEN N'Dang Van' WHEN 14 THEN N'Dang Thi' WHEN 15 THEN N'Bui Van'
        WHEN 16 THEN N'Bui Thi' WHEN 17 THEN N'Do Van' WHEN 18 THEN N'Do Thi'
        WHEN 19 THEN N'Duong Van' WHEN 20 THEN N'Duong Thi' WHEN 21 THEN N'Phan Van'
        WHEN 22 THEN N'Phan Thi' WHEN 23 THEN N'Dinh Van' WHEN 24 THEN N'Dinh Thi'
        WHEN 25 THEN N'Trinh Van' WHEN 26 THEN N'Trinh Thi' WHEN 27 THEN N'Vu Van'
        WHEN 28 THEN N'Vu Thi' WHEN 29 THEN N'Luu Van' WHEN 30 THEN N'Luu Thi'
        WHEN 31 THEN N'Trieu Van' WHEN 32 THEN N'Trieu Thi' WHEN 33 THEN N'Dao Van'
        WHEN 34 THEN N'Dao Thi' WHEN 35 THEN N'Dong Van' WHEN 36 THEN N'Dong Thi'
        WHEN 37 THEN N'Ha Van' WHEN 38 THEN N'Ha Thi' WHEN 39 THEN N'Ly Van'
        ELSE N'Ly Thi'
    END;
    DECLARE @lastName NVARCHAR(50) = CASE (@i % 40)
        WHEN 1 THEN N'Anh' WHEN 2 THEN N'Binh' WHEN 3 THEN N'Chau' WHEN 4 THEN N'Dung'
        WHEN 5 THEN N'Duong' WHEN 6 THEN N'Giang' WHEN 7 THEN N'Hai' WHEN 8 THEN N'Han'
        WHEN 9 THEN N'Hieu' WHEN 10 THEN N'Hoa' WHEN 11 THEN N'Hung' WHEN 12 THEN N'Huong'
        WHEN 13 THEN N'Khoa' WHEN 14 THEN N'Lam' WHEN 15 THEN N'Linh' WHEN 16 THEN N'Mai'
        WHEN 17 THEN N'Minh' WHEN 18 THEN N'My' WHEN 19 THEN N'Nam' WHEN 20 THEN N'Ngoc'
        WHEN 21 THEN N'Oanh' WHEN 22 THEN N'Phuc' WHEN 23 THEN N'Quan' WHEN 24 THEN N'Quynh'
        WHEN 25 THEN N'Sang' WHEN 26 THEN N'Son' WHEN 27 THEN N'Tam' WHEN 28 THEN N'Thanh'
        WHEN 29 THEN N'Thao' WHEN 30 THEN N'Thien' WHEN 31 THEN N'Thinh' WHEN 32 THEN N'Thu'
        WHEN 33 THEN N'Thuy' WHEN 34 THEN N'Tien' WHEN 35 THEN N'Trang' WHEN 36 THEN N'Tuan'
        WHEN 37 THEN N'Tung' WHEN 38 THEN N'Tuong' WHEN 39 THEN N'Vy'
        ELSE N'Yen'
    END;
    DECLARE @fullName NVARCHAR(100) = @firstName + N' ' + @lastName;
    DECLARE @gender NVARCHAR(10) = CASE WHEN @i % 2 = 1 THEN N'Nam' ELSE N'Nu' END;
    DECLARE @age INT = (@i * 7 + 19) % 55 + 18;
    DECLARE @birthYear INT = 2026 - @age;
    DECLARE @birthMonth INT = (@i * 3) % 12 + 1;
    DECLARE @birthDay INT = (@i * 5) % 28 + 1;
    DECLARE @streetIdx INT = (@i - 1) % 26 + 1;
    DECLARE @street NVARCHAR(100) = CASE @streetIdx
        WHEN 1 THEN N'Le Loi, Quan 1' WHEN 2 THEN N'Nguyen Hue, Quan 1'
        WHEN 3 THEN N'Dong Khoi, Quan 1' WHEN 4 THEN N'Hai Ba Trung, Quan 1'
        WHEN 5 THEN N'Pasteur, Quan 3' WHEN 6 THEN N'Vo Van Tan, Quan 3'
        WHEN 7 THEN N'Cach Mang Thang 8, Quan 10' WHEN 8 THEN N'Ba Thang Hai, Quan 10'
        WHEN 9 THEN N'Nguyen Thi Minh Khai, Quan 3' WHEN 10 THEN N'Tran Quoc Toan, Quan 3'
        WHEN 11 THEN N'Ly Thuong Kiet, Quan 10' WHEN 12 THEN N'Su Van Hanh, Quan 5'
        WHEN 13 THEN N'Tran Hung Dao, Quan 5' WHEN 14 THEN N'Nguyen Van Cu, Quan 5'
        WHEN 15 THEN N'Pham Ngu Lao, Quan 1' WHEN 16 THEN N'Bui Thi Xuan, Quan 1'
        WHEN 17 THEN N'Nguyen Dinh Chieu, Quan 3' WHEN 18 THEN N'Nam Ky Khoi Nghia, Quan 3'
        WHEN 19 THEN N'Dien Bien Phu, Binh Thanh' WHEN 20 THEN N'Xo Viet Nghe Tinh, Binh Thanh'
        WHEN 21 THEN N'Phan Dang Luu, Binh Thanh' WHEN 22 THEN N'Nguyen Xi, Binh Thanh'
        WHEN 23 THEN N'Quang Trung, Go Vap' WHEN 24 THEN N'Phan Huy Ich, Go Vap'
        WHEN 25 THEN N'Nguyen Kiem, Phu Nhuan'
        ELSE N'Phan Dinh Phung, Phu Nhuan'
    END;
    DECLARE @houseNum INT = (@i * 13 + 7) % 300 + 1;
    DECLARE @address NVARCHAR(255) = CAST(@houseNum AS NVARCHAR) + N' ' + @street;
    DECLARE @dob DATE = DATEFROMPARTS(@birthYear, @birthMonth, @birthDay);
    DECLARE @patientCode VARCHAR(10) = 'BN2026' + RIGHT('0000' + CAST((@i + 20) AS VARCHAR), 4);
    DECLARE @allergy NVARCHAR(100) = CASE WHEN @i % 5 = 0 AND @i > 10 THEN
        CASE (@i % 10) WHEN 0 THEN N'Di ung penicillin' WHEN 1 THEN N'Di ung Paracetamol'
        WHEN 2 THEN N'Di ung phan hoa' WHEN 3 THEN N'Di ung bui nha'
        WHEN 4 THEN N'Di ung thuc an bien' WHEN 5 THEN N'Di ung latex'
        WHEN 6 THEN N'Di ung thuoc khang viem' WHEN 7 THEN N'Di ung my pham'
        ELSE N'Di ung long thu cung' END
        ELSE NULL END;
    DECLARE @history NVARCHAR(200) = CASE WHEN @i % 5 = 0 AND @i > 5 THEN
        CASE (@i % 10) WHEN 0 THEN N'Tang huyet ap da duoc chan doan 3 nam'
        WHEN 1 THEN N'Viem da day man tinh' WHEN 2 THEN N'Dai thao duong type 2'
        WHEN 3 THEN N'Suy tim nhe, dang dieu tri' WHEN 4 THEN N'Viem phe quan man'
        WHEN 5 THEN N'Thoai hoa cot song' WHEN 6 THEN N'Thieu mau thieu sat'
        WHEN 7 THEN N'Roi loan lipid mau' WHEN 8 THEN N'Gout, hay tai phat'
        ELSE N'Viem mui xoang man tinh' END
        ELSE NULL END;

    INSERT INTO Patients (PatientCode, FullName, DateOfBirth, Gender, Address, Allergies, MedicalHistory, IsActive, CreatedAt)
    VALUES (@patientCode, @fullName, @dob, @gender, @address, @allergy, @history, 1, DATEADD(DAY, -@i, '2026-06-29'));

    SET @i = @i + 1;
END;

PRINT '==> Done: 80 patients';
GO

-- =============================================
-- 2. APPOINTMENTS: 100 new (distributed across the next 4 days)
-- =============================================
PRINT '==> 2. Them lich hen...';

-- Day1 (Jun 29): 25 appointments
DECLARE @apptId INT = 21;
DECLARE @d INT = 0;
WHILE @d < 4
BEGIN
    DECLARE @baseDate DATE = DATEADD(DAY, @d, '2026-06-29');
    DECLARE @slot INT = 0;
    WHILE @slot < 25
    BEGIN
        DECLARE @hour INT = (@slot % 8) + 7;
        DECLARE @minute INT = (@slot / 8) * 30;
        DECLARE @apptDate DATETIME = DATEADD(MINUTE, @minute, DATEADD(HOUR, @hour, CAST(@baseDate AS DATETIME)));
        DECLARE @patientId INT = ((@apptId - 21) % 80) + 21;
        DECLARE @doctorId INT = ((@apptId - 21) % 10) + 1;
        IF @doctorId > 5 SET @doctorId = @doctorId - 5;
        DECLARE @statusId INT;
        IF @d < 2 SET @statusId = CASE WHEN (@slot % 10) < 3 THEN 1 WHEN (@slot % 10) < 8 THEN 2 ELSE 1 END;
        ELSE SET @statusId = CASE WHEN (@slot % 10) < 4 THEN 1 WHEN (@slot % 10) < 8 THEN 2 ELSE 1 END;

        DECLARE @reason NVARCHAR(200) = CASE (@slot % 20)
            WHEN 0 THEN N'Kham dinh ky' WHEN 1 THEN N'Sot, ho, kho tho'
            WHEN 2 THEN N'Dau bung, tieu chay' WHEN 3 THEN N'Dau dau, chong mat'
            WHEN 4 THEN N'Kham huyet ap' WHEN 5 THEN N'Tai kham da lieu'
            WHEN 6 THEN N'Dau khop' WHEN 7 THEN N'Kham tieu duong'
            WHEN 8 THEN N'Dau nguc, kho tho' WHEN 9 THEN N'Mat ngu, cang thang'
            WHEN 10 THEN N'Kham nhi' WHEN 11 THEN N'Dau hong, so mui'
            WHEN 12 THEN N'Kham tim mach' WHEN 13 THEN N'Dau da day'
            WHEN 14 THEN N'Dau lung' WHEN 15 THEN N'Kham phu khoa'
            WHEN 16 THEN N'Dau mat' WHEN 17 THEN N'Kham tieu hoa'
            WHEN 18 THEN N'Phat ban' ELSE N'Tai kham sau phau thuat'
        END;

        INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, StatusId, Reason, CreatedAt)
        VALUES (@patientId, @doctorId, @apptDate, @statusId, @reason, DATEADD(DAY, -3, @apptDate));

        SET @apptId = @apptId + 1;
        SET @slot = @slot + 1;
    END;
    SET @d = @d + 1;
END;

PRINT '==> Done: 100 appointments for 4 days';
GO

-- =============================================
-- 3. MEDICAL RECORDS: 100 new (60 for future 4 days + 40 for past trend)
-- =============================================
PRINT '==> 3. Them benh an...';

-- Future records (next 4 days)
DECLARE @recordId INT = 51;
DECLARE @r INT = 0;
WHILE @r < 60
BEGIN
    DECLARE @dayOffset INT = @r / 15;
    DECLARE @slotMr INT = @r % 15;
    DECLARE @baseDateMr DATE = DATEADD(DAY, @dayOffset, '2026-06-29');
    DECLARE @visitDate DATETIME = DATEADD(HOUR, 7 + @slotMr, CAST(@baseDateMr AS DATETIME));
    DECLARE @mrPatientId INT = (@r % 80) + 21;
    DECLARE @mrDoctorId INT = ((@r + 3) % 5) + 1;
    DECLARE @mrDiseaseId INT = ((@r + 7) % 10) + 1;
    DECLARE @mrUserId INT = (@r % 5) + 7;
    DECLARE @mrStatusId INT = CASE WHEN (@r % 5) < 4 THEN 3 ELSE 2 END;
    DECLARE @chief NVARCHAR(200) = CASE (@r % 30)
        WHEN 0 THEN N'Sot nhe, ho khan, dau hong 2 ngay' WHEN 1 THEN N'Dau bung vung thuong vi'
        WHEN 2 THEN N'Dau dau vung tran, chong mat' WHEN 3 THEN N'Huyet ap cao'
        WHEN 4 THEN N'Kho tho khi gang suc' WHEN 5 THEN N'Dau khop goi'
        WHEN 6 THEN N'Khat nhieu, tieu dem' WHEN 7 THEN N'Ngua da, phat ban'
        WHEN 8 THEN N'Dau nguc trai' WHEN 9 THEN N'Tieu rat, tieu nhieu lan'
        WHEN 10 THEN N'Ro loan tieu hoa' WHEN 11 THEN N'Sot cao, ho dom vang'
        WHEN 12 THEN N'Mat ngu, lo au' WHEN 13 THEN N'Dau lung duoi'
        WHEN 14 THEN N'So mui, ho dai dang' WHEN 15 THEN N'Phat ban do khap nguoi'
        WHEN 16 THEN N'Dau vai gay' WHEN 17 THEN N'Chan an, sut can'
        WHEN 18 THEN N'Phu chan, kho tho' WHEN 19 THEN N'Dau co, song lung'
        WHEN 20 THEN N'Kham dinh ky' WHEN 21 THEN N'Sot va dau khop'
        WHEN 22 THEN N'Mat ngui, nghet mui' WHEN 23 THEN N'Buon non, tieu chay'
        WHEN 24 THEN N'Dau tinh hoan' WHEN 25 THEN N'Ra huyet am dao'
        WHEN 26 THEN N'Kho nuot' WHEN 27 THEN N'O nong sau xuong uc'
        WHEN 28 THEN N'Mat thang bang' ELSE N'Ho ra mau'
    END;
    DECLARE @vitals NVARCHAR(100) = CASE (@r % 12)
        WHEN 0 THEN N'Nhiet 37.5C, Mach 84, HA 120/78, SpO2 98%'
        WHEN 1 THEN N'Nhiet 38.2C, Mach 92, HA 130/82, SpO2 96%'
        WHEN 2 THEN N'Nhiet 36.8C, Mach 76, HA 145/92, SpO2 99%'
        WHEN 3 THEN N'Nhiet 37.0C, Mach 80, HA 110/72, SpO2 98%'
        WHEN 4 THEN N'Nhiet 39.1C, Mach 104, HA 118/76, SpO2 94%'
        WHEN 5 THEN N'Nhiet 36.9C, Mach 72, HA 160/98, SpO2 99%'
        WHEN 6 THEN N'Nhiet 37.2C, Mach 88, HA 135/85, SpO2 97%'
        WHEN 7 THEN N'Nhiet 36.5C, Mach 70, HA 125/78, SpO2 99%'
        WHEN 8 THEN N'Nhiet 38.5C, Mach 96, HA 115/72, SpO2 95%'
        WHEN 9 THEN N'Nhiet 36.7C, Mach 78, HA 142/90, SpO2 98%'
        WHEN 10 THEN N'Nhiet 37.8C, Mach 86, HA 128/80, SpO2 97%'
        ELSE N'Nhiet 36.6C, Mach 74, HA 118/74, SpO2 100%'
    END;
    DECLARE @clinicalNote NVARCHAR(500) = CASE (@r % 20)
        WHEN 0 THEN N'Hong sung do, amidan do nhe. Nghe phoi trong.'
        WHEN 1 THEN N'Bung am, khong co, khong phan ung.'
        WHEN 2 THEN N'Than kinh khu tru binh thuong.'
        WHEN 3 THEN N'Thua an man, it van dong. BMI 27.'
        WHEN 4 THEN N'Nghe phoi co ran am 2 day.'
        WHEN 5 THEN N'Khop goi co tieng lang ngat khi gap duoi.'
        WHEN 6 THEN N'Duong huyet mao mach 9.8 mmol/L.'
        WHEN 7 THEN N'Vung co, nep gap co hong ban, da kho.'
        WHEN 8 THEN N'ECG: ST cham nhe. Men tim binh thuong.'
        WHEN 9 THEN N'Nuoc tieu duc, bact test duong tinh.'
        WHEN 10 THEN N'Dai tien ngay 3-4 lan, phan long.'
        WHEN 11 THEN N'X-quang: dam mo thuy duoi phoi phai.'
        WHEN 12 THEN N'Lo au, hoang so, tay chan run nhe.'
        WHEN 13 THEN N'Dau cot song thang lung, te chan.'
        WHEN 14 THEN N'Ni mac mui sung do, dich mui duc.'
        WHEN 15 THEN N'Sang ban hong ban den 3-5mm.'
        WHEN 16 THEN N'Co co vung co vai cung.'
        WHEN 17 THEN N'Can nang giam 3kg trong 2 thang.'
        WHEN 18 THEN N'Phu nhieu 2 chi duoi.'
        ELSE N'Hach co kich thuoc 1-2cm, di dong.'
    END;
    DECLARE @diagnosis NVARCHAR(200) = CASE (@r % 20)
        WHEN 0 THEN N'Viem hong cap' WHEN 1 THEN N'Viem da day'
        WHEN 2 THEN N'Dau dau cang co' WHEN 3 THEN N'Tang huyet ap'
        WHEN 4 THEN N'Viem phe quan' WHEN 5 THEN N'Thoai hoa khop goi'
        WHEN 6 THEN N'Dai thao duong type 2' WHEN 7 THEN N'Viem da co dia'
        WHEN 8 THEN N'Thieu mau co tim' WHEN 9 THEN N'Nhiem trung tiet nieu'
        WHEN 10 THEN N'Hoi chung ruot kich thich' WHEN 11 THEN N'Viem phoi'
        WHEN 12 THEN N'Roi loan lo au' WHEN 13 THEN N'Thoai hoa cot song'
        WHEN 14 THEN N'Viem mui xoang' WHEN 15 THEN N'Nhiem virus'
        WHEN 16 THEN N'Dai co' WHEN 17 THEN N'Roi loan tieu hoa'
        WHEN 18 THEN N'Suy tim sung huyet' ELSE N'Benh ly hach co'
    END;
    DECLARE @treatment NVARCHAR(500) = CASE (@r % 20)
        WHEN 0 THEN N'Khang sinh, ha sot, nghi ngoi, uong nhieu nuoc am.'
        WHEN 1 THEN N'Thuoc bao ve da day, che do an chia nho bua.'
        WHEN 2 THEN N'Thuoc giam dau, vat ly tri lieu co vai gay.'
        WHEN 3 THEN N'Dieu chinh thuoc ha ap, an nhat, giam muoi.'
        WHEN 4 THEN N'Khang sinh, khi dung, theo doi SpO2.'
        WHEN 5 THEN N'Thuoc giam dau, tap co dui, giam di lai nhieu.'
        WHEN 6 THEN N'Thuoc ha duong huyet, huong dan che do an.'
        WHEN 7 THEN N'Thuoc boi da, duong am da.'
        WHEN 8 THEN N'Thong tim, theo doi ECG.'
        WHEN 9 THEN N'Khang sinh du lieu trinh, tang uong nuoc.'
        WHEN 10 THEN N'Thuoc dieu hoa nhu dong ruot.'
        WHEN 11 THEN N'Nhap vien truyen khang sinh.'
        WHEN 12 THEN N'Thuoc an than nhe, tam ly tri lieu.'
        WHEN 13 THEN N'Vat ly tri lieu, tap binh thuong hoa.'
        WHEN 14 THEN N'Xit mui, thuoc khang histamin.'
        WHEN 15 THEN N'Khang histamin, duong am da.'
        WHEN 16 THEN N'Thuoc gian co, vat ly tri lieu.'
        WHEN 17 THEN N'Xet nghiem bot chuan, bo sung Vitamin.'
        WHEN 18 THEN N'Loi tieu, an nhat, theo doi can nang.'
        ELSE N'Sinh thiet hach, xet nghiem mau.'
    END;

    INSERT INTO MedicalRecords (
        RecordCode, PatientId, DoctorId, UserId, VisitDate, ChiefComplaint,
        VitalSigns, ClinicalNotes, DiseaseId, DiagnosisText, TreatmentPlan, StatusId, CreatedAt
    ) VALUES (
        'MR' + CONVERT(VARCHAR(8), @visitDate, 112) + RIGHT('0000' + CAST(@recordId AS VARCHAR), 4),
        @mrPatientId, @mrDoctorId, @mrUserId, @visitDate,
        @chief, @vitals, @clinicalNote,
        CASE WHEN @mrStatusId = 3 THEN @mrDiseaseId ELSE NULL END,
        CASE WHEN @mrStatusId = 3 THEN @diagnosis ELSE N'Dang cho ket qua xet nghiem' END,
        @treatment, @mrStatusId, DATEADD(DAY, -1, @visitDate)
    );
    SET @recordId = @recordId + 1;
    SET @r = @r + 1;
END;

-- Past records (for trend data)
DECLARE @pr INT = 0;
WHILE @pr < 40
BEGIN
    DECLARE @pastDaysOffset INT = (@pr + 1) * 2;
    DECLARE @pastVisitDate DATETIME = DATEADD(HOUR, 8 + (@pr % 8), CAST(DATEADD(DAY, -@pastDaysOffset, '2026-06-29') AS DATETIME));
    DECLARE @prPatientId INT = ((@pr + 30) % 80) + 21;
    DECLARE @prDoctorId INT = ((@pr + 1) % 5) + 1;
    DECLARE @prDiseaseId INT = ((@pr + 5) % 10) + 1;
    DECLARE @prStatusId INT = CASE WHEN (@pr % 8) < 6 THEN 3 WHEN (@pr % 8) < 7 THEN 4 ELSE 1 END;

    INSERT INTO MedicalRecords (
        RecordCode, PatientId, DoctorId, UserId, VisitDate, ChiefComplaint,
        VitalSigns, ClinicalNotes, DiseaseId, DiagnosisText, TreatmentPlan, StatusId, CreatedAt
    ) VALUES (
        'MR' + CONVERT(VARCHAR(8), @pastVisitDate, 112) + RIGHT('0000' + CAST(@recordId AS VARCHAR), 4),
        @prPatientId, @prDoctorId, (@pr % 5) + 7, @pastVisitDate,
        CASE (@pr % 10) WHEN 0 THEN N'Sot, ho' WHEN 1 THEN N'Dau bung' WHEN 2 THEN N'Dau dau'
            WHEN 3 THEN N'Kho tho' WHEN 4 THEN N'Dau nguc' WHEN 5 THEN N'Mat ngu'
            WHEN 6 THEN N'Chan an' WHEN 7 THEN N'Phat ban' WHEN 8 THEN N'Dau khop'
            ELSE N'Kham dinh ky' END,
        CASE (@pr % 6) WHEN 0 THEN N'Nhiet 37.0C, Mach 80, HA 120/80, SpO2 98%'
            WHEN 1 THEN N'Nhiet 38.0C, Mach 90, HA 130/85, SpO2 96%'
            WHEN 2 THEN N'Nhiet 36.8C, Mach 75, HA 140/90, SpO2 99%'
            WHEN 3 THEN N'Nhiet 37.5C, Mach 85, HA 125/78, SpO2 97%'
            WHEN 4 THEN N'Nhiet 36.5C, Mach 72, HA 115/75, SpO2 100%'
            ELSE N'Nhiet 39.0C, Mach 100, HA 110/70, SpO2 94%' END,
        N'Kham lam sang, benh nhan tinh. Theo doi them.',
        CASE WHEN @prStatusId = 3 THEN @prDiseaseId ELSE NULL END,
        CASE WHEN @prStatusId = 3 THEN CASE (@prDiseaseId)
            WHEN 1 THEN N'Viem hong' WHEN 2 THEN N'Tang HA'
            WHEN 3 THEN N'Tieu duong' WHEN 4 THEN N'Viem da day'
            WHEN 5 THEN N'Viem phoi' WHEN 6 THEN N'Dau nua dau'
            WHEN 7 THEN N'Viem da' WHEN 8 THEN N'Thoai hoa khop'
            WHEN 9 THEN N'Viem ruot' ELSE N'Nhiem trung tiet nieu' END
            ELSE N'Dang theo doi' END,
        CASE (@prDiseaseId) WHEN 1 THEN N'Khang sinh, nghi ngoi'
            WHEN 2 THEN N'Dieu chinh thuoc ha ap' WHEN 3 THEN N'Kiem soat duong huyet'
            WHEN 4 THEN N'Thuoc bao ve da day' WHEN 5 THEN N'Khang sinh, ho hap'
            WHEN 6 THEN N'Thuoc giam dau' WHEN 7 THEN N'Duong am da'
            WHEN 8 THEN N'Giam dau, vat ly tri lieu' WHEN 9 THEN N'Bu dien giai'
            ELSE N'Khang sinh, tang nuoc uong' END,
        @prStatusId, DATEADD(DAY, -1, @pastVisitDate)
    );
    SET @recordId = @recordId + 1;
    SET @pr = @pr + 1;
END;

PRINT '==> Done: 100 medical records';
GO

-- =============================================
-- 4. RECORD SYMPTOMS: 180 entries
-- =============================================
PRINT '==> 4. Them trieu chung...';

DECLARE @rsId INT = 101;
DECLARE @rsIdx INT = 0;
WHILE @rsIdx < 180
BEGIN
    DECLARE @rsRecordId INT = 51 + (@rsIdx / 2);
    DECLARE @symptomId INT = ((@rsRecordId * 3 + @rsIdx) % 25) + 1;
    DECLARE @rsNote NVARCHAR(255) = CASE (@rsIdx % 3)
        WHEN 0 THEN N'Khoi phat 2-3 ngay truoc khi vao kham.'
        WHEN 1 THEN N'Tang ro ve chieu toi, anh huong giac ngu.'
        ELSE N'Da dung thuoc tai nha nhung khong giam.'
    END;

    INSERT INTO RecordSymptoms (RecordId, SymptomId, Note, AddedAt)
    VALUES (@rsRecordId, @symptomId, @rsNote, GETUTCDATE());

    SET @rsId = @rsId + 1;
    SET @rsIdx = @rsIdx + 1;
END;

PRINT '==> Done: 180 record symptoms';
GO

-- =============================================
-- 5. PRESCRIPTIONS + DETAILS
-- =============================================
PRINT '==> 5. Them don thuoc...';

DECLARE @prxIdx INT = 0;
WHILE @prxIdx < 40
BEGIN
    DECLARE @prxId INT = 11 + @prxIdx;
    DECLARE @prxRecordId INT = 51 + (@prxIdx * 2) + 1;
    DECLARE @prxDoctorId INT = ((@prxIdx + 2) % 5) + 1;
    DECLARE @prxNotes NVARCHAR(500) = CASE WHEN @prxIdx % 2 = 0
        THEN N'Dung thuoc dung lieu trinh, tai kham sau 7 ngay.'
        ELSE N'Huong dan benh nhan cach dung va tac dung phu.' END;

    INSERT INTO Prescriptions (PrescriptionCode, RecordId, DoctorId, Notes, CreatedAt)
    VALUES (
        'RX' + CONVERT(VARCHAR(8), GETUTCDATE(), 112) + RIGHT('000' + CAST(@prxId AS VARCHAR), 3),
        @prxRecordId, @prxDoctorId, @prxNotes, GETUTCDATE()
    );

    DECLARE @med1 INT = ((@prxIdx * 3) % 50) + 1;
    DECLARE @med2 INT = ((@prxIdx * 7 + 5) % 50) + 1;
    DECLARE @detId INT = 21 + (@prxIdx * 2);

    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES ((10 + @prxIdx + 1), @med1, N'1 vien', N'Sang - Toi', N'7', N'Uong sau an.');
    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES ((10 + @prxIdx + 1), @med2, N'1 vien', N'Toi', N'7', N'Uong truoc khi ngu.');

    SET @prxIdx = @prxIdx + 1;
END;

PRINT '==> Done: 40 prescriptions';
GO

-- =============================================
-- 6. AI SUGGESTIONS + FEEDBACKS
-- =============================================
PRINT '==> 6. Them goi y AI & phan hoi...';

DECLARE @sugIdx INT = 0;
WHILE @sugIdx < 38
BEGIN
    DECLARE @sugId INT = 13 + @sugIdx;
    DECLARE @sugRecordId INT = 51 + @sugIdx + 5;
    DECLARE @sugText NVARCHAR(500) = CASE (@sugIdx % 30)
        WHEN 0 THEN N'Nghi viem hong do virus.'
        WHEN 1 THEN N'Viem da day man, can noi soi.'
        WHEN 2 THEN N'Dau dau do cang co.'
        WHEN 3 THEN N'Tang huyet ap chua kiem soat.'
        WHEN 4 THEN N'Viem phe quan cap, khang sinh 5-7 ngay.'
        WHEN 5 THEN N'Thoai hoa khop, giam van dong.'
        WHEN 6 THEN N'Dai thao duong type 2, HbA1c cao.'
        WHEN 7 THEN N'Viem da co dia dot cap.'
        WHEN 8 THEN N'Dau nguc khong dien hinh.'
        WHEN 9 THEN N'Nhiem khuan tiet nieu chua bien chung.'
        WHEN 10 THEN N'Roi loan ruot kich thich.'
        WHEN 11 THEN N'Viem phoi cong dong, can nhap vien.'
        WHEN 12 THEN N'Roi loan lo au, can tam van.'
        WHEN 13 THEN N'Thoai hoa cot song, can MRI.'
        WHEN 14 THEN N'Viem mui xoang man.'
        WHEN 15 THEN N'Nhiem virus, dieu tri trieu chung.'
        WHEN 16 THEN N'Dai co co nhe.'
        WHEN 17 THEN N'Sut can bat thuong, xet nghiem tuyen giap.'
        WHEN 18 THEN N'Suy tim, loi tieu, che do an nhat.'
        WHEN 19 THEN N'Ha chol, nghien ngo lympho.'
        WHEN 20 THEN N'Hen phe quan trung binh.'
        WHEN 21 THEN N'Gout, kiem soat acid uric.'
        WHEN 22 THEN N'Thieu mau thieu sat.'
        WHEN 23 THEN N'Viem tuy cap.'
        WHEN 24 THEN N'Nhiem giun san.'
        WHEN 25 THEN N'Parkinson, theo dan bac si.'
        WHEN 26 THEN N'Rung nhi, kiem soat nhi.'
        WHEN 27 THEN N'Lupus ban do, kiem soat dinh ky.'
        WHEN 28 THEN N'Basedow, dieu tri noi tiet.'
        ELSE N'Thoat vi dia dem, can phau thuat.'
    END;

    INSERT INTO AISuggestions (RecordId, SuggestedDiagnosis, ModelVersion, CreatedAt)
    VALUES (@sugRecordId, @sugText, 'EMR-AI-2026.06', GETUTCDATE());

    -- Add feedback for most suggestions
    IF @sugIdx < 22
    BEGIN
        DECLARE @fbDoctorId INT = (@sugIdx % 10) + 1;
        IF @fbDoctorId > 5 SET @fbDoctorId = @fbDoctorId - 5;
        DECLARE @isAccepted BIT = CASE WHEN @sugIdx < 16 THEN 1 ELSE 0 END;
        DECLARE @fbDiseaseId INT = (@sugIdx % 10) + 1;

        INSERT INTO AIFeedbacks (SuggestionId, DoctorId, IsAccepted, ActualDiseaseId, Comment, FeedbackAt)
        VALUES (@sugId, @fbDoctorId, @isAccepted, @fbDiseaseId,
            CASE WHEN @isAccepted = 1 THEN N'AI phan tich hop ly, huu ich cho chan doan.'
            ELSE N'Can bo sung them yeu to lam sang.' END,
            GETUTCDATE());
    END;

    SET @sugIdx = @sugIdx + 1;
END;

PRINT '==> Done: 38 AI suggestions + 22 feedbacks';
GO

-- =============================================
-- 7. SYSTEM LOGS
-- =============================================
PRINT '==> 7. Them nhat ky he thong...';

DECLARE @logIdx INT = 0;
WHILE @logIdx < 60
BEGIN
    DECLARE @logTable NVARCHAR(100);
    DECLARE @logActionId INT = (@logIdx / 15) % 4 + 1;
    DECLARE @logUserId INT = (@logIdx % 5) + 7;
    DECLARE @logRecordId INT;
    DECLARE @logNewValue NVARCHAR(MAX);
    DECLARE @logIp VARCHAR(50);

    IF @logActionId = 1
    BEGIN
        SET @logTable = 'Users';
        SET @logRecordId = (@logIdx % 5) + 7;
        SET @logNewValue = '{"action":"login"}';
        SET @logIp = '192.168.1.' + CAST((@logIdx % 254 + 1) AS VARCHAR);
    END
    ELSE IF @logActionId = 2
    BEGIN
        SET @logTable = CASE (@logIdx % 4) WHEN 0 THEN 'Patients' WHEN 1 THEN 'Appointments'
            WHEN 2 THEN 'MedicalRecords' ELSE 'Prescriptions' END;
        SET @logRecordId = 20 + @logIdx;
        SET @logNewValue = '{"created":true,"id":' + CAST(@logRecordId AS VARCHAR) + '}';
        SET @logIp = '192.168.1.' + CAST((@logIdx % 254 + 1) AS VARCHAR);
    END
    ELSE IF @logActionId = 3
    BEGIN
        SET @logTable = 'MedicalRecords';
        SET @logRecordId = 51 + (@logIdx % 50);
        SET @logNewValue = '{"status":"UPDATED"}';
        SET @logIp = '10.10.2.' + CAST((@logIdx % 20 + 11) AS VARCHAR);
    END
    ELSE
    BEGIN
        SET @logTable = 'Appointments';
        SET @logRecordId = 21 + (@logIdx % 30);
        SET @logNewValue = '{"status":"CANCELLED"}';
        SET @logIp = '10.10.1.' + CAST((@logIdx % 30 + 21) AS VARCHAR);
    END;

    INSERT INTO SystemLogs (UserId, ActionId, TableName, RecordId, OldValue, NewValue, IpAddress, CreatedAt)
    VALUES (@logUserId, @logActionId, @logTable, @logRecordId, NULL, @logNewValue, @logIp, DATEADD(HOUR, -@logIdx, GETUTCDATE()));

    SET @logIdx = @logIdx + 1;
END;

PRINT '==> Done: 60 system logs';
GO

-- SUMMARY
PRINT '============================================';
PRINT 'HOAN THANH SEED DU LIEU!';
PRINT '============================================';

SELECT 'Patients' AS [Table], COUNT(*) AS Total FROM Patients
UNION ALL SELECT 'Appointments', COUNT(*) FROM Appointments
UNION ALL SELECT 'MedicalRecords', COUNT(*) FROM MedicalRecords
UNION ALL SELECT 'RecordSymptoms', COUNT(*) FROM RecordSymptoms
UNION ALL SELECT 'Prescriptions', COUNT(*) FROM Prescriptions
UNION ALL SELECT 'PrescriptionDetails', COUNT(*) FROM PrescriptionDetails
UNION ALL SELECT 'AISuggestions', COUNT(*) FROM AISuggestions
UNION ALL SELECT 'AIFeedbacks', COUNT(*) FROM AIFeedbacks
UNION ALL SELECT 'SystemLogs', COUNT(*) FROM SystemLogs
ORDER BY [Table];
GO
