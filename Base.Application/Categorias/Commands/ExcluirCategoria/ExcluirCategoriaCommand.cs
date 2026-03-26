using MediatR;

namespace Base.Application.Categorias.Commands.ExcluirCategoria
{
    public record ExcluirCategoriaCommand(Guid CategoriaUuid)
            : IRequest<bool>;
}
