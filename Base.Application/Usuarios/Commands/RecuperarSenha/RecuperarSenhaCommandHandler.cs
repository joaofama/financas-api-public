    using Base.Application.Usuarios.Services;
    using Base.Domain.Events; 
    using Base.Domain.Interfaces.Repositories.Read;
    using Base.Domain.Interfaces.Repositories.Write;
    using MassTransit; 
    using MediatR;

    namespace Base.Application.Usuarios.Commands.RecuperarSenha;

    public class RecuperarSenhaCommandHandler : IRequestHandler<RecuperarSenhaCommand>
    {
        private readonly IUsuarioReadRepository _readRepository;
        private readonly IUsuarioWriteRepository _writeRepository;
        private readonly IPasswordEncryptor _passwordEncryptor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint; // Substituído o IMediator

        public RecuperarSenhaCommandHandler(
            IUsuarioReadRepository readRepository,
            IUsuarioWriteRepository writeRepository,
            IPasswordEncryptor passwordEncryptor,
            IUnitOfWork unitOfWork,
            IPublishEndpoint publishEndpoint) // Injetando o endpoint de publicação
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
            _passwordEncryptor = passwordEncryptor;
            _unitOfWork = unitOfWork;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(RecuperarSenhaCommand request, CancellationToken cancellationToken)
        {
            // 1. Busca o usuário para validação e obtenção de dados
            var usuarioAuth = await _readRepository.GetAuthByEmailAsync(request.Email);
            if (usuarioAuth == null) return; // Silencioso por segurança

            var usuario = await _writeRepository.GetByUuidAsync(usuarioAuth.Uuid);
            if (usuario == null) return;

            // 2. Lógica de Geração de Senha Temporária
            var novaSenhaTemp = "Reset@123";
            var senhaCriptografada = _passwordEncryptor.Encrypt(novaSenhaTemp);

            usuario.AtualizarSenha(senhaCriptografada);

            // 3. Persistência em Banco de Dados
            await _unitOfWork.BeginTransactionAsync();

            await _writeRepository.UpdateAsync(usuario);

            await _unitOfWork.CommitAsync();

            // 4. Publicação na Mensageria (Assíncrono)
            // O evento agora é UsuarioSenhaTemporariaDefinida, localizado no Domain.
            // O MassTransit enviará para o RabbitMQ e a API liberará o usuário imediatamente.
            await _publishEndpoint.Publish(new UsuarioSenhaTemporariaDefinida(
                usuario.Email,
                usuario.Nome,
                novaSenhaTemp), cancellationToken);
        }
    }