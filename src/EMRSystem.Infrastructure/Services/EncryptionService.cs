using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Infrastructure.Services;

public class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(IConfiguration configuration)
    {
        var keyString = Environment.GetEnvironmentVariable("AES_ENCRYPTION_KEY")
            ?? configuration["Encryption:Key"]
            ?? throw new InvalidOperationException("AES_ENCRYPTION_KEY not configured");

        if (keyString.Length != 44)
            throw new InvalidOperationException("AES_ENCRYPTION_KEY must be 44 characters (base64-encoded 32 bytes)");

        _key = Convert.FromBase64String(keyString);

        // Use first 16 bytes of key as IV (deterministic, allows searching encrypted data)
        _iv = new byte[16];
        Array.Copy(_key, 0, _iv, 0, 16);
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return plainText;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        return Convert.ToBase64String(cipherBytes);
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return cipherText;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(cipherText);
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

        return Encoding.UTF8.GetString(plainBytes);
    }
}
