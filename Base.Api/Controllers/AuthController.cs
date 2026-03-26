using Base.Api.Requests.Usuarios;
using Base.Application.Usuarios.Commands.CriarUsuario;
using Base.Application.Usuarios.Commands.Login;
using Base.Application.Usuarios.Commands.RecuperarSenha;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]    
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] CriarUsuarioRequest request)
        {
            var command = new CriarUsuarioCommand(
                request.Nome,
                request.Email,
                request.Senha                
            );

            var uuid = await _mediator.Send(command);

            return Ok(new { Id = uuid });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {            
            var command = new LoginCommand(request.Email, request.Senha);           
            var result = await _mediator.Send(command);
            return Ok(result); 
        }

        [HttpPost("recuperar-senha")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> RecuperarSenha(
            [FromBody] RecuperarSenhaRequest request)
        {
            await _mediator.Send(new RecuperarSenhaCommand(request.Email));
            return NoContent();
        }        
    }
}
