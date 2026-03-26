using Base.CrossCutting.Shared.Pagination;
using Base.Domain.ReadModels.DespesasFixas;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface IDespesaFixaReadRepository
    {
        Task<PagedResult<DespesaFixaReadModel>> GetByUsuarioAsync(Guid usuarioUuid, PaginationParams pagination);

        Task<DespesaFixaReadModel?> GetByUuidAsync(Guid usuarioUuid,  Guid despesaUuid);
    }
}
