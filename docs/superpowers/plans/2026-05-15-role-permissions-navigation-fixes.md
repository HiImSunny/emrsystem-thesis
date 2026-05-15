# Role-Based Access Control & Navigation Fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Fix doctor/receptionist permissions and navigation to allow proper role-based access control

**Architecture:** Simple authorization attribute changes in controllers and role-based redirect logic in HomeController

**Tech Stack:** ASP.NET Core MVC, C# 12, Authorization attributes

---

## File Structure

**Files to modify:**
- `src/EMRSystem.Web/Controllers/PatientsController.cs:92` - Add Doctor to patient creation
- `src/EMRSystem.Web/Controllers/AppointmentsController.cs:92,123,164` - Update appointment permissions
- `src/EMRSystem.Web/Controllers/HomeController.cs:1,16-24` - Add role-based redirect
- `src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml:1257-1402` - Fix print functions

---

### Task 1: Add Doctor Permission to Patient Creation

**Files:**
- Modify: `src/EMRSystem.Web/Controllers/PatientsController.cs:92`

- [ ] **Step 1: Update authorization attribute for CreatePatient**

Open `src/EMRSystem.Web/Controllers/PatientsController.cs` and locate line 92.

Change:
```csharp
[Authorize(Roles = "Receptionist,Admin")]
```

To:
```csharp
[Authorize(Roles = "Doctor,Receptionist,Admin")]
```

- [ ] **Step 2: Verify the change**

Run:
```bash
grep -A 2 "public async Task<IActionResult> CreatePatient" src/EMRSystem.Web/Controllers/PatientsController.cs
```

Expected output should show:
```
[Authorize(Roles = "Doctor,Receptionist,Admin")]
public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto)
```

- [ ] **Step 3: Commit the change**

```bash
git add src/EMRSystem.Web/Controllers/PatientsController.cs
git commit -m "feat: allow doctors to create patients"
```

---

### Task 2: Update Appointment Permissions - Remove Admin

**Files:**
- Modify: `src/EMRSystem.Web/Controllers/AppointmentsController.cs:92,123,164`

- [ ] **Step 1: Update CreateAppointment authorization**

Open `src/EMRSystem.Web/Controllers/AppointmentsController.cs` and locate line 92.

Change:
```csharp
[Authorize(Roles = "Receptionist,Admin")]
```

To:
```csharp
[Authorize(Roles = "Doctor,Receptionist")]
```

- [ ] **Step 2: Update UpdateAppointment authorization**

In the same file, locate line 123.

Change:
```csharp
[Authorize(Roles = "Receptionist,Admin")]
```

To:
```csharp
[Authorize(Roles = "Doctor,Receptionist")]
```

- [ ] **Step 3: Update DeleteAppointment authorization**

In the same file, locate line 164.

Change:
```csharp
[Authorize(Roles = "Receptionist,Admin")]
```

To:
```csharp
[Authorize(Roles = "Doctor,Receptionist")]
```

- [ ] **Step 4: Verify all changes**

Run:
```bash
grep -B 1 "public async Task<IActionResult> CreateAppointment\|public async Task<IActionResult> UpdateAppointment\|public async Task<IActionResult> DeleteAppointment" src/EMRSystem.Web/Controllers/AppointmentsController.cs
```

Expected: All three methods should show `[Authorize(Roles = "Doctor,Receptionist")]`

- [ ] **Step 5: Commit the changes**

```bash
git add src/EMRSystem.Web/Controllers/AppointmentsController.cs
git commit -m "feat: restrict appointment management to doctor and receptionist only"
```

---

### Task 3: Add Role-Based Redirect for Receptionist

**Files:**
- Modify: `src/EMRSystem.Web/Controllers/HomeController.cs:1,16-24`

- [ ] **Step 1: Add using statement for Claims**

Open `src/EMRSystem.Web/Controllers/HomeController.cs` and add at the top (after line 3):

```csharp
using System.Security.Claims;
```

- [ ] **Step 2: Replace Index method with role-based redirect**

Locate the `Index()` method (lines 16-24) and replace it with:

```csharp
public IActionResult Index()
{
    if (User.Identity?.IsAuthenticated == true)
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return role switch
        {
            "Receptionist" => Redirect("/appointments"),
            "Doctor" => Redirect("/dashboard"),
            "Admin" => Redirect("/dashboard"),
            _ => Redirect("/dashboard")
        };
    }
    return Redirect("/login");
}
```

- [ ] **Step 3: Verify the change**

Run:
```bash
grep -A 15 "public IActionResult Index()" src/EMRSystem.Web/Controllers/HomeController.cs
```

Expected: Should show the new switch statement with role-based redirects

- [ ] **Step 4: Commit the change**

```bash
git add src/EMRSystem.Web/Controllers/HomeController.cs
git commit -m "feat: add role-based redirect for receptionist to appointments page"
```

---

### Task 4: Fix Medical Records Print Bug

**Files:**
- Modify: `src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml:1257-1402`

**Problem:** Helper functions like `escapeHtml()`, `formatDate()`, `formatDateOnly()`, and `buildPrescriptionMedicineMeta()` are not available in the popup window context, causing the JavaScript to render as text.

**Solution:** Pre-process all data before passing to popup.document.write() to avoid calling functions inside the template string.

- [ ] **Step 1: Read current printCurrentRecord function**

Run:
```bash
sed -n '1257,1329p' src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml > /tmp/print_record_old.txt
cat /tmp/print_record_old.txt
```

- [ ] **Step 2: Replace printCurrentRecord function with fixed version**

Replace lines 1257-1329 with:

```javascript
async function printCurrentRecord() {
    if (!currentRecord) {
        return;
    }

    try {
        const response = await API.get(`/medical-records/${currentRecord.recordId}/print`);
        if (!response.success || !response.data) {
            return;
        }

        const printData = response.data;
        
        // Pre-process all data to avoid function calls in popup context
        const safe = {
            recordCode: escapeHtml(printData.recordCode),
            facilityName: escapeHtml(printData.facilityName || '-'),
            facilityAddress: escapeHtml(printData.facilityAddress || '-'),
            visitDate: formatDate(printData.visitDate),
            patientName: escapeHtml(printData.patientName),
            doctorName: escapeHtml(printData.doctorName),
            diagnosis: escapeHtml(printData.diagnosis || '-'),
            diseaseIcd10Code: escapeHtml(printData.diseaseIcd10Code || '-'),
            chiefComplaint: escapeHtml(printData.chiefComplaint || '-'),
            symptoms: (printData.symptoms || []).map(s => escapeHtml(s.symptomName)).join(', ') || '-',
            clinicalNotes: escapeHtml(printData.clinicalNotes || '-'),
            aiSuggestedDiagnosis: escapeHtml(printData.aiSuggestedDiagnosis || 'Không có'),
            temperature: printData.vitalSigns?.temperature ?? '-',
            bloodPressure: escapeHtml(printData.vitalSigns?.bloodPressure || '-'),
            heartRate: printData.vitalSigns?.heartRate ?? '-',
            respiratoryRate: printData.vitalSigns?.respiratoryRate ?? '-',
            weight: printData.vitalSigns?.weight ?? '-',
            height: printData.vitalSigns?.height ?? '-'
        };

        const popup = window.open('', '_blank', 'width=1024,height=860');
        popup.document.write(`
            <html>
            <head>
                <title>${safe.recordCode}</title>
                <style>
                    body { font-family: Arial, sans-serif; padding: 28px; color: #111827; }
                    .meta { display: grid; grid-template-columns: repeat(2, 1fr); gap: 12px; margin: 18px 0 22px; }
                    .card { margin-bottom: 18px; padding: 14px; border: 1px solid #e5e7eb; border-radius: 10px; }
                    table { width: 100%; border-collapse: collapse; margin-top: 16px; }
                    th, td { border: 1px solid #d1d5db; padding: 10px; text-align: left; vertical-align: top; }
                </style>
            </head>
            <body>
                <h2>HỒ SƠ KHÁM BỆNH</h2>
                <div><strong>Cơ sở y tế:</strong> ${safe.facilityName}</div>
                <div><strong>Địa chỉ:</strong> ${safe.facilityAddress}</div>
                <div class="meta">
                    <div><strong>Mã hồ sơ:</strong> ${safe.recordCode}</div>
                    <div><strong>Ngày khám:</strong> ${safe.visitDate}</div>
                    <div><strong>Bệnh nhân:</strong> ${safe.patientName}</div>
                    <div><strong>Bác sĩ:</strong> ${safe.doctorName}</div>
                    <div><strong>Chẩn đoán:</strong> ${safe.diagnosis}</div>
                    <div><strong>Mã ICD-10:</strong> ${safe.diseaseIcd10Code}</div>
                </div>
                <div class="card"><strong>Lý do khám:</strong><br>${safe.chiefComplaint}</div>
                <div class="card"><strong>Triệu chứng:</strong><br>${safe.symptoms}</div>
                <div class="card"><strong>Ghi chú lâm sàng:</strong><br>${safe.clinicalNotes}</div>
                <div class="card"><strong>Gợi ý AI:</strong><br>${safe.aiSuggestedDiagnosis}</div>
                <table>
                    <thead>
                        <tr>
                            <th>Nhiệt độ</th>
                            <th>Huyết áp</th>
                            <th>Nhịp tim</th>
                            <th>Nhịp thở</th>
                            <th>Cân nặng</th>
                            <th>Chiều cao</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>${safe.temperature}</td>
                            <td>${safe.bloodPressure}</td>
                            <td>${safe.heartRate}</td>
                            <td>${safe.respiratoryRate}</td>
                            <td>${safe.weight}</td>
                            <td>${safe.height}</td>
                        </tr>
                    </tbody>
                </table>
            </body>
            </html>
        `);
        popup.document.close();
        popup.focus();
        popup.print();
    } catch (error) {
        Toast.error(error.message || 'Không thể in hồ sơ khám');
    }
}
```

- [ ] **Step 3: Read current openPrintForCurrentPrescription function**

Run:
```bash
sed -n '1331,1402p' src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml > /tmp/print_prescription_old.txt
cat /tmp/print_prescription_old.txt
```

- [ ] **Step 4: Replace openPrintForCurrentPrescription function with fixed version**

Replace lines 1331-1402 with:

```javascript
async function openPrintForCurrentPrescription() {
    if (!currentPrescription) {
        return;
    }

    try {
        const response = await API.get(`/prescriptions/${currentPrescription.prescriptionId}/print`);
        const printData = response.data;
        
        // Pre-process all data to avoid function calls in popup context
        const safe = {
            prescriptionCode: escapeHtml(printData.prescriptionCode),
            facilityName: escapeHtml(printData.facilityName || '-'),
            facilityAddress: escapeHtml(printData.facilityAddress || '-'),
            patientName: escapeHtml(printData.patientName),
            patientDateOfBirth: formatDateOnly(printData.patientDateOfBirth),
            patientGender: escapeHtml(printData.patientGender || '-'),
            patientAddress: escapeHtml(printData.patientAddress || '-'),
            doctorName: escapeHtml(printData.doctorName),
            doctorLicenseNumber: escapeHtml(printData.doctorLicenseNumber || '-'),
            diagnosis: escapeHtml(printData.diagnosis || '-'),
            aiSuggestedDiagnosis: escapeHtml(printData.aiSuggestedDiagnosis || '-'),
            signatureStatus: escapeHtml(printData.signatureStatus || '-'),
            signatureAlgorithm: escapeHtml(printData.signatureAlgorithm || '-'),
            signedAt: printData.signedAt ? formatDate(printData.signedAt) : '-',
            digitalSignature: escapeHtml(printData.digitalSignature || '-'),
            details: printData.details.map(detail => ({
                medicineName: escapeHtml(detail.medicineName),
                meta: escapeHtml(buildPrescriptionMedicineMeta(detail) || detail.unit || '-'),
                quantity: detail.quantity || 1,
                dosage: escapeHtml(detail.dosage),
                frequency: escapeHtml(detail.frequency),
                duration: escapeHtml(detail.duration),
                instructions: escapeHtml(detail.instructions || '-')
            }))
        };

        const popup = window.open('', '_blank', 'width=900,height=700');
        popup.document.write(`
            <html>
            <head>
                <title>${safe.prescriptionCode}</title>
                <style>
                    body { font-family: Arial, sans-serif; padding: 24px; color: #111827; }
                    table { width: 100%; border-collapse: collapse; margin-top: 20px; }
                    th, td { border: 1px solid #d1d5db; padding: 10px; text-align: left; }
                </style>
            </head>
            <body>
                <h2>ĐƠN THUỐC ĐIỆN TỬ</h2>
                <p><strong>Cơ sở y tế:</strong> ${safe.facilityName}</p>
                <p><strong>Địa chỉ:</strong> ${safe.facilityAddress}</p>
                <p><strong>Mã đơn:</strong> ${safe.prescriptionCode}</p>
                <p><strong>Bệnh nhân:</strong> ${safe.patientName}</p>
                <p><strong>Ngày sinh:</strong> ${safe.patientDateOfBirth} | <strong>Giới tính:</strong> ${safe.patientGender}</p>
                <p><strong>Địa chỉ bệnh nhân:</strong> ${safe.patientAddress}</p>
                <p><strong>Bác sĩ kê đơn:</strong> ${safe.doctorName}</p>
                <p><strong>Số CCHN:</strong> ${safe.doctorLicenseNumber}</p>
                <p><strong>Chẩn đoán:</strong> ${safe.diagnosis}</p>
                <p><strong>Gợi ý AI tham chiếu:</strong> ${safe.aiSuggestedDiagnosis}</p>
                <p><strong>Trạng thái ký:</strong> ${safe.signatureStatus}</p>
                <p><strong>Thuật toán ký:</strong> ${safe.signatureAlgorithm}</p>
                <p><strong>Thời điểm ký:</strong> ${safe.signedAt}</p>
                <p><strong>Chữ ký điện tử:</strong> ${safe.digitalSignature}</p>
                <table>
                    <thead>
                        <tr>
                            <th>Thuốc</th>
                            <th>Số lượng</th>
                            <th>Liều</th>
                            <th>Tần suất</th>
                            <th>Số ngày</th>
                            <th>Hướng dẫn</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${safe.details.map(detail => `
                            <tr>
                                <td>
                                    <div>${detail.medicineName}</div>
                                    <div style="color: #6b7280; font-size: 12px;">${detail.meta}</div>
                                </td>
                                <td>${detail.quantity}</td>
                                <td>${detail.dosage}</td>
                                <td>${detail.frequency}</td>
                                <td>${detail.duration}</td>
                                <td>${detail.instructions}</td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
            </body>
            </html>
        `);
        popup.document.close();
        popup.focus();
        popup.print();
    } catch (error) {
        Toast.error(error.message || 'Không thể in đơn thuốc');
    }
}
```

- [ ] **Step 5: Verify the changes**

Run:
```bash
grep -n "async function printCurrentRecord\|async function openPrintForCurrentPrescription" src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml
```

Expected: Should show both functions at their respective line numbers

- [ ] **Step 6: Commit the changes**

```bash
git add src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml
git commit -m "fix: pre-process data in print functions to avoid undefined function errors"
```

---

## Testing Checklist

After all tasks complete, verify:

### Doctor Permissions
- [ ] Login as Doctor
- [ ] Navigate to `/patients` and click "Thêm bệnh nhân" - should work
- [ ] Navigate to `/appointments` and click "Tạo lịch hẹn" - should work
- [ ] Try to edit an appointment - should work
- [ ] Try to delete an appointment - should work

### Admin Restrictions
- [ ] Login as Admin
- [ ] Navigate to `/appointments` - should see list
- [ ] Try to create appointment via API: `POST /api/appointments` - should get 403 Forbidden
- [ ] Try to update appointment via API: `PATCH /api/appointments/{id}` - should get 403 Forbidden
- [ ] Try to delete appointment via API: `DELETE /api/appointments/{id}` - should get 403 Forbidden

### Receptionist Redirect
- [ ] Login as Receptionist
- [ ] Should automatically redirect to `/appointments` (not `/dashboard`)
- [ ] Navigate to `/dashboard` manually - should get access denied

### Print Functionality
- [ ] Login as Doctor
- [ ] Open a medical record
- [ ] Click "In hồ sơ" button - popup should open with formatted HTML (not raw code)
- [ ] Click "In đơn thuốc" button - popup should open with formatted prescription (not raw code)
- [ ] Verify print dialog appears

---

## Rollback Instructions

If issues occur, revert commits in reverse order:

```bash
# Revert print fix
git revert HEAD

# Revert receptionist redirect
git revert HEAD~1

# Revert appointment permissions
git revert HEAD~2

# Revert doctor patient creation
git revert HEAD~3
```

---

## Notes

- All changes are backward compatible
- No database migrations required
- No service layer changes needed
- Frontend JavaScript changes are isolated to print functions only
