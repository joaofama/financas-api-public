using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.Core;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Persistence.Write.EF.Repositories
{
    public class OrcamentoWriteRepository : IOrcamentoWriteRepository
    {
        private readonly AppDbContext _context;

        public OrcamentoWriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Orcamento orcamento)
        {
            await _context.Orcamentos.AddAsync(orcamento);
        }

        public Task UpdateAsync(Orcamento orcamento)
        {
            _context.Orcamentos.Update(orcamento);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Orcamento orcamento)
        {
            _context.Orcamentos.Remove(orcamento);
            return Task.CompletedTask;
        }

        public async Task<Orcamento?> GetByUuidAsync(Guid uuid)
        {
            return await _context.Orcamentos
                .FirstOrDefaultAsync(o => o.Uuid == uuid);
        }

        public async Task<bool> ExistsAsync(
            IQuerySpecification<Orcamento> specification)
        {
            return await _context.Orcamentos
                .AnyAsync(specification.ToExpression());
        }
    }
}

