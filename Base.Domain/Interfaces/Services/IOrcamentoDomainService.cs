using Base.Domain.ReadModels.Orcamentos;
using Base.Domain.ValueObjects;

namespace Base.Domain.Interfaces.Services
{
    public interface IOrcamentoDomainService
    {
        decimal CalcularSaldo(decimal receitas, decimal gastos);
        decimal CalcularPercentual(decimal previsto, decimal gasto);
        StatusOrcamento CalcularStatus(decimal previsto, decimal gasto);
        List<string> GerarInsights(IEnumerable<OrcamentoCategoriaReadModel> categorias);
        string ObterMensagemComprometimento(decimal percentual);
    }
}
