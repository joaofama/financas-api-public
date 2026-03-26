using Base.Domain.Aggregates;

namespace Base.Domain.Interfaces.Services
{
    public interface ICategoriaPadraoService
    {
        /// <summary>
        /// Gera a lista de categorias e subcategorias padrão para um novo usuário.
        /// </summary>
        /// <param name="usuarioId">ID do usuário recém-criado.</param>
        /// <returns>Lista de categorias prontas para serem persistidas.</returns>
        IEnumerable<Categoria> GerarCategoriasPadrao(int usuarioId);
    }
}