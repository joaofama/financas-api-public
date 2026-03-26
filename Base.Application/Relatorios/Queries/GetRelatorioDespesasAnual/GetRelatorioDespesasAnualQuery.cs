using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioDespesasAnual
{
    public record GetRelatorioDespesasAnualQuery(int Ano, Guid UsuarioUuid)
    : IRequest<GetRelatorioDespesasAnualResponse>;

    public record GetRelatorioDespesasAnualResponse(byte[] Conteudo, string NomeArquivo);
}
