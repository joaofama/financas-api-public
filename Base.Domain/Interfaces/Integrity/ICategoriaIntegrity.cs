namespace Base.Domain.Interfaces.Integrity
{
    public interface ICategoriaIntegrity
    {
        Task<bool> PossuiTransacoesAsync(Guid categoriaUuid);
        Task<bool> PossuiOrcamentosAsync(Guid categoriaUuid);
        Task<bool> PossuiDespesasFixasAsync(Guid categoriaUuid);
        Task<bool> PossuiCategoriasFilhasAsync(Guid categoriaUuid);
    }
}
