using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioOrcamentoAnual
{
    public record GetRelatorioOrcamentoAnualQuery(int Ano, Guid UsuarioUuid)
        : IRequest<GetRelatorioOrcamentoAnualResponse>;

    public record GetRelatorioOrcamentoAnualResponse(byte[] Conteudo, string NomeArquivo);
}
