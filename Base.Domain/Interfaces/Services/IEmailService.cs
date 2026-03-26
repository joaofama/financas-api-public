namespace Base.Domain.Interfaces.Services;

/// <summary>
/// Contrato para serviços de envio de e-mail.
/// Definido no Domain para evitar acoplamento com provedores técnicos.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envia um e-mail contendo a senha temporária gerada pelo sistema.
    /// </summary>
    /// <param name="email">E-mail do destinatário</param>
    /// <param name="nome">Nome do usuário</param>
    /// <param name="senhaTemporaria">A senha gerada (em texto plano para o usuário)</param>
    Task EnviarSenhaTemporariaAsync(string email, string nome, string senhaTemporaria);
}