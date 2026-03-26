using Base.CrossCutting.Shared.Pagination;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.Transacoes;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class TransacaoReadRepository : ITransacaoReadRepository
    {
        private readonly string _connectionString;

        public TransacaoReadRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        public async Task<PagedResult<TransacaoReadModel>> GetByPeriodoAsync(
            Guid usuarioUuid,
            DateTime? inicio,
            DateTime? fim,
            string? tipo,
            PaginationParams pagination)
        {
            var where = """
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND (@Inicio IS NULL OR t.transacao_data >= @Inicio)
                  AND (@Fim IS NULL OR t.transacao_data <= @Fim)
                  AND (@Tipo IS NULL OR t.transacao_tipo = @Tipo)
            """;

            var sqlCount = $"""
                SELECT COUNT(1)
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u ON u.usuario_id = t.usuario_id
                {where}
            """;

            var sqlData = $"""
                SELECT
                    t.transacao_uuid AS Uuid,
                    t.transacao_valor AS Valor,
                    t.transacao_data AS Data,
                    t.transacao_tipo AS Tipo,
                    t.transacao_descricao AS Descricao,
                    c.categoria_uuid AS CategoriaUuid
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u ON u.usuario_id = t.usuario_id
                INNER JOIN tb_categorias c ON c.categoria_id = t.categoria_id
                {where}
                ORDER BY t.transacao_data DESC
            """;


            sqlData += """
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY
            """;
           
            using var conn = Connection();

            var totalItems = await conn.ExecuteScalarAsync<int>(
                sqlCount,
                new { UsuarioUuid = usuarioUuid, Inicio = inicio, Fim = fim, Tipo = tipo }
            );

            var items = await conn.QueryAsync<TransacaoReadModel>(
                sqlData,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    Inicio = inicio,
                    Fim = fim,
                    Tipo = tipo,
                    pagination?.Offset,
                    pagination?.PageSize
                }
            );

            return new PagedResult<TransacaoReadModel>
            {
                Items = items,
                TotalItems = totalItems,
                Page = pagination?.Page ?? 1,
                PageSize = pagination?.PageSize ?? totalItems
            };
        }

        public async Task<PagedResult<TransacaoReadModel>> GetByMesAnoAsync(
            Guid usuarioUuid,
            DateTime dataInicio,
            DateTime dataFim,
            string? busca,
            PaginationParams pagination)
        {
            // 1. Montagem Dinâmica do Filtro
            // Começamos com uma string vazia. Só adicionamos o SQL se houver busca.
            var filtroBusca = "";

            if (!string.IsNullOrWhiteSpace(busca))
            {
                filtroBusca = @"
                    AND (t.transacao_descricao LIKE '%' + @Busca + '%' 
                    OR c.categoria_nome   LIKE '%' + @Busca + '%' 
                    OR cp.categoria_nome  LIKE '%' + @Busca + '%')";
            }

            // 2. Query Principal
            // Concatenamos a variável {filtroBusca} dentro do SQL.
            // Se não tiver busca, essa variável é vazia e o SQL fica limpo.
            var sql = $@"
                SELECT
                    t.transacao_uuid      AS Uuid,
                    t.transacao_valor     AS Valor,
                    t.transacao_data      AS Data,
                    t.transacao_tipo      AS Tipo,
                    t.transacao_descricao AS Descricao,

                    c.categoria_uuid      AS CategoriaUuid,
                    c.categoria_nome      AS CategoriaNome,
                    c.categoria_icone     AS CategoriaIcone,

                    cp.categoria_uuid     AS CategoriaPaiUuid,
                    cp.categoria_nome     AS CategoriaPaiNome,
                    cp.categoria_icone    AS CategoriaPaiIcone
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u    ON u.usuario_id = t.usuario_id
                INNER JOIN tb_categorias c  ON c.categoria_id = t.categoria_id
                LEFT JOIN tb_categorias cp  ON cp.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND t.transacao_data >= @DataInicio
                  AND t.transacao_data < @DataFim
                  {filtroBusca}  -- <--- Injeção dinâmica do filtro
                ORDER BY t.transacao_data DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                -- Query de Contagem (Total)
                SELECT COUNT(1)
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u    ON u.usuario_id = t.usuario_id
                INNER JOIN tb_categorias c  ON c.categoria_id = t.categoria_id
                LEFT JOIN tb_categorias cp  ON cp.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND t.transacao_data >= @DataInicio
                  AND t.transacao_data < @DataFim
                  {filtroBusca}; -- <--- Injeção dinâmica do filtro
            ";

            using var conn = Connection();

            // 3. Execução
            using var multi = await conn.QueryMultipleAsync(sql, new
            {
                UsuarioUuid = usuarioUuid,
                DataInicio = dataInicio,
                DataFim = dataFim,
                Busca = busca, // Se busca for null, o Dapper ignora o parâmetro se não for usado no SQL
                pagination.Offset,
                pagination.PageSize
            });

            var items = await multi.ReadAsync<TransacaoReadModel>();
            var total = await multi.ReadSingleAsync<int>();

            return new PagedResult<TransacaoReadModel>
            {
                Items = items,
                Page = pagination.Page,
                PageSize = pagination.PageSize,
                TotalItems = total
            };
        }


        //public async Task<PagedResult<TransacaoReadModel>> GetByMesAnoAsync(Guid usuarioUuid, int ano, int mes, string? busca, PaginationParams pagination)
        //{
        //    const string sql = @"
        //        SELECT
        //            t.transacao_uuid AS Uuid,
        //            t.transacao_valor AS Valor,
        //            t.transacao_data AS Data,
        //            t.transacao_tipo AS Tipo,
        //            t.transacao_descricao AS Descricao,

        //            c.categoria_uuid AS CategoriaUuid,
        //            c.categoria_nome AS CategoriaNome,
        //            c.categoria_icone AS CategoriaIcone,

        //            cp.categoria_uuid AS CategoriaPaiUuid,
        //            cp.categoria_nome AS CategoriaPaiNome,
        //            cp.categoria_icone AS CategoriaPaiIcone
        //        FROM tb_transacoes t
        //        INNER JOIN tb_usuarios u
        //            ON u.usuario_id = t.usuario_id
        //        INNER JOIN tb_categorias c
        //            ON c.categoria_id = t.categoria_id
        //        LEFT JOIN tb_categorias cp
        //            ON cp.categoria_id = c.categoria_pai_id
        //        WHERE u.usuario_uuid = @UsuarioUuid
        //          AND YEAR(t.transacao_data) = @Ano
        //          AND MONTH(t.transacao_data) = @Mes
        //        ORDER BY t.transacao_data DESC
        //        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

        //        SELECT COUNT(1)
        //        FROM tb_transacoes t
        //        INNER JOIN tb_usuarios u
        //            ON u.usuario_id = t.usuario_id
        //        WHERE u.usuario_uuid = @UsuarioUuid
        //          AND YEAR(t.transacao_data) = @Ano
        //          AND MONTH(t.transacao_data) = @Mes;
        //    ";

        //    using var conn = Connection();

        //    using var multi = await conn.QueryMultipleAsync(sql, new
        //    {
        //        UsuarioUuid = usuarioUuid,
        //        Ano = ano,
        //        Mes = mes,
        //        pagination.Offset,
        //        pagination.PageSize
        //    });

        //    var items = await multi.ReadAsync<TransacaoReadModel>();
        //    var total = await multi.ReadSingleAsync<int>();

        //    return new PagedResult<TransacaoReadModel>
        //    {
        //        Items = items,
        //        Page = pagination.Page,
        //        PageSize = pagination.PageSize,
        //        TotalItems = total
        //    };
        //}

        public async Task<TransacaoReadModel?> GetByUuidAsync(Guid usuarioUuid, Guid transacaoUuid)
        {
            const string sql = @"
                SELECT
                    t.transacao_uuid AS Uuid,
                    t.transacao_valor AS Valor,
                    t.transacao_data AS Data,
                    t.transacao_tipo AS Tipo,
                    t.transacao_descricao AS Descricao,
                    c.categoria_uuid AS CategoriaUuid,
                    c.categoria_nome AS CategoriaNome
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = t.usuario_id
                INNER JOIN tb_categorias c
                    ON c.categoria_id = t.categoria_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND t.transacao_uuid = @TransacaoUuid";

            using var conn = Connection();

            return await conn.QueryFirstOrDefaultAsync<TransacaoReadModel>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    TransacaoUuid = transacaoUuid
                });
        }

        public async Task<decimal> GetSaldoInicialAsync(Guid usuarioUuid, int ano, int mes)
        {
            const string sql = @"
                SELECT 
                    u.usuario_saldo_cadastro +
                    ISNULL(SUM(
                        CASE 
                            WHEN t.transacao_tipo = 'E' THEN t.transacao_valor
                            ELSE -t.transacao_valor
                        END
                    ), 0)
                FROM tb_usuarios u
                LEFT JOIN tb_transacoes t
                    ON t.usuario_id = u.usuario_id
                   AND t.transacao_data < DATEFROMPARTS(@Ano, @Mes, 1)
                WHERE u.usuario_uuid = @UsuarioUuid
                GROUP BY u.usuario_saldo_cadastro;
            ";

            using var conn = Connection();

            return await conn.ExecuteScalarAsync<decimal>(sql, new
            {
                UsuarioUuid = usuarioUuid,
                Ano = ano,
                Mes = mes
            });
        }

        public async Task<(decimal TotalEntradas, decimal TotalSaidas)>  GetResumoMensalAsync(Guid usuarioUuid, int ano, int mes)
        {
            const string sql = @"
                SELECT
                    SUM(CASE WHEN t.transacao_tipo = 'E'
                        THEN t.transacao_valor ELSE 0 END) AS TotalEntradas,
                    SUM(CASE WHEN t.transacao_tipo = 'S'
                        THEN t.transacao_valor ELSE 0 END) AS TotalSaidas
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u ON u.usuario_id = t.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND YEAR(t.transacao_data) = @Ano
                  AND MONTH(t.transacao_data) = @Mes;
            ";

            using var conn = Connection();

            return await conn.QuerySingleAsync<(decimal, decimal)>(
                sql,
                new { UsuarioUuid = usuarioUuid, Ano = ano, Mes = mes });
        }

    }
}


    