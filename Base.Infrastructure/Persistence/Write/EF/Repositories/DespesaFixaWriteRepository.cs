using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Persistence.Write.EF.Repositories
{
    public class DespesaFixaWriteRepository
        : IDespesaFixaWriteRepository
    {
        private readonly AppDbContext _context;

        public DespesaFixaWriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DespesaFixa despesa)
            => await _context.Set<DespesaFixa>().AddAsync(despesa);

        public Task UpdateAsync(DespesaFixa despesa)
        {
            _context.Set<DespesaFixa>().Update(despesa);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(DespesaFixa despesa)
        {
            _context.Set<DespesaFixa>().Remove(despesa);
            return Task.CompletedTask;
        }

        public async Task<DespesaFixa?> GetByUuidAsync(Guid uuid)
            => await _context.Set<DespesaFixa>()
                .FirstOrDefaultAsync(x => x.Uuid == uuid);
    }

}
