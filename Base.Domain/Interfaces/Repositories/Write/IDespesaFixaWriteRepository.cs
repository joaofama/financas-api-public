using Base.Domain.Aggregates;

namespace Base.Domain.Interfaces.Repositories.Write
{
    public interface IDespesaFixaWriteRepository
    {
        Task AddAsync(DespesaFixa despesa);
        Task UpdateAsync(DespesaFixa despesa);
        Task DeleteAsync(DespesaFixa despesa);
        Task<DespesaFixa?> GetByUuidAsync(Guid uuid);
    }
}
