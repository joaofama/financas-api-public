using MediatR;

namespace Base.Application.Orcamentos.Commands.CopiarOrcamento
{
    public record CopiarOrcamentoCommand(
        Guid UsuarioUuid,
        int AnoOrigem,
        int MesOrigem,
        int AnoDestino,
        int MesDestino
    ) : IRequest;
}
