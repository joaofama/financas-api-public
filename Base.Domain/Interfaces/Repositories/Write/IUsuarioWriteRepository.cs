using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;

namespace Base.Domain.Interfaces.Repositories.Write
{
    /// <summary>
    /// Repositório de escrita do agregado Usuario.
    /// Implementado na Infrastructure (ex: EF).
    /// </summary>
    public interface IUsuarioWriteRepository
    {
        Task AddAsync(Usuario usuario);
        Task UpdateAsync(Usuario usuario);
        Task DeleteAsync(Usuario usuario);
        Task<Usuario?> GetByUuidAsync(Guid uuid);
        Task<bool> ExistsAsync(Specification<Usuario> spec);        
    }
}
