using Base.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Base.Infrastructure.Email;

public class FakeEmailService : IEmailService
{
    private readonly ILogger<FakeEmailService> _logger;

    public FakeEmailService(ILogger<FakeEmailService> logger)
    {
        _logger = logger;
    }

    public async Task EnviarSenhaTemporariaAsync(string email, string nome, string senhaTemporaria)
    {
        await Task.Delay(200); // Simula latência
        _logger.LogInformation("📧 [EMAIL SENT] Para: {email} | Senha: {senha}", email, senhaTemporaria);
    }
}