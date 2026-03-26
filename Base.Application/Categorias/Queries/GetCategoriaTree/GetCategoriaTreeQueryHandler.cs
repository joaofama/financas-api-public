using Base.Application.Common.Pagination;
using Base.Application.Categorias.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaTree
{

    public class GetCategoriaTreeQueryHandler
        : IRequestHandler<
            GetCategoriaTreeQuery,
            PagedResponse<CategoriaTreeResponse>>
    {
        private readonly ICategoriaReadRepository _repo;

        public GetCategoriaTreeQueryHandler(
            ICategoriaReadRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResponse<CategoriaTreeResponse>> Handle(
            GetCategoriaTreeQuery query,
            CancellationToken ct)
        {
            // 🔹 1. Busca todas categorias do usuário
            var categorias = await _repo.GetAllByUsuarioAsync(query.UsuarioUuid);

            // 🔹 2. Filtro por tipo (se existir)
            if (query.Tipo != null)
                categorias = categorias
                    .Where(c => c.Tipo == query.Tipo)
                    .ToList();

            // 🔹 3. Monta lookup
            var lookup = categorias.ToLookup(c => c.CategoriaPaiUuid);

            List<CategoriaTreeResponse> Build(Guid? parentId)
                => lookup[parentId]
                    .Select(c => new CategoriaTreeResponse
                    {
                        Uuid = c.Uuid,
                        Nome = c.Nome,
                        Tipo = c.Tipo,
                        Icone = c.Icone,
                        Itens = Build(c.Uuid)
                    })
                    .ToList();

            // 🔹 4. Nós raiz
            var roots = Build(null);

            // 🔹 5. Paginação SOMENTE nos nós raiz
            var total = roots.Count;

            var pagedRoots = roots
                .Skip(query.Pagination.Offset)
                .Take(query.Pagination.PageSize)
                .ToList();

            return new PagedResponse<CategoriaTreeResponse>
            {
                Items = pagedRoots,
                Page = query.Pagination.Page,
                PageSize = query.Pagination.PageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling(
                    (double)total / query.Pagination.PageSize)
            };
        }
    }

}
