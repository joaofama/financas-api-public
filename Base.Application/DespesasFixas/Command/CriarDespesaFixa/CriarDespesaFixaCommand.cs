using MediatR;

namespace Base.Application.DespesasFixas.Command.CriarDespesaFixa
{
    public record CriarDespesaFixaCommand(
        Guid UsuarioUuid,
        Guid CategoriaUuid,
        decimal Valor,
        int DiaVencimento        
    ) : IRequest<Guid>;

}
