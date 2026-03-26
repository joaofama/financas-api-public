using System.Security.Cryptography;
using System.Text;

namespace Base.Application.Usuarios.Services
{
    /// <summary>
    /// Implementação AES (256) com chave/IV fixos (BASE64 codificado).
    /// Só para DEV. Em produção use KeyVault / Secrets Manager.
    /// </summary>
    public class AesPasswordEncryptor : IPasswordEncryptor
    {
        // Exemplo de chave (32 bytes base64) e IV (16 bytes base64).
        // Gere as suas próprias chaves e substitua aqui.
        private static readonly byte[] _key = Convert.FromBase64String("u5u1zDdb5RGKj8FSMuRjF7rcm/VJ5BTUu5n4Yv4N3Qg=");
        private static readonly byte[] _iv = Convert.FromBase64String("bXlTdXBlcklWMDEyMzQ1Ng==");

        public string Encrypt(string plainText)
        {
            if (plainText is null) throw new ArgumentNullException(nameof(plainText));

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var plainBytes = Encoding.UTF8.GetBytes(plainText);

            var encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            return Convert.ToBase64String(encrypted);
        }

        public string Decrypt(string cipherText)
        {
            if (cipherText is null) throw new ArgumentNullException(nameof(cipherText));

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var cipherBytes = Convert.FromBase64String(cipherText);

            var decrypted = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
