using Base.CrossCutting.Shared.Pagination;
using Base.CrossCutting.Shared.Profile;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.Usuarios;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class UsuarioReadRepository : IUsuarioReadRepository
    {
        private readonly string _connectionString;
        private readonly ProfilePicturesOptions _options;

        public UsuarioReadRepository(IConfiguration configuration, IOptions<ProfilePicturesOptions> options)
        {
            _connectionString = configuration.GetConnectionString("dbFinancasApi")!;
            _options = options.Value;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        public async Task<UsuarioReadModel?> GetByUuidAsync(Guid uuid)
        {
            const string sql = @"
                SELECT usuario_uuid AS Uuid,
                       usuario_nome AS Nome,
                       usuario_email AS Email,
                       usuario_ativo AS Ativo,
                       usuario_data_cadastro AS DataCadastro
                FROM tb_usuarios
                WHERE usuario_uuid = @Uuid";

            using var conn = Connection();
            return await conn.QueryFirstOrDefaultAsync<UsuarioReadModel>(sql, new { Uuid = uuid });
        }

        public async Task<UsuarioAuthReadModel?> GetAuthByEmailAsync(string email)
        {
            const string sql = @"
            SELECT usuario_uuid AS Uuid,
                    usuario_nome AS Nome,
                    usuario_senha AS Senha
            FROM tb_usuarios
            WHERE usuario_email = @Email";

            using var conn = Connection();
            return await conn.QueryFirstOrDefaultAsync<UsuarioAuthReadModel>(sql, new { Email = email });
        }

        public async Task<PagedResult<UsuarioReadModel>> GetAllAsync(PaginationParams pagination)
        {
            const string sql = @"
            SELECT usuario_uuid AS Uuid,
                   usuario_nome AS Nome,
                   usuario_email AS Email
            FROM tb_usuarios
            WHERE usuario_ativo = 1
            ORDER BY usuario_nome
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(1)
            FROM tb_usuarios
            WHERE usuario_ativo = 1;
        ";

            using var conn = Connection();
            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                pagination.Offset,
                pagination.PageSize
            });

            var items = await multi.ReadAsync<UsuarioReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<UsuarioReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }

        public async Task<PagedResult<UsuarioReadModel>> SearchByNomeAsync(string? nome, PaginationParams pagination)
        {
            const string sql = @"
            SELECT
                usuario_uuid AS Uuid,
                usuario_nome AS Nome,
                usuario_email AS Email
            FROM tb_usuarios
            WHERE usuario_ativo = 1
              AND (@Nome IS NULL 
                   OR usuario_nome LIKE '%' + @Nome + '%')
            ORDER BY usuario_nome
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(1)
            FROM tb_usuarios
            WHERE usuario_ativo = 1
              AND (@Nome IS NULL 
                   OR usuario_nome LIKE '%' + @Nome + '%');
        ";

            using var conn = Connection();

            using var multi = await conn.QueryMultipleAsync(
                sql,
                new
                {
                    Nome = nome,
                    pagination.Offset,
                    pagination.PageSize
                });

            var items = await multi.ReadAsync<UsuarioReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<UsuarioReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }

        public async Task<UsuarioPerfilReadModel?> GetPerfilAsync(Guid usuarioUuid)
        {
            const string sql = @"
        SELECT
            usuario_uuid            AS Uuid,
            usuario_nome            AS Nome,
            usuario_email           AS Email,
            usuario_saldo_cadastro  AS SaldoInicial,
            usuario_foto_perfil     AS FotoPerfilNome,
            usuario_data_cadastro   AS DataCadastro
        FROM tb_usuarios
        WHERE usuario_uuid = @UsuarioUuid;
    ";

            using var conn = Connection();

            return await conn.QueryFirstOrDefaultAsync<UsuarioPerfilReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid });
        }

    }
}
