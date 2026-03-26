using Base.Domain.ReadModels.Orcamentos;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface IOrcamentoReadRepository
    {
        Task<OrcamentoResumoReadModel> GetResumoMensalAsync(Guid usuarioUuid, int ano, int mes);

        Task<List<OrcamentoCategoriaReadModel>> GetCategoriasMensalAsync(Guid usuarioUuid, int ano, int mes);

        Task<List<OrcamentoCopiaReadModel>> GetOrcamentosPorMesAsync(Guid usuarioUuid, int ano, int mes);

        Task<bool> ExisteOrcamentoMesAsync(Guid usuarioUuid, int ano, int mes);

        Task<List<OrcamentoListaReadModel>> GetMensalAsync(Guid usuarioUuid, int ano, int mes);

    }
}
