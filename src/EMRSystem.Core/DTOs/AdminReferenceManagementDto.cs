namespace EMRSystem.Core.DTOs;

public class SymptomAdminDto
{
    public int SymptomId { get; set; }
    public string SymptomName { get; set; } = string.Empty;
    public string? SymptomCode { get; set; }
    public string? Description { get; set; }
    public bool IsSystemSeed { get; set; }
}

public class CreateSymptomAdminDto
{
    public string SymptomName { get; set; } = string.Empty;
    public string? SymptomCode { get; set; }
    public string? Description { get; set; }
}

public class UpdateSymptomAdminDto
{
    public string SymptomName { get; set; } = string.Empty;
    public string? SymptomCode { get; set; }
    public string? Description { get; set; }
}

public class MedicineAdminDto
{
    public int MedicineId { get; set; }
    public string MedicineCode { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public string? ActiveIngredient { get; set; }
    public string? Strength { get; set; }
    public string? DosageForm { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public bool IsActive { get; set; }
}

public class CreateMedicineAdminDto
{
    public string MedicineCode { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public string? ActiveIngredient { get; set; }
    public string? Strength { get; set; }
    public string? DosageForm { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateMedicineAdminDto
{
    public string MedicineCode { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public string? ActiveIngredient { get; set; }
    public string? Strength { get; set; }
    public string? DosageForm { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Icd10CatalogEntryDto
{
    public string Icd10Code { get; set; } = string.Empty;
    public string? DiseaseNameVi { get; set; }
    public string? DiseaseNameEn { get; set; }
    public string? ChapterNameVi { get; set; }
    public string? MainGroupNameVi { get; set; }
    public string? TypeNameVi { get; set; }
    public string? Note { get; set; }
    public bool IsPrimaryDiagnosisAllowed { get; set; }
    public string? Mdc { get; set; }
}
