using Base.Application.Usuarios.Services;
using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Usuarios.Commands.CriarUsuario
{
    public class CriarUsuarioCommandHandler : IRequestHandler<CriarUsuarioCommand, Guid>
    {
        private readonly IUsuarioWriteRepository _usuarioRepo;
        private readonly ICategoriaWriteRepository _categoriaRepo; 
        private readonly ICategoriaPadraoService _categoriaPadraoService;
        private readonly IUnitOfWork _uow;
        private readonly IPasswordEncryptor _encryptor;

        public CriarUsuarioCommandHandler(
            IUsuarioWriteRepository usuarioRepo,
            ICategoriaWriteRepository categoriaRepo,
            ICategoriaPadraoService categoriaPadraoService,
            IUnitOfWork uow,
            IPasswordEncryptor encryptor)
        {
            _usuarioRepo = usuarioRepo;
            _categoriaRepo = categoriaRepo;
            _categoriaPadraoService = categoriaPadraoService;
            _uow = uow;
            _encryptor = encryptor;
        }

        public async Task<Guid> Handle(CriarUsuarioCommand cmd, CancellationToken ct)
        {
            // Inicia Transação
            await _uow.BeginTransactionAsync();

            // ==========================================================
            // PASSO 1: CRIAR E SALVAR O USUÁRIO
            // ==========================================================
            var email = cmd.Email;
            var senha = _encryptor.Encrypt(cmd.Senha);
            var usuario = new Usuario(cmd.Nome, email, senha);

            await _usuarioRepo.AddAsync(usuario);
            await _uow.CommitAsync();

            // ==========================================================
            // PASSO 2: GERAR E SALVAR CATEGORIAS
            // ==========================================================

            // Agora usuario.Id tem valor (não é mais 0)
            var categoriasIniciais = _categoriaPadraoService.GerarCategoriasPadrao(usuario.Id);

            // Adiciona a lista (EF Core identifica Pai e Filhos automaticamente)
            await _categoriaRepo.AdicionarRangeAsync(categoriasIniciais);

            // COMMIT FINAL:
            // Salva todas as categorias e subcategorias no banco.
            await _uow.CommitAsync();

            return usuario.Uuid;            
        }
    }
}