using Base.CrossCutting.Observability;
using Base.CrossCutting.Shared.Pagination;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.Categorias;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class CategoriaReadRepository : ICategoriaReadRepository
    {
        private readonly string _connectionString;

        public CategoriaReadRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        // ======================================================
        // GET ALL
        // ======================================================
        public async Task<IEnumerable<CategoriaReadModel>> GetAllByUsuarioAsync(
            Guid usuarioUuid)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid AS Uuid,
                    c.categoria_nome AS Nome,
                    c.categoria_tipo AS Tipo,
                    c.categoria_icone AS Icone,
                    pai.categoria_uuid AS CategoriaPaiUuid
                FROM tb_categorias c
                INNER JOIN tb_usuarios u ON u.usuario_id = c.usuario_id
                LEFT JOIN tb_categorias pai ON pai.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                ORDER BY c.categoria_nome;
            ";

            using var activity = Telemetry.StartRepositoryActivity(sql);

            using var conn = Connection();
            return await conn.QueryAsync<CategoriaReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid });
        }

        // ======================================================
        // GET PAGINADO
        // ======================================================
        public async Task<PagedResult<CategoriaReadModel>> GetByUsuarioAsync(
            Guid usuarioUuid,
            PaginationParams pagination)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid AS Uuid,
                    c.categoria_nome AS Nome,
                    c.categoria_tipo AS Tipo,
                    c.categoria_icone AS Icone,
                    pai.categoria_uuid AS CategoriaPaiUuid
                FROM tb_categorias c
                INNER JOIN tb_usuarios u ON u.usuario_id = c.usuario_id
                LEFT JOIN tb_categorias pai ON pai.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                ORDER BY c.categoria_nome
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(1)
                FROM tb_categorias c
                INNER JOIN tb_usuarios u ON u.usuario_id = c.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid;
            ";

            using var activity = Telemetry.StartRepositoryActivity(
                "Query categorias paginadas");

            using var conn = Connection();
            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                UsuarioUuid = usuarioUuid,
                pagination.Offset,
                pagination.PageSize
            });

            var items = await multi.ReadAsync<CategoriaReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<CategoriaReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }

        // ======================================================
        // GET BY UUID
        // ======================================================
        public async Task<CategoriaReadModel?> GetByUuidAsync(Guid uuid)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid AS Uuid,
                    c.categoria_nome AS Nome,
                    c.categoria_tipo AS Tipo,
                    c.categoria_icone AS Icone,
                    pai.categoria_uuid AS CategoriaPaiUuid
                FROM tb_categorias c
                LEFT JOIN tb_categorias pai
                    ON pai.categoria_id = c.categoria_pai_id
                WHERE c.categoria_uuid = @Uuid
            ";

            using var activity = Telemetry.StartRepositoryActivity(sql);

            using var conn = Connection();
            return await conn.QueryFirstOrDefaultAsync<CategoriaReadModel>(
                sql,
                new { Uuid = uuid });
        }

        // ======================================================
        // SEARCH BY NOME
        // ======================================================
        public async Task<PagedResult<CategoriaReadModel>> SearchByNomeAsync(
            Guid usuarioUuid,
            string? nome,
            PaginationParams pagination)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid AS Uuid,
                    c.categoria_nome AS Nome,
                    c.categoria_tipo AS Tipo,
                    c.categoria_icone AS Icone,
                    pai.categoria_uuid AS CategoriaPaiUuid
                FROM tb_categorias c
                INNER JOIN tb_usuarios u ON u.usuario_id = c.usuario_id
                LEFT JOIN tb_categorias pai ON pai.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND (@Nome IS NULL OR c.categoria_nome LIKE '%' + @Nome + '%')
                ORDER BY c.categoria_nome
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(1)
                FROM tb_categorias c
                INNER JOIN tb_usuarios u ON u.usuario_id = c.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND (@Nome IS NULL OR c.categoria_nome LIKE '%' + @Nome + '%');
            ";

            using var activity = Telemetry.StartRepositoryActivity(
                "Search categorias por nome");

            using var conn = Connection();
            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                UsuarioUuid = usuarioUuid,
                Nome = nome,
                pagination.Offset,
                pagination.PageSize
            });

            var items = await multi.ReadAsync<CategoriaReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<CategoriaReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }

        // ======================================================
        // TREE
        // ======================================================
        public async Task<IEnumerable<CategoriaTreeReadModel>> GetTreeAsync(
            Guid usuarioUuid,
            string? tipo)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid       AS Uuid,
                    c.categoria_nome       AS Nome,
                    c.categoria_tipo       AS Tipo,
                    c.categoria_icone      AS Icone,
                    pai.categoria_uuid     AS CategoriaPaiUuid
                FROM tb_categorias c
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = c.usuario_id
                LEFT JOIN tb_categorias pai
                    ON pai.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND (@Tipo IS NULL OR c.categoria_tipo = @Tipo)
                ORDER BY c.categoria_nome
            ";

            using var activity = Telemetry.StartRepositoryActivity(
                "Query árvore de categorias");

            using var conn = Connection();

            var flat = await conn.QueryAsync<
                (Guid Uuid, string Nome, string Tipo, Guid? CategoriaPaiUuid)>(
                sql,
                new { UsuarioUuid = usuarioUuid, Tipo = tipo });

            var lookup = new Dictionary<Guid, CategoriaTreeReadModel>();

            foreach (var row in flat)
            {
                if (!lookup.ContainsKey(row.Uuid))
                {
                    lookup[row.Uuid] = new CategoriaTreeReadModel
                    {
                        Uuid = row.Uuid,
                        Nome = row.Nome,
                        Tipo = row.Tipo
                    };
                }
            }

            foreach (var row in flat)
            {
                if (row.CategoriaPaiUuid.HasValue)
                {
                    lookup[row.CategoriaPaiUuid.Value]
                        .Filhos.Add(lookup[row.Uuid]);
                }
            }

            return lookup.Values
                .Where(x => !flat.Any(f =>
                    f.Uuid == x.Uuid && f.CategoriaPaiUuid.HasValue))
                .ToList();
        }
    }
}
