using AutoMapper;
using Base.Application.Categorias.Queries.SearchCategorias;
using Base.Application.Categorias.Responses;
using Base.Application.Common.Pagination;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

public class SearchCategoriasQueryHandler
    : IRequestHandler<
        SearchCategoriasQuery,
        PagedResponse<CategoriaResponse>>
{
    private readonly ICategoriaReadRepository _repo;
    private readonly IMapper _mapper;

    public SearchCategoriasQueryHandler(
        ICategoriaReadRepository repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<PagedResponse<CategoriaResponse>> Handle(
        SearchCategoriasQuery query,
        CancellationToken ct)
    {
        var pagedResult = await _repo.SearchByNomeAsync(
            query.UsuarioUuid,
            query.Nome,
            query.Pagination);

        var items = _mapper.Map<IEnumerable<CategoriaResponse>>(
            pagedResult.Items);

        return new PagedResponse<CategoriaResponse>
        {
            Items = items,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize,
            TotalItems = pagedResult.TotalItems,
            TotalPages = pagedResult.TotalPages
        };
    }
}
