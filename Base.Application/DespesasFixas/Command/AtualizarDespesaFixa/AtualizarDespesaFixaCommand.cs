using MediatR;

namespace Base.Application.DespesasFixas.Commands.AtualizarDespesaFixa
{
    public record AtualizarDespesaFixaCommand(
        Guid DespesaUuid,
        Guid CategoriaUuid,
        decimal Valor,
        int DiaVencimento        
    ) : IRequest<bool>;
}
