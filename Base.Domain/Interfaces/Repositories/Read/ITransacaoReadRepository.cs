using Base.CrossCutting.Shared.Pagination;
using Base.Domain.ReadModels.Transacoes;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface ITransacaoReadRepository
    {
        Task<PagedResult<TransacaoReadModel>> GetByPeriodoAsync(Guid usuarioUuid,  DateTime? inicio, DateTime? fim, string? tipo, PaginationParams pagination);

        Task<PagedResult<TransacaoReadModel>> GetByMesAnoAsync(Guid usuarioUuid, DateTime dataInicio, DateTime dataFim, string? busca, PaginationParams pagination);

        Task<TransacaoReadModel?> GetByUuidAsync(Guid usuarioUuid,  Guid transacaoUuid);

        Task<decimal> GetSaldoInicialAsync(Guid usuarioUuid, int ano, int mes);
        
        Task<(decimal TotalEntradas, decimal TotalSaidas)> GetResumoMensalAsync(Guid usuarioUuid, int ano, int mes);

    }
}

