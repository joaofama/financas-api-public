using MediatR;

namespace Base.Application.Orcamentos.Commands.ExcluirOrcamento
{
    public record ExcluirOrcamentoCommand(Guid OrcamentoUuid) : IRequest;
}
