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
}
