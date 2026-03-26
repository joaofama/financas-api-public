using Base.Application.Categorias.Responses;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaTreeGrouped
{
    public record GetCategoriaTreeGroupedQuery(Guid UsuarioUuid)
        : IRequest<CategoriaTreeGroupedResponse>;
}
