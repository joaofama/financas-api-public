using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.ReadModels.Orcamentos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Repositories
{
    public class OrcamentoReadRepository : IOrcamentoReadRepository
    {
        private readonly string _connectionString;

        public OrcamentoReadRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        // ============================================================
        // RESUMO DO MÊS
        // ============================================================

        public async Task<OrcamentoResumoReadModel> GetResumoMensalAsync(Guid usuarioUuid, int ano, int mes)
        {
            const string sql = @"
            -- 1. SETUP DE VARIÁVEIS (Simples e Rápido)
            DECLARE @UsuarioID INT;
            DECLARE @DataInicio DATE = DATEFROMPARTS(@Ano, @Mes, 1);
            DECLARE @DataFim DATE = DATEADD(MONTH, 1, @DataInicio);

            -- Buscamos o ID numérico uma única vez (Index Seek no UUID)
            SELECT @UsuarioID = usuario_id 
            FROM tb_usuarios 
            WHERE usuario_uuid = @UsuarioUuid;

            -- 2. PROCESSAMENTO (CTEs isoladas para não duplicar valores)
            WITH 
            CTE_Orcamentos AS (
                SELECT 
                    SUM(CASE WHEN orcamento_tipo = 'E' THEN orcamento_valor ELSE 0 END) AS ReceitasPrevisto,
                    SUM(CASE WHEN orcamento_tipo = 'S' THEN orcamento_valor ELSE 0 END) AS GastosPrevisto
                FROM tb_orcamentos
                WHERE usuario_id = @UsuarioID 
                  AND orcamento_ano = @Ano 
                  AND orcamento_mes = @Mes
            ),
            CTE_Transacoes AS (
                SELECT 
                    SUM(CASE WHEN transacao_tipo = 'E' THEN transacao_valor ELSE 0 END) AS ReceitasReal,
                    SUM(CASE WHEN transacao_tipo = 'S' THEN transacao_valor ELSE 0 END) AS GastosReal
                FROM tb_transacoes
                WHERE usuario_id = @UsuarioID 
                  -- Otimização SARGable (Usa índice de data em vez de scan)
                  AND transacao_data >= @DataInicio 
                  AND transacao_data < @DataFim
            )

            -- 3. RETORNO (Garante 1 linha, trocando NULL por 0)
            SELECT 
                ISNULL((SELECT ReceitasPrevisto FROM CTE_Orcamentos), 0) AS ReceitasPrevisto,
                ISNULL((SELECT GastosPrevisto FROM CTE_Orcamentos), 0) AS GastosPrevisto,
                ISNULL((SELECT ReceitasReal FROM CTE_Transacoes), 0) AS ReceitasReal,
                ISNULL((SELECT GastosReal FROM CTE_Transacoes), 0) AS GastosReal;
            ";

            using var conn = Connection();

            return await conn.QuerySingleAsync<OrcamentoResumoReadModel>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    Ano = ano,
                    Mes = mes
                });
        }

        // ============================================================
        // CATEGORIAS DO MÊS (SEM REGRA DE NEGÓCIO)
        // ============================================================
        public async Task<List<OrcamentoCategoriaReadModel>> GetCategoriasMensalAsync(
            Guid usuarioUuid,
            int ano,
            int mes)
        {
            const string sql = @"
                SELECT
                    c.categoria_uuid  AS CategoriaUuid,
                    c.categoria_nome  AS Nome,
                    c.categoria_icone AS Icone,
                    o.orcamento_tipo  AS Tipo,
                    o.orcamento_valor AS ValorPrevisto,
                    ISNULL(SUM(t.transacao_valor), 0) AS ValorGasto
                FROM tb_orcamentos o
                INNER JOIN tb_usuarios u 
                    ON u.usuario_id = o.usuario_id
                INNER JOIN tb_categorias c 
                    ON c.categoria_id = o.categoria_id
                LEFT JOIN tb_transacoes t 
                    ON t.categoria_id = c.categoria_id
                   AND YEAR(t.transacao_data) = @Ano
                   AND MONTH(t.transacao_data) = @Mes
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND o.orcamento_ano = @Ano
                  AND o.orcamento_mes = @Mes
                GROUP BY
                    c.categoria_uuid,
                    c.categoria_nome,
                    c.categoria_icone,
                    o.orcamento_valor,
                    o.orcamento_tipo
                ORDER BY c.categoria_nome;
            ";

            using var conn = Connection();

            var result = await conn.QueryAsync<OrcamentoCategoriaReadModel>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    Ano = ano,
                    Mes = mes
                });

            return result.ToList();
        }

        // ============================================================
        // BUSCA ORÇAMENTOS DO MÊS (PARA CÓPIA)
        // ============================================================
        public async Task<List<OrcamentoCopiaReadModel>> GetOrcamentosPorMesAsync(
            Guid usuarioUuid,
            int ano,
            int mes)
        {
            const string sql = @"
                SELECT
                    o.usuario_id   AS UsuarioId,
                    o.categoria_id AS CategoriaId,
                    o.orcamento_tipo AS Tipo,
                    o.orcamento_valor AS Valor
                FROM tb_orcamentos o
                INNER JOIN tb_usuarios u 
                    ON u.usuario_id = o.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND o.orcamento_ano = @Ano
                  AND o.orcamento_mes = @Mes;
            ";

            using var conn = Connection();

            var result = await conn.QueryAsync<OrcamentoCopiaReadModel>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    Ano = ano,
                    Mes = mes
                });

            return result.ToList();
        }

        // ============================================================
        // VERIFICA SE JÁ EXISTE ORÇAMENTO NO MÊS DESTINO
        // ============================================================
        public async Task<bool> ExisteOrcamentoMesAsync(
            Guid usuarioUuid,
            int ano,
            int mes)
        {
            const string sql = @"
                SELECT 1
                FROM tb_orcamentos o
                INNER JOIN tb_usuarios u 
                    ON u.usuario_id = o.usuario_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND o.orcamento_ano = @Ano
                  AND o.orcamento_mes = @Mes;
            ";

            using var conn = Connection();

            return await conn.ExecuteScalarAsync<bool>(
                sql,
                new
                {
                    UsuarioUuid = usuarioUuid,
                    Ano = ano,
                    Mes = mes
                });
        }


        public async Task<List<OrcamentoListaReadModel>> GetMensalAsync(Guid usuarioUuid, int ano, int mes)
        {
            const string sql = @"
                SELECT
                    o.orcamento_uuid      AS Uuid,
                    c.categoria_uuid      AS CategoriaUuid,
                    c.categoria_nome      AS CategoriaNome,
                    c.categoria_icone     AS CategoriaIcone,
                    o.orcamento_tipo      AS Tipo,
                    o.orcamento_valor     AS Valor
                FROM tb_orcamentos o
                INNER JOIN tb_usuarios u ON u.usuario_id = o.usuario_id
                INNER JOIN tb_categorias c ON c.categoria_id = o.categoria_id
                WHERE u.usuario_uuid = @UsuarioUuid
                  AND o.orcamento_ano = @Ano
                  AND o.orcamento_mes = @Mes
                ORDER BY c.categoria_nome;
            ";

            using var conn = Connection();

            return (await conn.QueryAsync<OrcamentoListaReadModel>(
                sql,
                new { UsuarioUuid = usuarioUuid, Ano = ano, Mes = mes }
            )).ToList();
        }

    }
}
