using MediatR;

namespace Base.Application.Transacoes.Commands.CriarTransacao
{
    public record CriarTransacaoCommand(
        Guid UsuarioUuid,
        Guid CategoriaUuid,
        decimal Valor,
        DateTime Data,
        string Tipo,
        string? Descricao
    ) : IRequest<Guid>;
}

