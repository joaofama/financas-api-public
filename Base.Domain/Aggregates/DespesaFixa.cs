namespace Base.Domain.Aggregates
{
    public class DespesaFixa
    {
        public int Id { get; private set; }
        public Guid Uuid { get; private set; }

        public int UsuarioId { get; private set; }
        public int CategoriaId { get; private set; }

        public decimal Valor { get; private set; }
        public int DiaVencimento { get; private set; }
        public DateTime DataCriacao { get; private set; }

        protected DespesaFixa() { }

        public DespesaFixa(
            int usuarioId,
            int categoriaId,
            decimal valor,
            int diaVencimento)
        {
            Uuid = Guid.NewGuid();
            UsuarioId = usuarioId;
            CategoriaId = categoriaId;
            Valor = valor;
            DiaVencimento = diaVencimento;
            DataCriacao = DateTime.UtcNow;
        }

        public void Atualizar(
            int categoriaId,
            decimal valor,
            int diaVencimento)
        {
            CategoriaId = categoriaId;
            Valor = valor;
            DiaVencimento = diaVencimento;
        }
    }
}
