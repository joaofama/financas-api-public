using AutoMapper;
using Base.Application.Usuarios.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Usuarios.Queries.GetUsuarioByUuid
{
    public class GetUsuarioByUuidQueryHandler :
        IRequestHandler<GetUsuarioByUuidQuery, UsuarioResponse?>
    {
        private readonly IUsuarioReadRepository _repo;
        private readonly IMapper _mapper;

        public GetUsuarioByUuidQueryHandler(
            IUsuarioReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<UsuarioResponse?> Handle(GetUsuarioByUuidQuery query, CancellationToken ct)
        {
            var usuario = await _repo.GetByUuidAsync(query.Uuid);

            if (usuario == null)
                return null;

            return _mapper.Map<UsuarioResponse>(usuario);
        }
    }
}
