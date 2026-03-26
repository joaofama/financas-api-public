
namespace Base.Domain.ReadModels.Transacoes
{
    public class TransacaoReadModel
    {
        public Guid Uuid { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
        public string Tipo { get; set; } = null!;
        public string? Descricao { get; set; }

        public Guid CategoriaUuid { get; set; }
        public string CategoriaNome { get; set; } = null!;
        public string CategoriaIcone { get; set; } = null!;

        public Guid CategoriaPaiUuid { get; set; }
        public string CategoriaPaiNome { get; set; } = null!;
        public string CategoriaPaiIcone { get; set; } = null!;
    }
}
