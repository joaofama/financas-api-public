using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioEvolucaoFinanceira
{
    public record GetRelatorioEvolucaoFinanceiraQuery(int Ano, Guid UsuarioUuid)
        : IRequest<GetRelatorioEvolucaoFinanceiraResponse>;

    public record GetRelatorioEvolucaoFinanceiraResponse(byte[] Conteudo, string NomeArquivo);
}
