using Base.Domain.Aggregates;

namespace Base.Domain.Interfaces.Repositories.Write
{
    public interface ITransacaoWriteRepository
    {
        Task AddAsync(Transacao transacao);
        Task UpdateAsync(Transacao transacao);
        Task DeleteAsync(Transacao transacao);
        Task<Transacao?> GetByUuidAsync(Guid uuid);
    }
}