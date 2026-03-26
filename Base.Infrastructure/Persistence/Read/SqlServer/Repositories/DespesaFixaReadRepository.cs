using Base.CrossCutting.Shared.Pagination;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.DespesasFixas;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class DespesaFixaReadRepository : IDespesaFixaReadRepository
    {
        private readonly string _connectionString;

        public DespesaFixaReadRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        // ======================================================
        // LISTAGEM PAGINADA POR USUÁRIO
        // ======================================================
        public async Task<PagedResult<DespesaFixaReadModel>> GetByUsuarioAsync(Guid usuarioUuid,  PaginationParams pagination)
        {
            const string sql = @"
                SELECT
                    df.despesa_fixa_uuid   AS Uuid,
                    c.categoria_uuid      AS CategoriaUuid,
                    c.categoria_nome      AS CategoriaNome,
                    c.categoria_icone     AS CategoriaIcone,
                    cp.categoria_nome     AS CategoriaPaiNome,
                    cp.categoria_icone     AS CategoriaPaiIcone,
                    df.valor              AS Valor,
                    df.dia_vencimento     AS DiaVencimento,                    
                    df.data_criacao       AS DataCriacao
                FROM tb_despesas_fixas df
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = df.usuario_id
                INNER JOIN tb_categorias c
                    ON c.categoria_id = df.categoria_id
                LEFT JOIN tb_categorias cp
                    ON cp.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                ORDER BY df.dia_vencimento
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(1)
                FROM tb_despesas_fixas df
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = df.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid;
            ";

            using var conn = Connection();
            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                UsuarioUuid = usuarioUuid,
                pagination.Offset,
                pagination.PageSize
            });

            var items = await multi.ReadAsync<DespesaFixaReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<DespesaFixaReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }


        // ======================================================
        // GET BY UUID (VALIDANDO USUÁRIO)
        // ======================================================
        public async Task<DespesaFixaReadModel?> GetByUuidAsync(
            Guid usuarioUuid,
            Guid despesaUuid)
        {
            const string sql = @"
                SELECT
                    df.despesa_fixa_uuid   AS Uuid,
                    c.categoria_uuid      AS CategoriaUuid,
                    c.categoria_nome      AS CategoriaNome,
                    c.categoria_icone     AS CategoriaIcone,
                    df.valor              AS Valor,
                    df.dia_vencimento     AS DiaVencimento,
                    df.data_criacao       AS DataCriacao
                FROM tb_despesas_fixas df
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = df.usuario_id
                INNER JOIN tb_categorias c
                    ON c.categoria_id = df.categoria_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND df.despesa_fixa_uuid = @DespesaUuid;
            ";

            using var conn = Connection();
            return await conn.QueryFirstOrDefaultAsync<DespesaFixaReadModel>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    DespesaUuid = despesaUuid
                });
        }
    }
}
