using Base.Application.Usuarios.Queries.GetUsuarioPerfil;
using Base.Application.Usuarios.Responses;
using Base.CrossCutting.Shared.Profile;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;
using Microsoft.Extensions.Options;

namespace Base.Application.Usuarios.Queries.GetPerfil
{
    public class GetUsuarioPerfilQueryHandler
        : IRequestHandler<GetUsuarioPerfilQuery, UsuarioPerfilResponse>
    {
        private readonly IUsuarioReadRepository _repository;
        private readonly ProfilePicturesOptions _options;

        public GetUsuarioPerfilQueryHandler(
            IUsuarioReadRepository repository,
            IOptions<ProfilePicturesOptions> options)
        {
            _repository = repository;
            _options = options.Value;
        }

        public async Task<UsuarioPerfilResponse> Handle(
            GetUsuarioPerfilQuery request,
            CancellationToken cancellationToken)
        {
            var perfil = await _repository.GetPerfilAsync(request.UsuarioUuid)
                ?? throw new Exception("Usuário não encontrado.");

            string? fotoPerfilUrl = null;

            if (!string.IsNullOrWhiteSpace(perfil.FotoPerfilNome))
            {
                // 🔒 Garante que só o nome do arquivo seja usado
                var fileName = Path.GetFileName(perfil.FotoPerfilNome);

                fotoPerfilUrl =
                    $"{request.BaseUrl.TrimEnd('/')}" +
                    $"{_options.BaseUrl.TrimEnd('/')}" +
                    $"/{fileName}";
            }

            return new UsuarioPerfilResponse
            {
                Uuid = perfil.Uuid,
                Nome = perfil.Nome,
                Email = perfil.Email,
                SaldoInicial = perfil.SaldoInicial,
                DataCadastro = perfil.DataCadastro,
                FotoPerfilUrl = fotoPerfilUrl
            };
        }
    }
}
