using Base.Application.Auth;
using Base.Application.Usuarios.Responses;
using Base.Application.Usuarios.Services;
using Base.CrossCutting.Shared.Profile;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;
using Microsoft.Extensions.Options;

namespace Base.Application.Usuarios.Commands.Login
{
    public class LoginCommandHandler
        : IRequestHandler<LoginCommand, LoginResponse?>
    {
        private readonly IUsuarioReadRepository _readRepo;
        private readonly IPasswordEncryptor _encryptor;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly ProfilePicturesOptions _options;

        public LoginCommandHandler(
            IUsuarioReadRepository readRepo,
            IPasswordEncryptor encryptor,
            IJwtTokenGenerator tokenGenerator,
            IOptions<ProfilePicturesOptions> options)
        {
            _readRepo = readRepo;
            _encryptor = encryptor;
            _tokenGenerator = tokenGenerator;
            _options = options.Value;
        }

        public async Task<LoginResponse?> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var authUser = await _readRepo.GetAuthByEmailAsync(request.Email);

            if (authUser is null)
                throw new DomainException("E-mail ou senha inválidos!");

            var senhaCriptografada =
                _encryptor.Encrypt(request.Senha);

            if (senhaCriptografada != authUser.Senha)
                throw new DomainException("E-mail ou senha inválidos!");

            var jwt = _tokenGenerator.GenerateToken(
                authUser.Uuid,
                authUser.Nome
            );

            return new LoginResponse
            {
                Token = jwt.AccessToken,
                Uuid = authUser.Uuid,
                Nome = authUser.Nome                
            };
        }
    }
}
