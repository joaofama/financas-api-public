using MediatR;

namespace Base.Application.DespesasFixas.Commands.ExcluirDespesaFixa
{
    public record ExcluirDespesaFixaCommand(
        Guid DespesaUuid
    ) : IRequest<bool>;
}
