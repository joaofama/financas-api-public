using Base.Domain.Interfaces.Services;
using Base.Domain.ReadModels.Orcamentos;
using Base.Domain.ValueObjects;

namespace Base.Domain.Services
{
    public class OrcamentoDomainService: IOrcamentoDomainService
    {
        public decimal CalcularSaldo(decimal receitas, decimal gastos)
            => receitas - gastos;

        public decimal CalcularPercentual(decimal previsto, decimal gasto)
        {
            if (previsto <= 0)
                return 0;

            return Math.Round((gasto / previsto) * 100, 2);
        }

        public StatusOrcamento CalcularStatus(decimal previsto, decimal gasto)
        {
            var percentual = CalcularPercentual(previsto, gasto);

            if (percentual > 100)
                return StatusOrcamento.Estourado;

            if (percentual >= 90)
                return StatusOrcamento.Atencao;

            return StatusOrcamento.Dentro;
        }

        public List<string> GerarInsights(IEnumerable<OrcamentoCategoriaReadModel> categorias)
        {
            var insights = new List<string>();

            foreach (var c in categorias)
            {
                var percentual = CalcularPercentual(c.ValorPrevisto, c.ValorGasto);

                if (percentual > 100)
                {
                    insights.Add(
                        $"Você gastou mais que o previsto em {c.Nome}."
                    );
                }
                else if (percentual < 70)
                {
                    insights.Add(
                        $"Bom controle em {c.Nome}, gastos abaixo do esperado."
                    );
                }
            }

            return insights;
        }

        public string ObterMensagemComprometimento(decimal percentual)
        {
            if (percentual > 100)
                return "Atenção! Você ultrapassou seu orçamento planejado.";

            if (percentual >= 90)
                return "Cuidado! Você está próximo do limite do orçamento.";

            return "Ótimo! Seus gastos estão sob controle.";
        }
    }
}
