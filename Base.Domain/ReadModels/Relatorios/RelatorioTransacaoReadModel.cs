namespace Base.Domain.ReadModels.Relatorios
{
    public record RelatorioTransacaoReadModel(
        DateTime Data,
        string Tipo,
        string Categoria,
        string? Subcategoria,
        string Descricao,
        decimal Valor);
}