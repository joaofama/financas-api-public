using Base.Application.Dashboards.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Dashboards.Queries.GetDashboardOrcamentoMensal
{
    public class GetDashboardOrcamentoMensalQueryHandler
        : IRequestHandler<GetDashboardOrcamentoMensalQuery, DashboardOrcamentoMensalResponse>
    {
        private readonly IOrcamentoReadRepository _repository;
        private readonly IOrcamentoDomainService _domain;

        public GetDashboardOrcamentoMensalQueryHandler(
            IOrcamentoReadRepository repository,
            IOrcamentoDomainService domain)
        {
            _repository = repository;
            _domain = domain;
        }

        public async Task<DashboardOrcamentoMensalResponse> Handle(
            GetDashboardOrcamentoMensalQuery request,
            CancellationToken cancellationToken)
        {
            // ============================================================
            // 1️⃣ RESUMO
            // ============================================================
            var resumo = await _repository.GetResumoMensalAsync(
                request.UsuarioUuid,
                request.Ano,
                request.Mes
            );

            var saldoReal = resumo.ReceitasReal - resumo.GastosReal;
            var saldoPrevisto = resumo.ReceitasPrevisto - resumo.GastosPrevisto;

            var percentualComprometido =
                resumo.GastosPrevisto == 0
                    ? 0
                    : Math.Round(
                        (resumo.GastosReal / resumo.GastosPrevisto) * 100,
                        2
                    );

            // ============================================================
            // 2️⃣ CATEGORIAS
            // ============================================================
            var categorias = await _repository.GetCategoriasMensalAsync(
                request.UsuarioUuid,
                request.Ano,
                request.Mes
            );

            var categoriasResponse = categorias.Select(c =>
            {
                var percentual = _domain.CalcularPercentual(
                    c.ValorPrevisto,
                    c.ValorGasto
                );

                return new DashboardOrcamentoCategoriaResponse
                {
                    CategoriaUuid = c.CategoriaUuid,
                    Nome = c.Nome,
                    Icone = c.Icone,
                    Tipo = c.Tipo,

                    ValorPrevisto = c.ValorPrevisto,
                    ValorGasto = c.ValorGasto,

                    SaldoRestante = c.ValorPrevisto - c.ValorGasto,
                    PercentualConsumido = percentual,

                    Status = _domain
                        .CalcularStatus(c.ValorPrevisto, c.ValorGasto)
                        .ToString()
                };
            }).ToList();

            // ============================================================
            // 3️⃣ INSIGHTS
            // ============================================================
            var insights = _domain.GerarInsights(categorias);

            // ============================================================
            // 4️⃣ RESPONSE FINAL
            // ============================================================
            return new DashboardOrcamentoMensalResponse
            {
                Resumo = new DashboardOrcamentoResumoResponse
                {
                    // 🔹 Receitas
                    ReceitasReal = resumo.ReceitasReal,
                    ReceitasPrevisto = resumo.ReceitasPrevisto,
                    ReceitasRestante = resumo.ReceitasPrevisto - resumo.ReceitasReal,
                    ReceitasPercentual = _domain.CalcularPercentual(
                        resumo.ReceitasPrevisto,
                        resumo.ReceitasReal
                    ),

                    // 🔹 Gastos
                    GastosReal = resumo.GastosReal,
                    GastosPrevisto = resumo.GastosPrevisto,
                    GastosRestante = resumo.GastosPrevisto - resumo.GastosReal,
                    GastosPercentual = percentualComprometido,

                    // 🔹 Saldo
                    SaldoReal = saldoReal,
                    SaldoPrevisto = saldoPrevisto,
                    SaldoRestante = saldoPrevisto,
                    SaldoPercentual = _domain.CalcularPercentual(
                        saldoPrevisto,
                        saldoReal
                    ),

                    // 🔹 Status geral
                    PercentualComprometido = percentualComprometido,
                    MensagemComprometimento =
                        _domain.ObterMensagemComprometimento(percentualComprometido)
                },

                Categorias = categoriasResponse,
                Insights = insights
            };
        }
    }
}
