using Base.Application.Transacoes.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetResumoMensal
{
    public class GetResumoMensalQueryHandler : IRequestHandler<GetResumoMensalQuery, ResumoMensalResponse>
    {
        private readonly ITransacaoReadRepository _transacaoRepo;        

        public GetResumoMensalQueryHandler(ITransacaoReadRepository transacaoRepo,  IUsuarioReadRepository usuarioRepo)
        {
            _transacaoRepo = transacaoRepo;            
        }

        public async Task<ResumoMensalResponse> Handle(
            GetResumoMensalQuery request,
            CancellationToken cancellationToken)
        {
            // 1️⃣ Saldo inicial (saldo cadastro + movimentações anteriores)
            var saldoInicial = await _transacaoRepo.GetSaldoInicialAsync(request.UsuarioUuid, request.Ano, request.Mes);

            // 2️⃣ Totais do mês
            var resumo = await _transacaoRepo.GetResumoMensalAsync(request.UsuarioUuid, request.Ano, request.Mes);

            return new ResumoMensalResponse
            {
                SaldoInicial = saldoInicial,
                Receitas = resumo.TotalEntradas,
                Despesas = resumo.TotalSaidas                
            };
        }
    }
}
