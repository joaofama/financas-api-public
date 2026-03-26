using Base.Api.Requests.Categorias;
using Base.Application.Categorias.Commands.AtualizarCategoria;
using Base.Application.Categorias.Commands.CriarCategoria;
using Base.Application.Categorias.Commands.ExcluirCategoria;
using Base.Application.Categorias.Queries.GetCategoriaByUuid;
using Base.Application.Categorias.Queries.GetCategoriasByUsuario;
using Base.Application.Categorias.Queries.GetCategoriaTree;
using Base.Application.Categorias.Queries.GetCategoriaTreeGrouped;
using Base.Application.Categorias.Queries.SearchCategorias;
using Base.CrossCutting.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/categorias")]
    public class CategoriasController : BaseController // ✅ Herança aplicada
    {
        private readonly IMediator _mediator;

        // ✅ Injeção explícita mantida conforme solicitado
        public CategoriasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CriarCategoriaRequest req)
        {
            // Uso limpo da propriedade UsuarioUuid
            var id = await _mediator.Send(new CriarCategoriaCommand(
                req.Nome,
                req.Tipo,
                req.Icone,
                UsuarioUuid,
                req.CategoriaPaiUuid
            ));

            return Ok(new { Id = id });
        }

        [HttpPut("{uuid}")]
        public async Task<IActionResult> Update(Guid uuid, [FromBody] AtualizarCategoriaRequest req)
        {
            var ok = await _mediator.Send(
                new AtualizarCategoriaCommand(uuid, req.Nome, req.Icone)
            );

            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{uuid}")]
        public async Task<IActionResult> Delete(Guid uuid)
        {
            var ok = await _mediator.Send(new ExcluirCategoriaCommand(uuid));

            if (!ok) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Retorna categoria por UUID.
        /// Endpoint unitário – não utiliza paginação.
        /// </summary>        
        [HttpGet("{uuid}")]
        public async Task<IActionResult> GetByUuid(Guid uuid)
        {
            var categoria = await _mediator.Send(
                new GetCategoriaByUuidQuery(uuid));

            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }


        /// <summary>
        /// Lista categorias do usuário.
        /// Paginação obrigatória.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(new GetCategoriasByUsuarioQuery(
                UsuarioUuid,
                new PaginationParams(page, pageSize))
            );

            return Ok(result);
        }


        /// <summary>
        /// Pesquisa categorias do usuário por nome.
        /// Paginação obrigatória.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? nome,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(
                new SearchCategoriasQuery(
                    UsuarioUuid,
                    nome,
                    new PaginationParams(page, pageSize)
                )
            );

            return Ok(result);
        }


        /// <summary>
        /// Retorna árvore de categorias (paginação nos nós raiz).
        /// </summary>
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree(
            [FromQuery] string? tipo,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            string? tipoChar = null;
            if (!string.IsNullOrWhiteSpace(tipo))
                tipoChar = tipo[0].ToString().ToUpperInvariant();

            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(
                new GetCategoriaTreeQuery(
                    UsuarioUuid,
                    tipoChar,
                    new PaginationParams(page, pageSize)
                )
            );

            return Ok(result);
        }

        /// <summary>
        /// Retorna árvore completa de categorias,
        /// separada em despesas e receitas.
        /// Sem paginação.
        /// </summary>
        [HttpGet("tree-grouped")]
        public async Task<IActionResult> GetTreeGrouped()
        {
            // Uso limpo da propriedade UsuarioUuid
            var result = await _mediator.Send(new GetCategoriaTreeGroupedQuery(UsuarioUuid));

            return Ok(result);
        }
    }
}