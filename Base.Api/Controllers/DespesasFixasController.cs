using Base.Api.Requests.DespesasFixas;
using Base.Application.DespesasFixas.Command.CriarDespesaFixa;
using Base.Application.DespesasFixas.Commands.AtualizarDespesaFixa;
using Base.Application.DespesasFixas.Commands.ExcluirDespesaFixa;
using Base.Application.DespesasFixas.Queries.GetDespesaFixaByUuid;
using Base.Application.DespesasFixas.Queries.GetDespesasFixas;
using Base.CrossCutting.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/despesas-fixas")]
    public class DespesasFixasController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        // ✅ Injeção explícita mantida
        public DespesasFixasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // =======================
        // CREATE
        // =======================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CriarDespesaFixaRequest req)
        {
            // Uso limpo da propriedade UsuarioUuid
            var uuid = await _mediator.Send(
                new CriarDespesaFixaCommand(
                    UsuarioUuid,
                    req.CategoriaUuid,
                    req.Valor,
                    req.DiaVencimento));

            return Ok(new { Uuid = uuid });
        }

        // =======================
        // LIST (paginação obrigatória)
        // =======================
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(
                new GetDespesasFixasQuery(
                    UsuarioUuid,
                    new PaginationParams(page, pageSize)));

            return Ok(result);
        }

        // =======================
        // GET BY UUID
        // =======================
        [HttpGet("{uuid}")]
        public async Task<IActionResult> GetByUuid(Guid uuid)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(
                new GetDespesaFixaByUuidQuery(UsuarioUuid, uuid));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // =======================
        // UPDATE
        // =======================
        [HttpPut("{uuid}")]
        public async Task<IActionResult> Update(
            Guid uuid,
            [FromBody] AtualizarDespesaFixaRequest req)
        {
            // Nota: Se o seu Command 'AtualizarDespesaFixaCommand' não exige o ID do usuário para validação,
            // mantemos como está. Caso exija no futuro, basta passar 'UsuarioUuid'.
            var success = await _mediator.Send(
                new AtualizarDespesaFixaCommand(
                    uuid,
                    req.CategoriaUuid,
                    req.Valor,
                    req.DiaVencimento));

            return success ? NoContent() : NotFound();
        }

        // =======================
        // DELETE
        // =======================
        [HttpDelete("{uuid}")]
        public async Task<IActionResult> Delete(Guid uuid)
        {
            // Nota: Mesma lógica do Update. Se o Command não pede UsuarioUuid, mantemos assim.
            var success = await _mediator.Send(
                new ExcluirDespesaFixaCommand(uuid));

            return success ? NoContent() : NotFound();
        }
    }
}