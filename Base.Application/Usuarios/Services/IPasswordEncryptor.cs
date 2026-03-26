namespace Base.Application.Usuarios.Services
{
    /// <summary>
    /// Serviço simples para encriptar / decriptar senhas (ou outros segredos).
    /// Implementação concreta fica na camada Infrastructure.
    /// </summary>
    public interface IPasswordEncryptor
    {
        /// <summary>Criptografa um texto simples e retorna Base64.</summary>
        string Encrypt(string plainText);

        /// <summary>Descriptografa um texto Base64 criptografado.</summary>
        string Decrypt(string cipherText);
    }
}
