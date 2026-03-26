using Microsoft.AspNetCore.Mvc;

namespace Base.Api.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        // Propriedade protegida: só os controllers filhos enxergam
        protected Guid UsuarioUuid
        {
            get
            {
                var uuidClaim = User.FindFirst("uuid")?.Value;

                if (string.IsNullOrEmpty(uuidClaim))
                {
                    // Retorna um Guid vazio ou lança exceção, dependendo da sua regra.
                    // Como você usa [Authorize], teoricamente nunca deve chegar nulo aqui.
                    throw new UnauthorizedAccessException("Token inválido: Claim 'uuid' não encontrada.");
                }

                return Guid.Parse(uuidClaim);
            }
        }
    }
}