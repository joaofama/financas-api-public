using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;

namespace Base.Domain.Interfaces.Repositories.Write
{
    public interface IOrcamentoWriteRepository
    {
        Task AddAsync(Orcamento orcamento);
        Task UpdateAsync(Orcamento orcamento);
        Task DeleteAsync(Orcamento orcamento);
        Task<Orcamento?> GetByUuidAsync(Guid uuid);
        Task<bool> ExistsAsync(IQuerySpecification<Orcamento> specification);
    }
}
