using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public interface IPrescriptionSigningProvider
{
    string ProviderMode { get; }
    PrescriptionSignatureArtifact Sign(Prescription prescription, IReadOnlyCollection<PrescriptionDetail> details, MedicalRecord record);
}

public sealed class PrescriptionSignatureArtifact
{
    public string? SignatureAlgorithm { get; set; }
    public string? DigitalSignature { get; set; }
    public DateTime? SignedAt { get; set; }
    public string? Message { get; set; }
}
