using Base.Application.Categorias.Responses;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaByUuid
{
    public record GetCategoriaByUuidQuery(Guid CategoriaUuid)
        : IRequest<CategoriaResponse?>;
}
