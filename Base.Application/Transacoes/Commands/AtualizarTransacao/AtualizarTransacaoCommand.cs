using MediatR;

namespace Base.Application.Transacoes.Commands.AtualizarTransacao
{
    public record AtualizarTransacaoCommand(
        Guid TransacaoUuid,
        Guid CategoriaUuid,
        decimal Valor,
        DateTime Data,
        string Tipo,
        string? Descricao
    ) : IRequest<bool>;

}


