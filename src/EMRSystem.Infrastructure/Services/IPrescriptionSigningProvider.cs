using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public interface IPrescriptionSigningProvider
{
    string ProviderMode { get; }
    PrescriptionSignatureArtifact Sign(Prescription prescription, IReadOnlyCollection<PrescriptionDetail> details, MedicalRecord record);
}

public sealed class PrescriptionSignatureArtifact
{
    public string SignatureStatus { get; set; } = "UNSIGNED";
    public string PrescriptionStatus { get; set; } = "READY_FOR_SIGN";
    public string? SignatureAlgorithm { get; set; }
    public string? DigitalSignature { get; set; }
    public DateTime? SignedAt { get; set; }
    public DateTime? IssuedAt { get; set; }
    public string? Message { get; set; }
}
