using Base.CrossCutting.Shared.Pagination;
using Base.Domain.ReadModels.Usuarios;

namespace Base.Domain.Interfaces.Repositories.Read
{
    /// <summary>
    /// Contrato de leitura para consultas de usuário.
    /// Implementado pela camada Infrastructure.
    /// Retorna ReadModels definidos no Domain.
    /// </summary>
    public interface IUsuarioReadRepository
    {
        Task<UsuarioReadModel?> GetByUuidAsync(Guid uuid);
        Task<UsuarioAuthReadModel?> GetAuthByEmailAsync(string email);
        Task<PagedResult<UsuarioReadModel>> GetAllAsync(PaginationParams pagination);
        Task<PagedResult<UsuarioReadModel>> SearchByNomeAsync(string? nome,  PaginationParams pagination);

        Task<UsuarioPerfilReadModel?> GetPerfilAsync(Guid usuarioUuid);

    }
}
