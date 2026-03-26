using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;

namespace Base.Domain.Interfaces.Repositories.Write
{
    public interface ICategoriaWriteRepository
    {
        Task AddAsync(Categoria categoria);
        Task UpdateAsync(Categoria categoria);
        Task DeleteAsync(Categoria categoria);
        Task<Categoria?> GetByUuidAsync(Guid uuid);
        Task<bool> ExistsAsync(Specification<Categoria> spec);

        Task AdicionarRangeAsync(IEnumerable<Categoria> categorias);
    }
}


