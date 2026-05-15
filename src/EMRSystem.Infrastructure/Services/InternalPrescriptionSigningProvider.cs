using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class InternalPrescriptionSigningProvider : IPrescriptionSigningProvider
{
    private readonly IConfiguration _configuration;

    public InternalPrescriptionSigningProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string ProviderMode => "INTERNAL";

    public PrescriptionSignatureArtifact Sign(Prescription prescription, IReadOnlyCollection<PrescriptionDetail> details, MedicalRecord record)
    {
        var secret = _configuration["PrescriptionSignature:SecretKey"]
            ?? throw new InvalidOperationException("Prescription signature secret key is not configured");

        var payload = new StringBuilder();
        payload.Append(prescription.PrescriptionCode).Append('|')
            .Append(record.Patient.FullName).Append('|')
            .Append(record.DiagnosisText ?? record.Disease?.DiseaseName ?? string.Empty).Append('|')
            .Append(prescription.CreatedAt.ToString("O"));

        foreach (var detail in details.OrderBy(item => item.DetailId))
        {
            payload.Append('|')
                .Append(detail.Medicine.MedicineName)
                .Append(':')
                .Append(detail.Quantity)
                .Append(':')
                .Append(detail.Dosage)
                .Append(':')
                .Append(detail.Frequency)
                .Append(':')
                .Append(detail.Duration)
                .Append(':')
                .Append(detail.Note ?? string.Empty);
        }

        var signedAt = DateTime.UtcNow;
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload.ToString()));

        return new PrescriptionSignatureArtifact
        {
            SignatureAlgorithm = "HMACSHA256",
            DigitalSignature = Convert.ToBase64String(signatureBytes),
            SignedAt = signedAt,
            Message = "Prescription signed with internal provider"
        };
    }
}
