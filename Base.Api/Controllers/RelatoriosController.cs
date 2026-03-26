using Base.Application.Relatorios.Queries.GetRelatorioDespesasAnual;
using Base.Application.Relatorios.Queries.GetRelatorioDespesasPorPeriodo;
using Base.Application.Relatorios.Queries.GetRelatorioEvolucaoFinanceira;
using Base.Application.Relatorios.Queries.GetRelatorioOrcamentoAnual;
using Base.Application.Relatorios.Queries.GetRelatorioTransacoesPorPeriodo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/relatorios")]
    public class RelatoriosController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        public RelatoriosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("transacoes")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRelatorioTransacoes([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            // UsuarioUuid herdado de BaseController
            var response = await _mediator.Send(new GetRelatorioTransacoesPorPeriodoQuery(inicio, fim, UsuarioUuid));

            return File(response.Conteudo, "application/pdf", response.NomeArquivo);
        }

        [HttpGet("despesas-categoria")]
        public async Task<IActionResult> GetRelatorioDespesasCategoria([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            // UsuarioUuid herdado de BaseController
            var response = await _mediator.Send(new GetRelatorioDespesasPorPeriodoQuery(inicio, fim, UsuarioUuid));

            return File(response.Conteudo, "application/pdf", response.NomeArquivo);
        }

        [HttpGet("anual/{ano}")]
        public async Task<IActionResult> GetRelatorioAnual(int ano)
        {
            // UsuarioUuid herdado de BaseController
            var response = await _mediator.Send(new GetRelatorioDespesasAnualQuery(ano, UsuarioUuid));

            return File(response.Conteudo, "application/pdf", response.NomeArquivo);
        }

        [HttpGet("evolucao-financeira/{ano}")]
        public async Task<IActionResult> GetEvolucaoFinanceira(int ano)
        {
            // UsuarioUuid herdado de BaseController
            var query = new GetRelatorioEvolucaoFinanceiraQuery(ano, UsuarioUuid);
            var response = await _mediator.Send(query);

            return File(response.Conteudo, "application/pdf", response.NomeArquivo);
        }

        [HttpGet("orcamento-anual/{ano}")]
        public async Task<IActionResult> GetRelatorioOrcamentoAnual(int ano)
        {
            var response = await _mediator.Send(new GetRelatorioOrcamentoAnualQuery(ano, UsuarioUuid));
            return File(response.Conteudo, "application/pdf", response.NomeArquivo);
        }
    }
}