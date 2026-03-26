using MediatR;

namespace Base.Application.Orcamentos.Commands.CriarOrcamento
{
    public record CriarOrcamentoCommand(
        Guid UsuarioUuid,
        Guid CategoriaUuid,
        int Ano,
        int Mes,
        string Tipo,
        decimal Valor
    ) : IRequest<Guid>;
}
