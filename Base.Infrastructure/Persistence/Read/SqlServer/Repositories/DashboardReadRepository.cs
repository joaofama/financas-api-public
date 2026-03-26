using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.Dashboards;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class DashboardReadRepository : IDashboardReadRepository
    {
        private readonly string _connectionString;

        public DashboardReadRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        // ============================================================
        // 1️ CATEGORIAS (COM DRILLDOWN)
        // ============================================================
        public async Task<IEnumerable<DashboardCategoriaReadModel>>  GetCategoriasMensalAsync(Guid usuarioUuid, int ano, int mes)
        {
            const string sql = @"
                SELECT
                    cp.categoria_uuid AS CategoriaPaiUuid,
                    cp.categoria_nome AS CategoriaPaiNome,

                    c.categoria_uuid AS CategoriaUuid,
                    c.categoria_nome AS CategoriaNome,

                    SUM(t.transacao_valor) AS Valor
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u
                    ON u.usuario_id = t.usuario_id
                INNER JOIN tb_categorias c
                    ON c.categoria_id = t.categoria_id
                LEFT JOIN tb_categorias cp
                    ON cp.categoria_id = c.categoria_pai_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND t.transacao_tipo = 'S'
                  AND YEAR(t.transacao_data) = @Ano
                  AND MONTH(t.transacao_data) = @Mes
                GROUP BY
                    cp.categoria_uuid,
                    cp.categoria_nome,
                    c.categoria_uuid,
                    c.categoria_nome
                ORDER BY cp.categoria_nome;
            ";

            using var conn = Connection();

            return await conn.QueryAsync<DashboardCategoriaReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid, Ano = ano, Mes = mes }
            );
        }

        // ============================================================
        // 2️⃣ COMPARATIVO ANUAL (Receitas x Despesas)
        // ============================================================
        public async Task<IEnumerable<DashboardComparativoReadModel>>
            GetComparativoAnualAsync(Guid usuarioUuid, int ano)
        {
            const string sql = @"
                SELECT
                    MONTH(t.transacao_data) AS Mes,
                    SUM(CASE WHEN t.transacao_tipo = 'E' THEN t.transacao_valor ELSE 0 END) AS TotalReceitas,
                    SUM(CASE WHEN t.transacao_tipo = 'S' THEN t.transacao_valor ELSE 0 END) AS TotalDespesas
                FROM tb_transacoes t
                INNER JOIN tb_usuarios u 
                    ON u.usuario_id = t.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND YEAR(t.transacao_data) = @Ano
                GROUP BY MONTH(t.transacao_data)
                ORDER BY Mes;
            ";

            using var conn = Connection();

            return await conn.QueryAsync<DashboardComparativoReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid, Ano = ano }
            );
        }

        // ============================================================
        // 3️⃣ DESPESAS FIXAS
        // ============================================================
        public async Task<IEnumerable<DashboardDespesaFixaReadModel>>
            GetDespesasFixasAsync(Guid usuarioUuid)
        {
            const string sql = @"
                SELECT
                    c.categoria_nome AS Nome,
                    c.categoria_icone AS Icone,
                    df.dia_vencimento AS DiaVencimento,                    
                    df.valor AS Valor
                FROM tb_despesas_fixas df
                INNER JOIN tb_categorias c 
                    ON c.categoria_id = df.categoria_id
                INNER JOIN tb_usuarios u 
                    ON u.usuario_id = df.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                ORDER BY df.dia_vencimento, c.categoria_nome;
            ";

            using var conn = Connection();

            return await conn.QueryAsync<DashboardDespesaFixaReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid }
            );
        }

    }
}
