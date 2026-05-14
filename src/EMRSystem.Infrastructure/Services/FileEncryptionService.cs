using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Infrastructure.Services;

public class FileEncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public FileEncryptionService(IConfiguration configuration)
    {
        _key = EncryptionKeyResolver.ResolveAes256Key(configuration);

        // Use first 16 bytes of key as IV (deterministic)
        _iv = new byte[16];
        Array.Copy(_key, 0, _iv, 0, 16);
    }

    public async Task<string> EncryptFileAsync(string inputPath, string outputPath)
    {
        if (!File.Exists(inputPath))
            throw new FileNotFoundException("Input file not found", inputPath);

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var inputStream = File.OpenRead(inputPath);
        using var outputStream = File.Create(outputPath);
        using var cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write);

        await inputStream.CopyToAsync(cryptoStream);
        await cryptoStream.FlushFinalBlockAsync();

        return outputPath;
    }

    public async Task<string> DecryptFileAsync(string inputPath, string outputPath)
    {
        if (!File.Exists(inputPath))
            throw new FileNotFoundException("Input file not found", inputPath);

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var inputStream = File.OpenRead(inputPath);
        using var outputStream = File.Create(outputPath);
        using var cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read);

        await cryptoStream.CopyToAsync(outputStream);

        return outputPath;
    }
}
