using Base.Application.Categorias.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaTreeGrouped
{
    public class GetCategoriaTreeGroupedQueryHandler
        : IRequestHandler<
            GetCategoriaTreeGroupedQuery,
            CategoriaTreeGroupedResponse>
    {
        private readonly ICategoriaReadRepository _repo;

        public GetCategoriaTreeGroupedQueryHandler(
            ICategoriaReadRepository repo)
        {
            _repo = repo;
        }

        public async Task<CategoriaTreeGroupedResponse> Handle(
            GetCategoriaTreeGroupedQuery query,
            CancellationToken ct)
        {
            // 1️⃣ Busca TODAS as categorias do usuário (sem paginação)
            var categorias = await _repo
                .GetAllByUsuarioAsync(query.UsuarioUuid);

            // 2️⃣ Separa por tipo
            var despesas = categorias
                .Where(c => c.Tipo == "S")
                .ToList();

            var receitas = categorias
                .Where(c => c.Tipo == "E")
                .ToList();

            // 3️⃣ Monta árvores
            return new CategoriaTreeGroupedResponse
            {
                Despesas = BuildTree(despesas),
                Receitas = BuildTree(receitas)
            };
        }

        // ===============================
        // Monta árvore Pai → Filhos
        // ===============================
        private static List<CategoriaTreeResponse> BuildTree(
            List<Domain.ReadModels.Categorias.CategoriaReadModel> categorias)
        {
            var lookup = categorias.ToLookup(c => c.CategoriaPaiUuid);

            List<CategoriaTreeResponse> Build(Guid? parentId)
                => lookup[parentId]
                    .OrderBy(c => c.Nome)
                    .Select(c => new CategoriaTreeResponse
                    {
                        Uuid = c.Uuid,
                        Nome = c.Nome,
                        Tipo = c.Tipo, // char → string
                        Icone = c.Icone,
                        Itens = Build(c.Uuid)
                    })
                    .ToList();

            // Raízes (CategoriaPaiUuid == null)
            return Build(null);
        }
    }
}
