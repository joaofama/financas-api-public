using MediatR;

namespace Base.Application.Categorias.Commands.AtualizarCategoria
{
    public record AtualizarCategoriaCommand(
            Guid CategoriaUuid,
            string Nome,
            string Icone
        ) : IRequest<bool>;
}
