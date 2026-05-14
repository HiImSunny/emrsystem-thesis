namespace EMRSystem.Core.DTOs;

public class SymptomLookupDto
{
    public int SymptomId { get; set; }
    public string SymptomName { get; set; } = string.Empty;
    public string? SymptomCode { get; set; }
    public string? Description { get; set; }
}

public class DiseaseLookupDto
{
    public int DiseaseId { get; set; }
    public string DiseaseName { get; set; } = string.Empty;
    public string Icd10Code { get; set; } = string.Empty;
    public string? Category { get; set; }
}

public class MedicineLookupDto
{
    public int MedicineId { get; set; }
    public string MedicineCode { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string? ActiveIngredient { get; set; }
    public string? Strength { get; set; }
    public string? DosageForm { get; set; }
}
