namespace Base.Domain.ReadModels.Relatorios;

public record RelatorioEvolucaoFinanceiraReadModel(int Mes, decimal Receitas, decimal Despesas)
{
    public decimal SaldoMes => Receitas - Despesas;
    public decimal SaldoAcumulado { get; set; }
    public string NomeMes => new System.Globalization.DateTimeFormatInfo().GetMonthName(Mes);
}