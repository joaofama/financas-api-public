using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Microsoft.EntityFrameworkCore;


namespace Base.Infrastructure.Persistence.Write.EF.Repositories
{
    public class TransacaoWriteRepository : ITransacaoWriteRepository
    {
        private readonly AppDbContext _context;

        public TransacaoWriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transacao transacao)
            => await _context.Transacoes.AddAsync(transacao);

        public Task UpdateAsync(Transacao transacao)
        {
            _context.Transacoes.Update(transacao);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Transacao transacao)
        {
            _context.Transacoes.Remove(transacao);
            return Task.CompletedTask;
        }

        public async Task<Transacao?> GetByUuidAsync(Guid uuid)
            => await _context.Transacoes
                .FirstOrDefaultAsync(x => x.Uuid == uuid);
    }

}

