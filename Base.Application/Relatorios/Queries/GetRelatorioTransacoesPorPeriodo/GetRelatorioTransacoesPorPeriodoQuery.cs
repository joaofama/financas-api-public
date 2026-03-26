using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioTransacoesPorPeriodo;

public record GetRelatorioTransacoesPorPeriodoQuery(DateTime Inicio, DateTime Fim, Guid UsuarioUuid)
    : IRequest<GetRelatorioTransacoesResponse>;

public record GetRelatorioTransacoesResponse(byte[] Conteudo, string NomeArquivo);