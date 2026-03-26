namespace Base.Domain.ReadModels.Relatorios;

public record RelatorioDespesaCategoriaReadModel(
    string Categoria,
    decimal ValorTotal,
    double Percentual,
    int QuantidadeLancamentos);