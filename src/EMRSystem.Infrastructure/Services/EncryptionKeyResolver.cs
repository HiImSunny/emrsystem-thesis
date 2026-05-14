using Microsoft.Extensions.Configuration;

namespace EMRSystem.Infrastructure.Services;

internal static class EncryptionKeyResolver
{
    public static byte[] ResolveAes256Key(IConfiguration configuration)
    {
        var keyString = Environment.GetEnvironmentVariable("AES_ENCRYPTION_KEY")
            ?? configuration["Encryption:Key"]
            ?? throw new InvalidOperationException("AES_ENCRYPTION_KEY not configured");

        keyString = keyString.Trim();

        try
        {
            var keyBytes = Convert.FromBase64String(keyString);

            if (keyBytes.Length != 32)
                throw new InvalidOperationException("AES_ENCRYPTION_KEY must decode to exactly 32 bytes for AES-256");

            return keyBytes;
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("AES_ENCRYPTION_KEY must be valid base64", ex);
        }
    }
}
