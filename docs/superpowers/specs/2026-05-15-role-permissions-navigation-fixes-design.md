# Role-Based Access Control & Navigation Fixes

**Date:** 2026-05-15  
**Status:** Approved  
**Approach:** Simple targeted fixes (Option 1)

## Problem Statement

Three issues need to be resolved:

1. **Doctor permissions too restrictive:** Doctors cannot create patients or manage appointments, limiting their workflow flexibility
2. **Admin has unnecessary appointment access:** Admin should not manage appointments (only Doctor and Receptionist)
3. **Receptionist redirect issue:** Receptionists get stuck on dashboard due to lack of permissions, need automatic redirect to appointments page
4. **Medical records print bug:** JavaScript code renders as text on screen instead of executing

## Solution Overview

Apply minimal, targeted fixes to authorization attributes and routing logic without architectural changes.

## Detailed Design

### 1. Doctor Permissions - Patient Creation

**File:** `src/EMRSystem.Web/Controllers/PatientsController.cs`

**Change:** Line 92 - `CreatePatient()` method

**Current:**
```csharp
[Authorize(Roles = "Receptionist,Admin")]
public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto)
```

**New:**
```csharp
[Authorize(Roles = "Doctor,Receptionist,Admin")]
public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto)
```

**Rationale:** Doctors need to register walk-in patients or patients without prior registration.

---

### 2. Appointments Permissions - Remove Admin Access

**File:** `src/EMRSystem.Web/Controllers/AppointmentsController.cs`

**Changes:** Update authorization on management endpoints (Create, Update, Delete, Status change)

**Endpoints to modify:**
- `POST /api/appointments` - Create appointment
- `PATCH /api/appointments/{id}` - Update appointment  
- `DELETE /api/appointments/{id}` - Delete appointment
- `PATCH /api/appointments/{id}/status` - Update status

**Change from:**
```csharp
[Authorize(Roles = "Receptionist,Admin")]  // or "Doctor,Receptionist,Admin"
```

**Change to:**
```csharp
[Authorize(Roles = "Doctor,Receptionist")]
```

**Endpoints to keep unchanged (Admin can still view for audit):**
- `GET /api/appointments` - List appointments
- `GET /api/appointments/{id}` - Get appointment details

**Rationale:** Only clinical staff (Doctor) and front desk (Receptionist) should manage appointments. Admin views for audit purposes only.

---

### 3. Receptionist Dashboard Redirect

**File:** `src/EMRSystem.Web/Controllers/HomeController.cs`

**Change:** Line 16-24 - `Index()` method

**Current:**
```csharp
public IActionResult Index()
{
    if (User.Identity?.IsAuthenticated == true)
    {
        return Redirect("/dashboard");
    }
    return Redirect("/login");
}
```

**New:**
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

**Additional import needed:**
```csharp
using System.Security.Claims;
```

**Rationale:** Receptionist role cannot access dashboard (restricted to Admin/Doctor only). Redirect to their primary workspace (appointments) instead.

---

### 4. Medical Records Print Bug Fix

**File:** `src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml`

**Issue:** JavaScript code renders as plain text on screen instead of executing. This indicates a template string syntax error causing the parser to fail.

**Investigation steps:**
1. Read the complete `openPrintForCurrentPrescription()` function (around line 1331)
2. Check for malformed template literals (unclosed backticks, quotes)
3. Verify HTML structure is complete and properly nested
4. Ensure all template expressions are properly closed

**Common causes:**
- Unclosed template literal (missing closing backtick)
- Nested template literals without proper escaping
- HTML tags not properly closed within template string
- Special characters breaking the string

**Fix approach:**
- Locate syntax error in template string
- Ensure proper escaping of quotes and backticks
- Verify all `${}` expressions are closed
- Test print functionality after fix

---

## Files Modified

### Backend (C#)
1. `src/EMRSystem.Web/Controllers/PatientsController.cs` - Add Doctor to patient creation
2. `src/EMRSystem.Web/Controllers/AppointmentsController.cs` - Remove Admin from appointment management
3. `src/EMRSystem.Web/Controllers/HomeController.cs` - Add role-based redirect logic

### Frontend (JavaScript/Razor)
4. `src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml` - Fix print function syntax error

---

## Testing Plan

### 1. Doctor Permissions
- [ ] Doctor can create new patient via POST /api/patients
- [ ] Doctor can create appointment via POST /api/appointments
- [ ] Doctor can update appointment via PATCH /api/appointments/{id}
- [ ] Doctor can delete appointment via DELETE /api/appointments/{id}
- [ ] Doctor can update appointment status

### 2. Admin Restrictions
- [ ] Admin CANNOT create appointment (403 Forbidden)
- [ ] Admin CANNOT update appointment (403 Forbidden)
- [ ] Admin CANNOT delete appointment (403 Forbidden)
- [ ] Admin CAN view appointments list (200 OK)
- [ ] Admin CAN view appointment details (200 OK)

### 3. Receptionist Redirect
- [ ] Receptionist login redirects to /appointments (not /dashboard)
- [ ] Doctor login redirects to /dashboard
- [ ] Admin login redirects to /dashboard

### 4. Print Functionality
- [ ] Medical records print button works without rendering code as text
- [ ] Prescription print popup opens correctly
- [ ] Print dialog appears with formatted content

---

## Rollback Plan

If issues arise:
1. Revert authorization attribute changes in controllers
2. Revert HomeController redirect logic
3. Revert print function changes
4. All changes are isolated and can be reverted independently

---

## Security Considerations

- Authorization changes follow principle of least privilege
- Admin retains read access for audit purposes
- No new security vulnerabilities introduced
- Existing authentication/authorization mechanisms unchanged
