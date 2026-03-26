using MediatR;

namespace Base.Application.Orcamentos.Commands.AtualizarOrcamento
{
    public record AtualizarOrcamentoCommand(
        Guid OrcamentoUuid,
        Guid CategoriaUuid,
        int Ano,
        int Mes,
        string Tipo,
        decimal Valor
    ) : IRequest;
}
