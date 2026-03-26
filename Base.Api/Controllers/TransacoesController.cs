using Base.Api.Requests.Transacoes;
using Base.Application.Transacoes.Commands.AtualizarTransacao;
using Base.Application.Transacoes.Commands.CriarTransacao;
using Base.Application.Transacoes.Commands.ExcluirTransacao;
using Base.Application.Transacoes.Queries.GetResumoMensal;
using Base.Application.Transacoes.Queries.GetTransacaoByUuid;
using Base.Application.Transacoes.Queries.GetTransacoesMensal;
using Base.Application.Transacoes.Queries.GetTransacoesPorPeriodo;
using Base.CrossCutting.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/transacoes")]
    public class TransacoesController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        public TransacoesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CriarTransacaoRequest req)
        {
            // UsuarioUuid herdado de BaseController
            var uuid = await _mediator.Send(new CriarTransacaoCommand(UsuarioUuid, req.CategoriaUuid, req.Valor, req.Data, req.Tipo, req.Descricao));
            return Ok(new { Uuid = uuid });
        }

        [HttpPut("{uuid}")]
        public async Task<IActionResult> Update(Guid uuid, [FromBody] AtualizarTransacaoRequest req)
        {
            var success = await _mediator.Send(new AtualizarTransacaoCommand(uuid, req.CategoriaUuid, req.Valor, req.Data, req.Tipo, req.Descricao));
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{uuid}")]
        public async Task<IActionResult> Delete(Guid uuid)
        {
            var success = await _mediator.Send(new ExcluirTransacaoCommand(uuid));
            return success ? NoContent() : NotFound();
        }

        [HttpGet("periodo")]
        public async Task<IActionResult> Get(
            [FromQuery] DateTime? inicio,
            [FromQuery] DateTime? fim,
            [FromQuery] string? tipo,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var pagination = new PaginationParams(page, pageSize);

            // UsuarioUuid herdado de BaseController
            var result = await _mediator.Send(
                new GetTransacoesPorPeriodoQuery(
                    UsuarioUuid,
                    inicio,
                    fim,
                    tipo,
                    pagination
                )
            );

            return Ok(result);
        }

        [HttpGet("mensal")]
        public async Task<IActionResult> GetMensal(
            [FromQuery] int ano,
            [FromQuery] int mes,
            [FromQuery] string? busca = null, 
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var pagination = new PaginationParams(page, pageSize);

            // UsuarioUuid herdado de BaseController
            var result = await _mediator.Send(
                new GetTransacoesMensalQuery(UsuarioUuid, ano, mes, busca, pagination)
            );

            return Ok(result);
        }

        [HttpGet("mensal/resumo")]
        public async Task<IActionResult> GetResumoMensal([FromQuery] int ano, [FromQuery] int mes)
        {
            // UsuarioUuid herdado de BaseController
            var result = await _mediator.Send(new GetResumoMensalQuery(UsuarioUuid, ano, mes));

            return Ok(result);
        }

        [HttpGet("{uuid}")]
        public async Task<IActionResult> GetByUuid(Guid uuid)
        {
            // UsuarioUuid herdado de BaseController
            var transacao = await _mediator.Send(
                new GetTransacaoByUuidQuery(UsuarioUuid, uuid)
            );

            if (transacao == null)
                return NotFound();

            return Ok(transacao);
        }
    }
}