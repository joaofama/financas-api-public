using Base.CrossCutting.Shared.Pagination;
using Base.Domain.ReadModels.Categorias;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface ICategoriaReadRepository
    {
        Task<CategoriaReadModel?> GetByUuidAsync(Guid uuid);
        Task<PagedResult<CategoriaReadModel>> GetByUsuarioAsync(Guid usuarioUuid, PaginationParams pagination);
        Task<IEnumerable<CategoriaReadModel>> GetAllByUsuarioAsync(Guid usuarioUuid);        
        Task<PagedResult<CategoriaReadModel>> SearchByNomeAsync(Guid usuarioUuid, string? nome, PaginationParams pagination);
        Task<IEnumerable<CategoriaTreeReadModel>> GetTreeAsync(Guid usuarioUuid, string? tipo);        
    }
}


