using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioDespesasPorPeriodo
{
    public record GetRelatorioDespesasPorPeriodoQuery(DateTime Inicio, DateTime Fim, Guid UsuarioUuid)
        : IRequest<GetRelatorioDespesasCategoriaResponse>;

    public record GetRelatorioDespesasCategoriaResponse(byte[] Conteudo, string NomeArquivo);
}
