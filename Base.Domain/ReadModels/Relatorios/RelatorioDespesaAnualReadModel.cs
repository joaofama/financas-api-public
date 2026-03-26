namespace Base.Domain.ReadModels.Relatorios;

public record RelatorioDespesaAnualReadModel
{
    public string CategoriaPai { get; init; } = string.Empty;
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
    public decimal TotalAnual => Jan + Fev + Mar + Abr + Mai + Jun + Jul + Ago + Set + Out + Nov + Dez;
}