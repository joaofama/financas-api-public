using Base.Domain.Events;
using Base.Domain.Interfaces.Services;
using MassTransit;

namespace Base.Infrastructure.Messaging.Consumers;

public class UsuarioSenhaTemporariaDefinidaConsumer : IConsumer<UsuarioSenhaTemporariaDefinida>
{
    private readonly IEmailService _emailService;

    public UsuarioSenhaTemporariaDefinidaConsumer(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task Consume(ConsumeContext<UsuarioSenhaTemporariaDefinida> context)
    {
        var mensagem = context.Message;

        // Aqui executamos a ação real de envio
        await _emailService.EnviarSenhaTemporariaAsync(
            mensagem.Email,
            mensagem.Nome,
            mensagem.SenhaTemporaria);
    }
}