using AutoMapper;
using Base.Application.Common.Pagination;
using Base.Application.Usuarios.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Usuarios.Queries.GetUsuariosByNome
{
    public class GetUsuariosByNomeQueryHandler
        : IRequestHandler<
            GetUsuariosByNomeQuery,
            PagedResponse<UsuarioResponse>>
    {
        private readonly IUsuarioReadRepository _repo;
        private readonly IMapper _mapper;

        public GetUsuariosByNomeQueryHandler(
            IUsuarioReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResponse<UsuarioResponse>> Handle(
            GetUsuariosByNomeQuery query,
            CancellationToken ct)
        {
            var paged = await _repo.SearchByNomeAsync(
                query.Nome,
                query.Pagination);

            return new PagedResponse<UsuarioResponse>
            {
                Items = _mapper.Map<IEnumerable<UsuarioResponse>>(paged.Items),
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalItems = paged.TotalItems,
                TotalPages = paged.TotalPages
            };
        }
    }
}
