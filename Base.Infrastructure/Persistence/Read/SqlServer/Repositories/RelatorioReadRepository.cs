using Base.Domain.ReadModels.Relatorios;
using Base.Domain.Interfaces.Repositories.Read;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.Repositories;
public class RelatorioReadRepository : IRelatorioReadRepository
{
    private readonly string _connectionString;

    public RelatorioReadRepository(IConfiguration config) =>
        _connectionString = config.GetConnectionString("dbFinancasApi")!;

    public async Task<IEnumerable<RelatorioTransacaoReadModel>> ObterTransacoesPorPeriodoAsync(DateTime inicio, DateTime fim, Guid usuarioUuid)
    {
        using var conn = new SqlConnection(_connectionString);

        const string sql = @"
        SELECT 
            t.transacao_data AS Data,
            CASE t.transacao_tipo 
                WHEN 'E' THEN 'Receita' 
                ELSE 'Despesa' 
            END AS Tipo,
            ISNULL(p.categoria_nome, c.categoria_nome) AS Categoria,
            CASE 
                WHEN p.categoria_id IS NOT NULL THEN c.categoria_nome 
                ELSE NULL 
            END AS Subcategoria,
            t.transacao_descricao AS Descricao,
            t.transacao_valor AS Valor
        FROM dbo.tb_transacoes t
        INNER JOIN dbo.tb_categorias c ON t.categoria_id = c.categoria_id
        INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id -- Join para validar o usuário
        LEFT JOIN dbo.tb_categorias p ON c.categoria_pai_id = p.categoria_id
        WHERE t.transacao_data BETWEEN @inicio AND @fim
          AND u.usuario_uuid = @usuarioUuid
        ORDER BY t.transacao_data ASC";

        return await conn.QueryAsync<RelatorioTransacaoReadModel>(sql, new { inicio, fim, usuarioUuid });
    }

    public async Task<IEnumerable<RelatorioDespesaCategoriaReadModel>> ObterDespesasPorPeriodoAsync(DateTime inicio, DateTime fim, Guid usuarioUuid)
    {
        using var conn = new SqlConnection(_connectionString);

        const string sql = @"
            WITH TotalGeral AS (
                SELECT SUM(t.transacao_valor) as ValorTotalPeriodo
                FROM dbo.tb_transacoes t
                INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id
                WHERE t.transacao_data BETWEEN @inicio AND @fim 
                  AND t.transacao_tipo = 'S'
                  AND u.usuario_uuid = @usuarioUuid -- Filtro no totalizador
            )
            SELECT 
                c.categoria_nome AS Categoria,
                SUM(t.transacao_valor) AS ValorTotal,
                CAST((SUM(t.transacao_valor) / (SELECT ValorTotalPeriodo FROM TotalGeral) * 100) AS FLOAT) AS Percentual,
                COUNT(t.transacao_id) AS QuantidadeLancamentos
            FROM dbo.tb_transacoes t
            INNER JOIN dbo.tb_categorias c ON t.categoria_id = c.categoria_id
            INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id
            WHERE t.transacao_data BETWEEN @inicio AND @fim 
              AND t.transacao_tipo = 'S'
              AND u.usuario_uuid = @usuarioUuid -- Filtro na listagem
            GROUP BY c.categoria_nome
            ORDER BY ValorTotal DESC";

        return await conn.QueryAsync<RelatorioDespesaCategoriaReadModel>(sql, new { inicio, fim, usuarioUuid });
    }

    public async Task<IEnumerable<RelatorioDespesaAnualReadModel>> ObterDespesasAnualPorCategoriaAsync(int ano, Guid usuarioUuid)
    {
        using var conn = new SqlConnection(_connectionString);

        const string sql = @"
            SELECT 
                ISNULL(cp.categoria_nome, c.categoria_nome) AS CategoriaPai,
                SUM(CASE WHEN MONTH(t.transacao_data) = 1 THEN t.transacao_valor ELSE 0 END) AS [Jan],
                SUM(CASE WHEN MONTH(t.transacao_data) = 2 THEN t.transacao_valor ELSE 0 END) AS [Fev],
                SUM(CASE WHEN MONTH(t.transacao_data) = 3 THEN t.transacao_valor ELSE 0 END) AS [Mar],
                SUM(CASE WHEN MONTH(t.transacao_data) = 4 THEN t.transacao_valor ELSE 0 END) AS [Abr],
                SUM(CASE WHEN MONTH(t.transacao_data) = 5 THEN t.transacao_valor ELSE 0 END) AS [Mai],
                SUM(CASE WHEN MONTH(t.transacao_data) = 6 THEN t.transacao_valor ELSE 0 END) AS [Jun],
                SUM(CASE WHEN MONTH(t.transacao_data) = 7 THEN t.transacao_valor ELSE 0 END) AS [Jul],
                SUM(CASE WHEN MONTH(t.transacao_data) = 8 THEN t.transacao_valor ELSE 0 END) AS [Ago],
                SUM(CASE WHEN MONTH(t.transacao_data) = 9 THEN t.transacao_valor ELSE 0 END) AS [Set], 
                SUM(CASE WHEN MONTH(t.transacao_data) = 10 THEN t.transacao_valor ELSE 0 END) AS [Out],
                SUM(CASE WHEN MONTH(t.transacao_data) = 11 THEN t.transacao_valor ELSE 0 END) AS [Nov],
                SUM(CASE WHEN MONTH(t.transacao_data) = 12 THEN t.transacao_valor ELSE 0 END) AS [Dez]
            FROM dbo.tb_transacoes t
            INNER JOIN dbo.tb_categorias c ON t.categoria_id = c.categoria_id
            INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id 
            LEFT JOIN dbo.tb_categorias cp ON c.categoria_pai_id = cp.categoria_id
            WHERE YEAR(t.transacao_data) = @ano 
              AND t.transacao_tipo = 'S'
              AND u.usuario_uuid = @usuarioUuid
            GROUP BY ISNULL(cp.categoria_nome, c.categoria_nome)
            ORDER BY CategoriaPai ASC";

        return await conn.QueryAsync<RelatorioDespesaAnualReadModel>(sql, new { ano, usuarioUuid });
    }

    public async Task<(decimal SaldoInicial, IEnumerable<RelatorioEvolucaoFinanceiraReadModel> Dados)> ObterEvolucaoFinanceiraAsync(int ano, Guid usuarioUuid)
    {
        using var conn = new SqlConnection(_connectionString);

        // SQL 1: Busca o saldo inicial (Saldo de cadastro + histórico anterior ao ano) filtrando por UUID
        const string sqlSaldoInicial = @"
        DECLARE @userId INT = (SELECT usuario_id FROM dbo.tb_usuarios WHERE usuario_uuid = @usuarioUuid);

        SELECT 
            ISNULL((SELECT usuario_saldo_cadastro FROM dbo.tb_usuarios WHERE usuario_id = @userId), 0) +
            ISNULL(SUM(CASE WHEN transacao_tipo = 'E' THEN transacao_valor ELSE -transacao_valor END), 0)
        FROM dbo.tb_transacoes
        WHERE usuario_id = @userId AND YEAR(transacao_data) < @ano";

        // SQL 2: Busca a evolução mensal do ano solicitado filtrando por UUID
        const string sqlMensal = @"
        SELECT 
            MONTH(t.transacao_data) AS Mes,
            SUM(CASE WHEN t.transacao_tipo = 'E' THEN t.transacao_valor ELSE 0 END) AS Receitas,
            SUM(CASE WHEN t.transacao_tipo = 'S' THEN t.transacao_valor ELSE 0 END) AS Despesas
        FROM dbo.tb_transacoes t
        INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id
        WHERE u.usuario_uuid = @usuarioUuid AND YEAR(t.transacao_data) = @ano
        GROUP BY MONTH(t.transacao_data)
        ORDER BY Mes ASC";

        var saldoInicial = await conn.ExecuteScalarAsync<decimal>(sqlSaldoInicial, new { ano, usuarioUuid });
        var dados = await conn.QueryAsync<RelatorioEvolucaoFinanceiraReadModel>(sqlMensal, new { ano, usuarioUuid });

        return (saldoInicial, dados);
    }

    public async Task<IEnumerable<RelatorioOrcamentoAnualReadModel>> ObterOrcamentoAnualComparativoAsync(int ano, Guid usuarioUuid)
    {
        using var conn = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT  Categoria, 
                    Tipo, 
                    ISNULL([1],0) as [Jan], 
                    ISNULL([2],0) as [Fev], 
                    ISNULL([3],0) as [Mar], 
                    ISNULL([4],0) as [Abr],
                    ISNULL([5],0) as [Mai], 
                    ISNULL([6],0) as [Jun], 
                    ISNULL([7],0) as [Jul], 
                    ISNULL([8],0) as [Ago],
                    ISNULL([9],0) as [Set], 
                    ISNULL([10],0) as [Out], 
                    ISNULL([11],0) as [Nov], 
                    ISNULL([12],0) as [Dez]
            FROM (
                SELECT c.categoria_nome as Categoria, 'Estimado' as Tipo, o.orcamento_mes as Mes, o.orcamento_valor as Valor
                FROM dbo.tb_orcamentos o
                INNER JOIN dbo.tb_categorias c ON o.categoria_id = c.categoria_id
                INNER JOIN dbo.tb_usuarios u ON o.usuario_id = u.usuario_id
                WHERE o.orcamento_ano = @ano AND u.usuario_uuid = @usuarioUuid
                UNION ALL
                SELECT c.categoria_nome as Categoria, 'Realizado' as Tipo, MONTH(t.transacao_data) as Mes, t.transacao_valor as Valor
                FROM dbo.tb_transacoes t
                INNER JOIN dbo.tb_categorias c ON t.categoria_id = c.categoria_id
                INNER JOIN dbo.tb_usuarios u ON t.usuario_id = u.usuario_id
                WHERE YEAR(t.transacao_data) = @ano AND u.usuario_uuid = @usuarioUuid AND t.transacao_tipo = 'S'
            ) AS DadosBase
            PIVOT (
                SUM(Valor) FOR Mes IN ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12])
            ) AS PivotTable";

        return await conn.QueryAsync<RelatorioOrcamentoAnualReadModel>(sql, new { ano, usuarioUuid });
    }
}