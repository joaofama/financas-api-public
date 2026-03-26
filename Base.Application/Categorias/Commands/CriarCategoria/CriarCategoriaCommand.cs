using MediatR;

namespace Base.Application.Categorias.Commands.CriarCategoria
{
    public record CriarCategoriaCommand(
        string Nome,
        string Tipo,
        string Icone,
        Guid UsuarioUuid,
        Guid? CategoriaPaiUuid
    ) : IRequest<Guid>;

}
