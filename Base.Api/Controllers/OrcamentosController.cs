using Base.Api.Requests.Orcamentos;
using Base.Application.Orcamentos.Commands.AtualizarOrcamento;
using Base.Application.Orcamentos.Commands.CopiarOrcamento;
using Base.Application.Orcamentos.Commands.CriarOrcamento;
using Base.Application.Orcamentos.Commands.ExcluirOrcamento;
using Base.Application.Orcamentos.Queries.GetOrcamentosMensal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/orcamentos")]
    public class OrcamentosController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        public OrcamentosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ============================================================
        // CRIAR ORÇAMENTO
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CriarOrcamentoRequest request)
        {
            // UsuarioUuid herdado de BaseController
            var id = await _mediator.Send(new CriarOrcamentoCommand(
                UsuarioUuid,
                request.CategoriaUuid,
                request.Ano,
                request.Mes,
                request.Tipo,
                request.Valor
            ));

            return Ok(new { id });
        }

        // ============================================================
        // ATUALIZAR ORÇAMENTO
        // ============================================================
        [HttpPut("{uuid}")]
        public async Task<IActionResult> Update(Guid uuid, [FromBody] AtualizarOrcamentoRequest request)
        {
            await _mediator.Send(new AtualizarOrcamentoCommand(
                uuid,
                request.CategoriaUuid,
                request.Ano,
                request.Mes,
                request.Tipo,
                request.Valor
            ));

            return NoContent();
        }

        // ============================================================
        // EXCLUIR ORÇAMENTO
        // ============================================================
        [HttpDelete("{uuid}")]
        public async Task<IActionResult> Delete(Guid uuid)
        {
            await _mediator.Send(new ExcluirOrcamentoCommand(uuid));
            return NoContent();
        }

        // ============================================================
        // COPIAR ORÇAMENTO
        // ============================================================
        [HttpPost("copiar")]
        public async Task<IActionResult> CopiarOrcamento([FromBody] CopiarOrcamentoRequest request)
        {
            await _mediator.Send(new CopiarOrcamentoCommand(
                UsuarioUuid,
                request.AnoOrigem,
                request.MesOrigem,
                request.AnoDestino,
                request.MesDestino
            ));

            return NoContent();
        }

        // ============================================================
        // LISTAGEM MENSAL
        // ============================================================
        [HttpGet("mensal")]
        public async Task<IActionResult> GetMensal(
            [FromQuery] int ano,
            [FromQuery] int mes)
        {
            var result = await _mediator.Send(
                new GetOrcamentosMensalQuery(UsuarioUuid, ano, mes)
            );

            return Ok(result);
        }
    }
}