using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.Core;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Persistence.Write.EF.Repositories
{
    public class CategoriaWriteRepository : ICategoriaWriteRepository
    {
        private readonly AppDbContext _context;

        public CategoriaWriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Categoria categoria)
            => await _context.Categorias.AddAsync(categoria);

        public Task UpdateAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Categoria categoria)
        {
            _context.Categorias.Remove(categoria);
            return Task.CompletedTask;
        }

        public async Task<Categoria?> GetByUuidAsync(Guid uuid)
            => await _context.Categorias.FirstOrDefaultAsync(x => x.Uuid == uuid);

        public async Task<bool> ExistsAsync(Specification<Categoria> spec)
        {
            return await _context.Categorias.AnyAsync(spec.ToExpression());
        }

        public async Task AdicionarRangeAsync(IEnumerable<Categoria> categorias)
        {
            await _context.Categorias.AddRangeAsync(categorias);
        }
    }
}
