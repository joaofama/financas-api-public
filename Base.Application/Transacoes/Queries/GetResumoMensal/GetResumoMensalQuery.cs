using Base.Application.Transacoes.Responses;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetResumoMensal
{
    public record GetResumoMensalQuery(Guid UsuarioUuid, int Ano, int Mes) : IRequest<ResumoMensalResponse>;
}
