using Base.Api.Requests.Usuarios;
using Base.Application.Usuarios.Commands.AtualizarFotoPerfil;
using Base.Application.Usuarios.Commands.AtualizarSenha;
using Base.Application.Usuarios.Commands.AtualizarUsuario;
using Base.Application.Usuarios.Queries.GetAllUsuarios;
using Base.Application.Usuarios.Queries.GetUsuarioByUuid;
using Base.Application.Usuarios.Queries.GetUsuarioPerfil;
using Base.Application.Usuarios.Queries.GetUsuariosByNome;
using Base.CrossCutting.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/usuarios")]
    public class UsuariosController : BaseController // ✅ Herança aplicada aqui
    {
        private readonly IMediator _mediator;
        
        public UsuariosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("perfil/foto")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadFoto([FromForm] UploadFotoPerfilRequest request)
        {
            if (request.Foto == null || request.Foto.Length == 0)
                return BadRequest("Arquivo não informado.");

            await using var stream = request.Foto.OpenReadStream();

            // Uso limpo do UsuarioUuid
            await _mediator.Send(new AtualizarUsuarioFotoCommand(
                UsuarioUuid,
                stream,
                Path.GetExtension(request.Foto.FileName)
            ));

            return NoContent();
        }

        [HttpGet("perfil")]
        public async Task<IActionResult> GetPerfil()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            // Uso limpo do UsuarioUuid
            var result = await _mediator.Send(new GetUsuarioPerfilQuery(UsuarioUuid, baseUrl));

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> AtualizarPerfil(AtualizarUsuarioRequest request)
        {
            // Uso limpo do UsuarioUuid
            await _mediator.Send(new AtualizarUsuarioCommand(
                UsuarioUuid,
                request.Nome,
                request.Email,
                request.SaldoInicial
            ));

            return NoContent();
        }

        [HttpPut("senha")]
        public async Task<IActionResult> AlterarSenha(AtualizarUsuarioSenhaRequest request)
        {
            // Uso limpo do UsuarioUuid
            await _mediator.Send(new AtualizarUsuarioSenhaCommand(
                UsuarioUuid,
                request.SenhaAtual,
                request.NovaSenha
            ));

            return NoContent();
        }

        // Endpoint para pegar o usuário logado pelo token
        [HttpGet]
        public async Task<IActionResult> GetByUuid()
        {
            // Uso limpo do UsuarioUuid
            var result = await _mediator.Send(new GetUsuarioByUuidQuery(UsuarioUuid));

            if (result == null) return NotFound();

            return Ok(result);
        }

        // ==========================================================
        // Endpoints que NÃO dependem do usuário logado (Administrativos ou Gerais)
        // Mantidos iguais, pois não usavam o ID do token para filtro
        // ==========================================================

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(
                new GetAllUsuariosQuery(new PaginationParams(page, pageSize)));

            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByName(
            [FromQuery] string? nome,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(
                new GetUsuariosByNomeQuery(nome, new PaginationParams(page, pageSize)));

            return Ok(result);
        }
    }
}