using Base.Domain.Interfaces.Integrity;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Persistence.Read.SqlServer.Integrity
{
    public class CategoriaIntegrity : ICategoriaIntegrity
    {
        private readonly string _connectionString;

        public CategoriaIntegrity(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbFinancasApi")!;
        }

        private SqlConnection Connection()
            => new SqlConnection(_connectionString);

        public async Task<bool> PossuiTransacoesAsync(Guid categoriaUuid)
        {
            const string sql = @"
                SELECT 1
                FROM tb_transacoes t
                INNER JOIN tb_categorias c ON c.categoria_id = t.categoria_id
                WHERE c.categoria_uuid = @Uuid";

            using var conn = Connection();
            return await conn.ExecuteScalarAsync<bool>(sql, new { Uuid = categoriaUuid });
        }

        public async Task<bool> PossuiOrcamentosAsync(Guid categoriaUuid)
        {
            const string sql = @"
                SELECT 1
                FROM tb_orcamentos o
                INNER JOIN tb_categorias c ON c.categoria_id = o.categoria_id
                WHERE c.categoria_uuid = @Uuid";

            using var conn = Connection();
            return await conn.ExecuteScalarAsync<bool>(sql, new { Uuid = categoriaUuid });
        }

        public async Task<bool> PossuiDespesasFixasAsync(Guid categoriaUuid)
        {
            const string sql = @"
                SELECT 1
                FROM tb_despesas_fixas d
                INNER JOIN tb_categorias c ON c.categoria_id = d.categoria_id
                WHERE c.categoria_uuid = @Uuid";

            using var conn = Connection();
            return await conn.ExecuteScalarAsync<bool>(sql, new { Uuid = categoriaUuid });
        }

        public async Task<bool> PossuiCategoriasFilhasAsync(Guid categoriaUuid)
        {
            const string sql = @"
                SELECT 1
                FROM tb_categorias filha
                INNER JOIN tb_categorias pai ON pai.categoria_id = filha.categoria_pai_id
                WHERE pai.categoria_uuid = @Uuid";

            using var conn = Connection();
            return await conn.ExecuteScalarAsync<bool>(sql, new { Uuid = categoriaUuid });
        }
    }
}
