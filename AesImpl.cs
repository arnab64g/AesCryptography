using System.Security.Cryptography;
using System.Text;

namespace AesCryptography;

public class AesImpl
{
    private readonly Aes aes;
    private readonly string key = "a1b2c3d4";

    public AesImpl(string key)
    {
        aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(this.key + key);
    }

    public string Encrypt(string plainText)
    {
        ICryptoTransform cryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV);
        using MemoryStream memoryStream = new();
        using (CryptoStream cryptoStream = new(memoryStream, cryptoTransform, CryptoStreamMode.Write))
        {
            using StreamWriter streamWriter = new(cryptoStream);
            streamWriter.Write(plainText);
        }
        byte[] encryptedBytes = memoryStream.ToArray();

        Console.WriteLine(encryptedBytes.Length);
        return Convert.ToBase64String(encryptedBytes);
    }

    public string Decrypt(string cipherText)
    {
        try
        {
            ICryptoTransform cryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using MemoryStream memoryStream = new(cipherBytes);
            using CryptoStream cryptoStream = new(memoryStream, cryptoTransform, CryptoStreamMode.Read);
            using StreamReader streamReader = new(cryptoStream);
            return streamReader.ReadToEnd();
        }
        catch (Exception)
        {
            return "Decryption failed. Invalid key or corrupted data.";
        }
        
    }
}
