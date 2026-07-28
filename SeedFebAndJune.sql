-- ============================================================
-- EMR System - Seed Data cho Thang 2 & 8/6 - 28/6/2026
-- ============================================================
SET NOCOUNT ON;
GO

-- =============================================
-- PHAN 1: DU LIEU THANG 2/2026
-- =============================================
PRINT '=== PHAN 1: Thang 2/2026 ===';
GO

-- 1A. BENH AN THANG 2 (15 records)
PRINT '==> 1A. Benh an thang 2...';

DECLARE @rid INT = 101, @i INT = 0;
WHILE @i < 15
BEGIN
    DECLARE @d INT = 3 + @i, @h INT = 7 + (@i % 8);
    DECLARE @v DATETIME = DATETIMEFROMPARTS(2026, 2, @d, @h, 0, 0, 0);
    DECLARE @pid INT = (@i % 20) + 1, @did INT = ((@i + 2) % 5) + 1, @uid INT = ((@i + 1) % 5) + 7;
    DECLARE @disId INT = ((@i + 3) % 10) + 1;
    DECLARE @c NVARCHAR(200) = CASE (@i % 10)
        WHEN 0 THEN N'Dau hong, ho, sot nhe 2 ngay' WHEN 1 THEN N'Dau bung vung thuong vi, o nong'
        WHEN 2 THEN N'Dau dau vung tran, hoa mat' WHEN 3 THEN N'Huyet ap cao, nhuc dau gay'
        WHEN 4 THEN N'Kho tho khi gap suc' WHEN 5 THEN N'Dau khop goi phai'
        WHEN 6 THEN N'Khat nhieu, tieu dem 3 lan' WHEN 7 THEN N'Phat ban do khap nguoi, ngua'
        WHEN 8 THEN N'Dau nguc trai, hoi hoang' ELSE N'Tieu rat, nuoc tieu duc' END;
    DECLARE @vt NVARCHAR(100) = CASE (@i % 6)
        WHEN 0 THEN N'Nhiet 37.6C, Mach 82, HA 125/78, SpO2 98%' WHEN 1 THEN N'Nhiet 36.9C, Mach 76, HA 118/72, SpO2 99%'
        WHEN 2 THEN N'Nhiet 38.1C, Mach 94, HA 148/92, SpO2 96%' WHEN 3 THEN N'Nhiet 37.0C, Mach 80, HA 135/85, SpO2 98%'
        WHEN 4 THEN N'Nhiet 36.5C, Mach 72, HA 110/70, SpO2 100%' ELSE N'Nhiet 37.8C, Mach 88, HA 128/80, SpO2 97%' END;
    DECLARE @note NVARCHAR(200) = CASE (@i % 8)
        WHEN 0 THEN N'Hong do nhe, amidan kich ung. Nghe phoi trong.' WHEN 1 THEN N'Bung am, khong phan ung. Hoi loet mieng nhe.'
        WHEN 2 THEN N'Than kinh khu tru binh thuong. Mat nghi ro rang.' WHEN 3 THEN N'BMI 28. Thua can. Huyet ap cao can theo doi.'
        WHEN 4 THEN N'Nghe phoi ran am 2 day. Can X-quang nguc.' WHEN 5 THEN N'Khop goi co tieng lang ngat. Gap duoi han che.'
        WHEN 6 THEN N'Duong huyet mao mach 10.2 mmol/L. HbA1c can do.' ELSE N'Da kho vung co, nep gap. Co mang hong ban.' END;

    INSERT INTO MedicalRecords (RecordCode, PatientId, DoctorId, UserId, VisitDate, ChiefComplaint, VitalSigns, ClinicalNotes, DiseaseId, DiagnosisText, TreatmentPlan, StatusId, CreatedAt)
    VALUES ('MR202602' + RIGHT('00' + CAST(@d AS VARCHAR), 2) + RIGHT('0000' + CAST(@rid AS VARCHAR), 4), @pid, @did, @uid, @v, @c, @vt, @note, @disId,
        CASE (@disId) WHEN 1 THEN N'Viem hong cap do virus' WHEN 2 THEN N'Viem da day' WHEN 3 THEN N'Dau dau cang co'
            WHEN 4 THEN N'Tang huyet ap nguyen phat' WHEN 5 THEN N'Viem phe quan cap' WHEN 6 THEN N'Thoai hoa khop goi'
            WHEN 7 THEN N'Dai thao duong type 2' WHEN 8 THEN N'Viem da co dia' WHEN 9 THEN N'Roi loan tieu hoa'
            ELSE N'Nhiem trung tiet nieu' END,
        CASE (@disId) WHEN 1 THEN N'Khang sinh, ha sot, nghi ngoi, uong nuoc am.' WHEN 2 THEN N'Thuoc bao ve da day, an chia nho bua.'
            WHEN 3 THEN N'Thuoc giam dau, vat ly tri lieu, nghi ngoi.' WHEN 4 THEN N'Thuoc ha ap, giam muoi, theo doi HA tai nha.'
            WHEN 5 THEN N'Khang sinh, long dom, theo doi SpO2.' WHEN 6 THEN N'Giam dau, vat ly tri lieu, giam di lai.'
            WHEN 7 THEN N'Thuoc ha duong huyet, che do an, kiem tra HbA1c.' WHEN 8 THEN N'Khang histamin, duong am da.'
            WHEN 9 THEN N'Che do an, thuoc dieu hoa, theo doi.' ELSE N'Khang sinh, tang uong nuoc, tai kham.' END,
        3, DATEADD(DAY, -1, @v));

    -- RecordSymptoms
    DECLARE @s1 INT = ((@rid * 2) % 25) + 1, @s2 INT = (((@rid * 3 + 7) % 25) + 1);
    IF @s2 = @s1 SET @s2 = (@s2 % 25) + 1;
    INSERT INTO RecordSymptoms (RecordId, SymptomId, Note, AddedAt) VALUES (@rid, @s1, N'Khoi phat 2-3 ngay truoc khi kham.', @v);
    INSERT INTO RecordSymptoms (RecordId, SymptomId, Note, AddedAt) VALUES (@rid, @s2, N'Trieu chung tang ve chieu toi.', DATEADD(MINUTE, 10, @v));

    SET @rid = @rid + 1; SET @i = @i + 1;
END;
PRINT 'Done: 15 benh an thang 2';
GO

-- 1B. LICH HEN THANG 2 (10 appointments)
PRINT '==> 1B. Lich hen thang 2...';

DECLARE @aid INT = 201, @ai INT = 0;
WHILE @ai < 10
BEGIN
    DECLARE @ad INT = 5 + @ai, @ah INT = 8 + (@ai % 8);
    DECLARE @adt DATETIME = DATETIMEFROMPARTS(2026, 2, @ad, @ah, 0, 0, 0);
    INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, StatusId, Reason, CreatedAt)
    VALUES ((@ai % 20) + 1, ((@ai + 1) % 5) + 1, @adt, CASE WHEN @ai < 5 THEN 3 ELSE 2 END,
        CASE (@ai % 8) WHEN 0 THEN N'Tai kham dinh ky' WHEN 1 THEN N'Sot, ho, kho tho'
            WHEN 2 THEN N'Dau bung, tieu chay' WHEN 3 THEN N'Kham huyet ap'
            WHEN 4 THEN N'Dau khop goi' WHEN 5 THEN N'Kham tieu duong'
            WHEN 6 THEN N'Dau nguc, kho tho' ELSE N'Phat ban, ngua da' END,
        DATEADD(DAY, -3, @adt));
    SET @aid = @aid + 1; SET @ai = @ai + 1;
END;
PRINT 'Done: 10 lich hen thang 2';
GO

-- 1C. DON THUOC THANG 2 (5 prescriptions)
PRINT '==> 1C. Don thuoc thang 2...';

DECLARE @pix INT = 0;
WHILE @pix < 5
BEGIN
    DECLARE @pId INT = 101 + @pix;
    INSERT INTO Prescriptions (PrescriptionCode, RecordId, DoctorId, Notes, CreatedAt)
    VALUES ('RX202602' + RIGHT('00' + CAST((5 + @pix) AS VARCHAR), 2) + '01', 101 + (@pix * 2), ((@pix + 2) % 5) + 1,
        N'Dung thuoc dung lieu trinh, tai kham sau 7 ngay.', DATETIMEFROMPARTS(2026, 2, 5 + @pix, 8, 0, 0, 0));
    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES (@pId, ((@pix * 3) % 50) + 1, N'1 vien', N'Sang - Toi', N'7', N'Uong sau an.');
    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES (@pId, ((@pix * 7 + 5) % 50) + 1, N'1 vien', N'Toi', N'7', N'Uong truoc khi di ngu.');
    SET @pix = @pix + 1;
END;
PRINT 'Done: 5 don thuoc thang 2';
GO

-- =============================================
-- PHAN 2: DU LIEU 8/6 - 28/6/2026
-- =============================================
PRINT '=== PHAN 2: 8/6 - 28/6/2026 ===';
GO

-- 2A. BENH AN (20 records, each ~1 ngay)
PRINT '==> 2A. Benh an 8/6 - 28/6...';

DECLARE @jrid INT = 116, @ji INT = 0;
WHILE @ji < 20
BEGIN
    DECLARE @jd INT = 8 + @ji, @jh INT = 7 + (@ji % 8);
    DECLARE @jv DATETIME = DATETIMEFROMPARTS(2026, 6, @jd, @jh, 0, 0, 0);
    DECLARE @jpid INT = ((@ji + 5) % 20) + 1, @jdid INT = ((@ji + 3) % 5) + 1, @juid INT = ((@ji + 2) % 5) + 7;
    DECLARE @jdisId INT = ((@ji + 5) % 10) + 1, @jst INT = CASE WHEN @ji < 16 THEN 3 WHEN @ji < 18 THEN 2 ELSE 1 END;

    INSERT INTO MedicalRecords (RecordCode, PatientId, DoctorId, UserId, VisitDate, ChiefComplaint, VitalSigns, ClinicalNotes, DiseaseId, DiagnosisText, TreatmentPlan, StatusId, CreatedAt)
    VALUES ('MR202606' + RIGHT('00' + CAST(@jd AS VARCHAR), 2) + RIGHT('0000' + CAST(@jrid AS VARCHAR), 4), @jpid, @jdid, @juid, @jv,
        CASE (@ji % 12) WHEN 0 THEN N'Ho dom khan, sot ve chieu' WHEN 1 THEN N'Dau bung am i sau khi an no'
            WHEN 2 THEN N'Chong mat, hoa mat khi dung day' WHEN 3 THEN N'Kho tho, tho khe ve dem'
            WHEN 4 THEN N'Dau lung nhieu sau khi nang vat nang' WHEN 5 THEN N'So mui, nghet mui, nhuc dau'
            WHEN 6 THEN N'Moi mat, chan an, sut can 2kg' WHEN 7 THEN N'Dau khop tay va khop goi'
            WHEN 8 THEN N'Ro loan tieu hoa, day hoi, o nong' WHEN 9 THEN N'Tieu nhieu, tieu dem 2-3 lan'
            WHEN 10 THEN N'Ngua lan tay, noi mun' ELSE N'Mat ngu keo dai, lo au, hoi hop' END,
        CASE (@ji % 8) WHEN 0 THEN N'Nhiet 37.4C, Mach 86, HA 120/78, SpO2 97%' WHEN 1 THEN N'Nhiet 36.8C, Mach 78, HA 115/72, SpO2 99%'
            WHEN 2 THEN N'Nhiet 37.0C, Mach 80, HA 138/88, SpO2 98%' WHEN 3 THEN N'Nhiet 36.5C, Mach 72, HA 125/80, SpO2 100%'
            WHEN 4 THEN N'Nhiet 37.9C, Mach 90, HA 130/85, SpO2 96%' WHEN 5 THEN N'Nhiet 36.7C, Mach 76, HA 142/92, SpO2 98%'
            WHEN 6 THEN N'Nhiet 38.2C, Mach 98, HA 118/74, SpO2 95%' ELSE N'Nhiet 36.6C, Mach 74, HA 128/82, SpO2 99%' END,
        CASE (@ji % 10) WHEN 0 THEN N'Nghe phoi ran am nhe. Hong do nhe.' WHEN 1 THEN N'Bung am, khong co, khong phan ung.'
            WHEN 2 THEN N'Test Romberg (+). Tieu nao khong ghi nhan bat thuong.' WHEN 3 THEN N'Nghe phoi ran rit. Co co ho tro ho hap.'
            WHEN 4 THEN N'Dau cot song thang luu. Co cung canh.' WHEN 5 THEN N'Ni mac mui sung do. Dich mui trong.'
            WHEN 6 THEN N'Can nang 48kg. Da xanh nhe. Tuyen giap binh thuong.' WHEN 7 THEN N'Khop goi am. Goi nuoc nhe.'
            WHEN 8 THEN N'Bung truong nhe. Dich vi trai.' ELSE N'Mong, long ban tay run nhe. HA on dinh.' END,
        CASE WHEN @jst = 3 THEN @jdisId ELSE NULL END,
        CASE WHEN @jst = 3 THEN
            CASE (@jdisId) WHEN 1 THEN N'Viem hong cap' WHEN 2 THEN N'Viem da day man' WHEN 3 THEN N'Dau dau chong mat'
                WHEN 4 THEN N'Tang huyet ap' WHEN 5 THEN N'Viem phe quan cap' WHEN 6 THEN N'Thoai hoa cot song'
                WHEN 7 THEN N'Viem mui xoang' WHEN 8 THEN N'Ro loan tieu hoa' WHEN 9 THEN N'Dai thao duong type 2'
                ELSE N'Viem da di ung' END
            ELSE N'Dang cho ket qua xet nghiem' END,
        CASE WHEN @jst = 3 THEN
            CASE (@jdisId) WHEN 1 THEN N'Khang sinh, ha sot, suc mieng nuoc muoi.' WHEN 2 THEN N'Thuoc bao ve da day, an dung gio.'
                WHEN 3 THEN N'Thuoc giam dau, nghi ngoi.' WHEN 4 THEN N'Dieu chinh thuoc ha ap, giam muoi.'
                WHEN 5 THEN N'Khang sinh, khi dung, long dom.' WHEN 6 THEN N'Giam dau, vat ly tri lieu.'
                WHEN 7 THEN N'Khang histamin, xit mui, xong mui nuoc muoi.' WHEN 8 THEN N'Thuoc dieu hoa, an nhieu chat xo.'
                WHEN 9 THEN N'Thuoc ha duong, kiem soat HbA1c.' ELSE N'Duong am da, khang histamin, tranh dich nguyen.' END
            ELSE N'Hoan tat xet nghiem, theo doi 24-48h.' END,
        @jst, DATEADD(DAY, -1, @jv));

    -- RecordSymptoms
    DECLARE @js1 INT = ((@jrid * 2 + 1) % 25) + 1, @js2 INT = (((@jrid * 3 + 5) % 25) + 1);
    IF @js2 = @js1 SET @js2 = (@js2 % 25) + 1;
    INSERT INTO RecordSymptoms (RecordId, SymptomId, Note, AddedAt) VALUES (@jrid, @js1, N'Khoi phat tu 1-2 ngay truoc.', @jv);
    INSERT INTO RecordSymptoms (RecordId, SymptomId, Note, AddedAt) VALUES (@jrid, @js2, N'Da tu dung thuoc nhung khong giam.', DATEADD(MINUTE, 10, @jv));

    SET @jrid = @jrid + 1; SET @ji = @ji + 1;
END;
PRINT 'Done: 20 benh an 8/6 - 28/6';
GO

-- 2B. LICH HEN (15 appointments)
PRINT '==> 2B. Lich hen 8/6 - 28/6...';

DECLARE @jaid INT = 211, @jai INT = 0;
WHILE @jai < 15
BEGIN
    DECLARE @jad INT = 8 + @jai, @jah INT = 8 + (@jai % 8);
    DECLARE @jadt DATETIME = DATETIMEFROMPARTS(2026, 6, @jad, @jah, 0, 0, 0);
    INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, StatusId, Reason, CreatedAt)
    VALUES (((@jai + 3) % 20) + 1, ((@jai + 2) % 5) + 1, @jadt,
        CASE WHEN @jad < 20 THEN CASE WHEN (@jai % 5) < 3 THEN 3 ELSE 2 END
             WHEN @jad < 25 THEN CASE WHEN (@jai % 4) < 2 THEN 2 ELSE 1 END
             ELSE CASE WHEN (@jai % 3) = 0 THEN 1 ELSE 3 END END,
        CASE (@jai % 10) WHEN 0 THEN N'Kham ho hap' WHEN 1 THEN N'Dau bung, day hoi' WHEN 2 THEN N'Kham than kinh'
            WHEN 3 THEN N'Tai kham tieu duong' WHEN 4 THEN N'Dau khop' WHEN 5 THEN N'Kham da lieu'
            WHEN 6 THEN N'Kham tieu hoa' WHEN 7 THEN N'Kham tim mach' WHEN 8 THEN N'Kham tai mui hong'
            ELSE N'Tai kham sau dieu tri' END,
        DATEADD(DAY, -2, @jadt));
    SET @jaid = @jaid + 1; SET @jai = @jai + 1;
END;
PRINT 'Done: 15 lich hen 8/6 - 28/6';
GO

-- 2C. DON THUOC (8 prescriptions)
PRINT '==> 2C. Don thuoc 8/6 - 28/6...';

DECLARE @jpix INT = 0;
WHILE @jpix < 8
BEGIN
    DECLARE @jpId INT = 106 + @jpix, @jpRecId INT = 116 + (@jpix * 2);
    INSERT INTO Prescriptions (PrescriptionCode, RecordId, DoctorId, Notes, CreatedAt)
    VALUES ('RX202606' + RIGHT('00' + CAST((8 + @jpix) AS VARCHAR), 2) + '01', @jpRecId, ((@jpix + 1) % 5) + 1,
        CASE WHEN @jpix % 2 = 0 THEN N'Dung thuoc dung lieu, tai kham sau 7 ngay.' ELSE N'Huong dan tac dung phu.' END,
        DATETIMEFROMPARTS(2026, 6, 8 + @jpix, 8, 0, 0, 0));
    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES (@jpId, ((@jpix * 5 + 2) % 50) + 1, N'1 vien', N'Sang - Toi', N'7', N'Uong sau an.');
    INSERT INTO PrescriptionDetails (PrescriptionId, MedicineId, Dosage, Frequency, Duration, Note)
    VALUES (@jpId, ((@jpix * 9 + 3) % 50) + 1, N'1 vien', N'Toi', N'7', N'Uong truoc khi di ngu.');
    SET @jpix = @jpix + 1;
END;
PRINT 'Done: 8 don thuoc 8/6 - 28/6';
GO

-- =============================================
-- PHAN 3: AI SUGGESTIONS & FEEDBACKS
-- =============================================
PRINT '=== PHAN 3: AI Suggestions & Feedbacks ===';
GO

PRINT '==> 3A. AI suggestions...';
DECLARE @asid INT = 100, @asi INT = 0;
WHILE @asi < 25
BEGIN
    DECLARE @asRecId INT = 101 + @asi;
    INSERT INTO AISuggestions (RecordId, SuggestedDiagnosis, ModelVersion, CreatedAt)
    VALUES (@asRecId,
        CASE (@asi % 15) WHEN 0 THEN N'Nghi viem hong cap, can khang sinh.' WHEN 1 THEN N'Xet nghiem Hp. Nghi viem da day.'
            WHEN 2 THEN N'Dau dau do cang co.' WHEN 3 THEN N'Tang HA chua kiem soat. Can dieu chinh phac do.'
            WHEN 4 THEN N'Viem phe quan. Khi dung + khang sinh 5 ngay.' WHEN 5 THEN N'Thoai hoa cot song. Can MRI.'
            WHEN 6 THEN N'Viem mui xoang. Can X-quang.' WHEN 7 THEN N'Ro loan tieu hoa. Can noi soi.'
            WHEN 8 THEN N'Dai thao duong type 2. Can HbA1c.' WHEN 9 THEN N'Viem da di ung.'
            WHEN 10 THEN N'Mat ngu, lo au. Can tam van.' WHEN 11 THEN N'Nhiem trung tiet nieu.'
            WHEN 12 THEN N'Dau nguc khong dien hinh. Can ECG.' WHEN 13 THEN N'Viem da day ruot. Bu dien giai.'
            ELSE N'Benh ly co xuong khop. Can vat ly tri lieu.' END,
        'EMR-AI-2026.06', GETUTCDATE());
    SET @asid = @asid + 1; SET @asi = @asi + 1;
END;
PRINT 'Done: 25 AI suggestions';

PRINT '==> 3B. AI feedbacks...';
DECLARE @afid INT = 0;
WHILE @afid < 18
BEGIN
    DECLARE @afSugId INT = 100 + @afid, @afDoc INT = (@afid % 5) + 1;
    DECLARE @afAcc BIT = CASE WHEN @afid < 12 THEN 1 ELSE 0 END;
    INSERT INTO AIFeedbacks (SuggestionId, DoctorId, IsAccepted, ActualDiseaseId, Comment, FeedbackAt)
    VALUES (@afSugId, @afDoc, @afAcc, (@afid % 10) + 1,
        CASE WHEN @afAcc = 1 THEN N'AI phan tich phu hop voi lam sang.' ELSE N'Can bo sung them thong tin lam sang.' END,
        GETUTCDATE());
    SET @afid = @afid + 1;
END;
PRINT 'Done: 18 AI feedbacks';
GO

-- =============================================
-- PHAN 4: SYSTEM LOGS
-- =============================================
PRINT '=== PHAN 4: System Logs ===';
GO

-- February logs
PRINT '==> Feb logs...';
DECLARE @li INT = 0;
WHILE @li < 15
BEGIN
    DECLARE @lld INT = 5 + (@li % 20), @lla INT = (@li % 4) + 1, @llu INT = (@li % 11) + 1;
    DECLARE @llt NVARCHAR(100) = CASE (@li % 3) WHEN 0 THEN 'Patients' WHEN 1 THEN 'Appointments' ELSE 'MedicalRecords' END;
    INSERT INTO SystemLogs (UserId, ActionId, TableName, RecordId, OldValue, NewValue, IpAddress, CreatedAt)
    VALUES (@llu, @lla, @llt,
        CASE WHEN @llt = 'Patients' THEN (@li % 20) + 1 WHEN @llt = 'Appointments' THEN 200 + @li + 1 ELSE 100 + @li + 1 END,
        NULL, '{"action":"' + CASE @lla WHEN 1 THEN 'login"' WHEN 2 THEN 'created"' WHEN 3 THEN 'updated"' ELSE 'deleted"' END + '}',
        '192.168.' + CAST((@li % 10 + 1) AS VARCHAR) + '.' + CAST((@li % 254 + 1) AS VARCHAR),
        DATETIMEFROMPARTS(2026, 2, @lld, 8 + (@li % 8), 0, 0, 0));
    SET @li = @li + 1;
END;
PRINT 'Done: 15 Feb logs';

-- June 8-28 logs
PRINT '==> June logs...';
DECLARE @lj INT = 0;
WHILE @lj < 20
BEGIN
    DECLARE @ljd INT = 8 + (@lj % 20), @lja INT = (@lj % 3) + 1, @lju INT = ((@lj + 1) % 5) + 7;
    DECLARE @ljt NVARCHAR(100) = CASE (@lj % 4) WHEN 0 THEN 'Patients' WHEN 1 THEN 'Appointments'
        WHEN 2 THEN 'MedicalRecords' ELSE 'Prescriptions' END;
    INSERT INTO SystemLogs (UserId, ActionId, TableName, RecordId, OldValue, NewValue, IpAddress, CreatedAt)
    VALUES (@lju, @lja, @ljt,
        CASE WHEN @ljt = 'Patients' THEN (@lj % 20) + 1 WHEN @ljt = 'Appointments' THEN 210 + @lj
             WHEN @ljt = 'MedicalRecords' THEN 115 + @lj ELSE 105 + @lj END,
        NULL, '{"action":"' + CASE @lja WHEN 1 THEN 'login"' WHEN 2 THEN 'created"' ELSE 'updated"' END + '}',
        '10.10.' + CAST((@lj % 3 + 1) AS VARCHAR) + '.' + CAST((@lj % 254 + 1) AS VARCHAR),
        DATETIMEFROMPARTS(2026, 6, @ljd, 8 + (@lj % 8), 0, 0, 0));
    SET @lj = @lj + 1;
END;
PRINT 'Done: 20 June logs';
GO

-- TONG KET
PRINT '============================================';
PRINT 'HOAN THANH!';
PRINT '============================================';
GO

SELECT 'Feb Records (1-15)' AS [Period], COUNT(*) AS Total FROM MedicalRecords WHERE VisitDate >= '2026-02-01' AND VisitDate < '2026-03-01'
UNION ALL SELECT 'Jun 8-28 Records (20)', COUNT(*) FROM MedicalRecords WHERE VisitDate >= '2026-06-08' AND VisitDate < '2026-06-29'
UNION ALL SELECT 'Total Appointments', COUNT(*) FROM Appointments
UNION ALL SELECT 'Total MedicalRecords', COUNT(*) FROM MedicalRecords
UNION ALL SELECT 'Total RecordSymptoms', COUNT(*) FROM RecordSymptoms
UNION ALL SELECT 'Total Prescriptions', COUNT(*) FROM Prescriptions
UNION ALL SELECT 'Total AISuggestions', COUNT(*) FROM AISuggestions
UNION ALL SELECT 'Total AIFeedbacks', COUNT(*) FROM AIFeedbacks
UNION ALL SELECT 'Total SystemLogs', COUNT(*) FROM SystemLogs
ORDER BY [Period];
GO
