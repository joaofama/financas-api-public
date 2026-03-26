using Base.Domain.Interfaces.Integrity;
using Base.Domain.Specifications.Core;

namespace Base.Domain.Specifications.CategoriaSpecs
{
    public class CategoriaPodeSerExcluidaSpec
        : IBusinessSpecification<Guid>
    {
        private readonly ICategoriaIntegrity _checker;

        public CategoriaPodeSerExcluidaSpec(ICategoriaIntegrity checker)
        {
            _checker = checker;
        }

        public async Task<bool> IsSatisfiedBy(Guid categoriaUuid)
        {
            if (await _checker.PossuiCategoriasFilhasAsync(categoriaUuid))
                return false;

            if (await _checker.PossuiTransacoesAsync(categoriaUuid))
                return false;

            if (await _checker.PossuiOrcamentosAsync(categoriaUuid))
                return false;

            if (await _checker.PossuiDespesasFixasAsync(categoriaUuid))
                return false;

            return true;
        }
    }
}
