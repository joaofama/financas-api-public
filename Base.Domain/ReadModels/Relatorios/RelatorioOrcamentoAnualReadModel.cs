namespace Base.Domain.ReadModels.Relatorios;

/// <summary>
/// Modelo de leitura para o relatório comparativo de orçamento anual.
/// Mapeia os resultados da query PIVOT que consolida planejado vs realizado.
/// </summary>
public record RelatorioOrcamentoAnualReadModel
{
    public string Categoria { get; init; } = string.Empty;

    /// <summary>
    /// Identifica se a linha representa o valor "Estimado" (Orçamento) 
    /// ou o valor "Realizado" (Transações de saída).
    /// </summary>
    public string Tipo { get; init; } = string.Empty;

    public decimal Jan { get; init; }
    public decimal Fev { get; init; }
    public decimal Mar { get; init; }
    public decimal Abr { get; init; }
    public decimal Mai { get; init; }
    public decimal Jun { get; init; }
    public decimal Jul { get; init; }
    public decimal Ago { get; init; }
    public decimal Set { get; init; }
    public decimal Out { get; init; }
    public decimal Nov { get; init; }
    public decimal Dez { get; init; }

    /// <summary>
    /// Soma horizontal de todos os meses da linha (Total da Categoria no ano).
    /// </summary>
    public decimal Total =>
        Jan + Fev + Mar + Abr + Mai + Jun + Jul + Ago + Set + Out + Nov + Dez;
}