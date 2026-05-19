using AesCryptography;

Console.WriteLine("AES Cryptography Example");

Console.Write("Enter a key (8 characters): ");
string key = Console.ReadLine()!;

Console.Write("Enter text to encrypt: ");

string plainText = Console.ReadLine()!;

AesImpl aes = new(key);

string cipherText = aes.Encrypt(plainText);

Console.WriteLine($"Encrypted Text: {cipherText}");

string decryptedText = aes.Decrypt(cipherText);

Console.WriteLine($"Decrypted Text: {decryptedText}");