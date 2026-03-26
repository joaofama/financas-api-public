
namespace Base.Domain.Aggregates
{
    public class Transacao
    {
        public int Id { get; private set; }
        public Guid Uuid { get; private set; }

        public decimal Valor { get; private set; }
        public DateTime Data { get; private set; }
        public string Tipo { get; private set; } // E ou S
        public string? Descricao { get; private set; }

        public int CategoriaId { get; private set; }
        public int UsuarioId { get; private set; }

        protected Transacao() { } // EF

        public Transacao(
            decimal valor,
            DateTime data,
            string tipo,
            int categoriaId,
            int usuarioId,
            string? descricao)
        {
            Uuid = Guid.NewGuid();
            Valor = valor;
            Data = data;
            Tipo = tipo;
            CategoriaId = categoriaId;
            UsuarioId = usuarioId;
            Descricao = descricao;
        }

        public void Atualizar(
            decimal valor,
            DateTime data,
            string tipo,
            int categoriaId,
            string? descricao)
        {
            Valor = valor;
            Data = data;
            Tipo = tipo;
            CategoriaId = categoriaId;
            Descricao = descricao;
        }
    }
}
