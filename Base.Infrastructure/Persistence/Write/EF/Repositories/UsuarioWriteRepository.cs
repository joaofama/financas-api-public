using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.Core;
using Base.Infrastructure.Persistence.Write.EF.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Persistence.Write.EF.Repositories
{
    public class UsuarioWriteRepository : IUsuarioWriteRepository
    {
        private readonly AppDbContext _context;

        public UsuarioWriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
        }

        public Task UpdateAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            return Task.CompletedTask;
        }

        public async Task<Usuario?> GetByUuidAsync(Guid uuid)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(x => x.Uuid == uuid);
        }

        
        public async Task<bool> ExistsAsync(Specification<Usuario> spec)
        {
            return await _context.Usuarios.AnyAsync(spec.ToExpression());
        }

    }
}
