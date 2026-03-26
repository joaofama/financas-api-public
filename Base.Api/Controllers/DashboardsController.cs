using Base.Application.Dashboards.Queries.GetDashboardCategoriasMensal;
using Base.Application.Dashboards.Queries.GetDashboardComparativoAnual;
using Base.Application.Dashboards.Queries.GetDashboardDespesasFixas;
using Base.Application.Dashboards.Queries.GetDashboardOrcamentoMensal;
using Base.Application.Transacoes.Queries.GetResumoMensal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/dashboard")]
    public class DashboardsController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        public DashboardsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("mensal/resumo")]
        public async Task<IActionResult> GetResumoMensal(
            [FromQuery] int ano,
            [FromQuery] int mes)
        {
            // Uso limpo da propriedade UsuarioUuid
            var resumo = await _mediator.Send(new GetResumoMensalQuery(UsuarioUuid, ano, mes));

            return Ok(new
            {
                saldoInicial = resumo.SaldoInicial,
                totalReceitas = resumo.Receitas,
                totalDespesas = resumo.Despesas,
                saldoAtual = resumo.SaldoFinal
            });
        }

        [HttpGet("mensal/categorias")]
        public async Task<IActionResult> GetCategoriasMensal([FromQuery] int ano, [FromQuery] int mes)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(new GetDashboardCategoriasMensalQuery(UsuarioUuid, ano, mes));

            return Ok(result);
        }

        [HttpGet("comparativo-anual")]
        public async Task<IActionResult> GetComparativoAnual([FromQuery] int ano)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(new GetDashboardComparativoAnualQuery(UsuarioUuid, ano));

            return Ok(result);
        }

        [HttpGet("despesas-fixas")]
        public async Task<IActionResult> GetDespesasFixas()
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(new GetDashboardDespesasFixasQuery(UsuarioUuid));

            return Ok(result);
        }

        [HttpGet("mensal/orcamentos")]
        public async Task<IActionResult> GetMensal([FromQuery] int ano, [FromQuery] int mes)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(
                new GetDashboardOrcamentoMensalQuery(UsuarioUuid, ano, mes)
            );

            return Ok(result);
        }
    }
}