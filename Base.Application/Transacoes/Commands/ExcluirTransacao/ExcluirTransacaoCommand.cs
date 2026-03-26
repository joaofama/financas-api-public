using MediatR;

namespace Base.Application.Transacoes.Commands.ExcluirTransacao
{
    public record ExcluirTransacaoCommand(Guid TransacaoUuid)
        : IRequest<bool>;
}
