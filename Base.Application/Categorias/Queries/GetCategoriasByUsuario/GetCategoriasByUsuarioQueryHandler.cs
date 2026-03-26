using AutoMapper;
using Base.Application.Common.Pagination;
using Base.Application.Categorias.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriasByUsuario
{
    public class GetCategoriasByUsuarioQueryHandler: IRequestHandler<GetCategoriasByUsuarioQuery, PagedResponse<CategoriaResponse>>
    {
        private readonly ICategoriaReadRepository _repo;
        private readonly IMapper _mapper;

        public GetCategoriasByUsuarioQueryHandler(
            ICategoriaReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResponse<CategoriaResponse>> Handle(
            GetCategoriasByUsuarioQuery query,
            CancellationToken ct)
        {
            var pagedResult = await _repo.GetByUsuarioAsync(
                query.UsuarioUuid,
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
}