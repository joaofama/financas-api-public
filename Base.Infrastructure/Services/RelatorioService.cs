using Base.Domain.Interfaces.Services;
using Base.Domain.ReadModels.Relatorios;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Base.Infrastructure.Services;

public class RelatorioService : IRelatorioService
{
    private readonly CultureInfo _cultureBr = new("pt-BR");

    // =================================================================
    // CONSTRUTOR: Configura a licença uma única vez para esta instância
    // =================================================================
    public RelatorioService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GerarRelatorioTransacoesPorPeriodoPdf(IEnumerable<RelatorioTransacaoReadModel> dados, DateTime inicio, DateTime fim)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {                
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Verdana));

                // ================= CABEÇALHO =================
                page.Header().Column(col =>
                {
                    col.Item().AlignCenter()
                        .Text("RELATÓRIO DE TRANSAÇÕES")
                        .FontSize(22)
                        .SemiBold();

                    col.Item().AlignCenter()
                        .Text($"Período: {inicio:dd/MM/yyyy} a {fim:dd/MM/yyyy}")
                        .FontSize(12);

                    col.Item()
                        .PaddingTop(5)
                        .Height(1)
                        .Background(Colors.Black);
                });

                // ================= CONTEÚDO (TABELA) =================
                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2); // Data
                        columns.RelativeColumn(2); // Tipo
                        columns.RelativeColumn(3); // Categoria
                        columns.RelativeColumn(3); // Subcategoria
                        columns.RelativeColumn(6); // Descrição (Maior para Paisagem)
                        columns.RelativeColumn(3); // Valor
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Data");
                        header.Cell().Element(CellStyle).Text("Tipo");
                        header.Cell().Element(CellStyle).Text("Categoria");
                        header.Cell().Element(CellStyle).Text("Subcategoria");
                        header.Cell().Element(CellStyle).Text("Descrição");
                        header.Cell().Element(CellStyle).AlignRight().Text("Valor");

                        static IContainer CellStyle(IContainer container)
                        {
                            return container
                                .DefaultTextStyle(x => x.SemiBold().FontColor(Colors.White))
                                .Background(Colors.Grey.Darken3)
                                .PaddingVertical(5)
                                .PaddingHorizontal(5);
                        }
                    });

                    foreach (var item in dados)
                    {
                        table.Cell().Element(RowStyle).Text(item.Data.ToString("dd/MM/yyyy"));
                        table.Cell().Element(RowStyle).Text(item.Tipo);
                        table.Cell().Element(RowStyle).Text(item.Categoria);
                        table.Cell().Element(RowStyle).Text(item.Subcategoria ?? string.Empty);
                        table.Cell().Element(RowStyle).Text(item.Descricao);

                        var valorFormatado = item.Valor.ToString("C", _cultureBr);

                        table.Cell().Element(RowStyle).AlignRight().Text(text =>
                        {
                            text.Span(valorFormatado)
                                .FontColor(item.Tipo == "Receita" ? Colors.Green.Medium : Colors.Red.Medium);
                        });

                        static IContainer RowStyle(IContainer container)
                        {
                            return container
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(5)
                                .PaddingHorizontal(5);
                        }
                    }
                });

                // ================= RODAPÉ =================
                page.Footer().Column(col =>
                {
                    var receitas = dados.Where(x => x.Tipo == "Receita").Sum(x => x.Valor);
                    var despesas = dados.Where(x => x.Tipo == "Despesa").Sum(x => x.Valor);

                    col.Item()
                        .PaddingTop(10)
                        .Background(Colors.Grey.Lighten4)
                        .Padding(10)
                        .Column(resumo =>
                        {
                            resumo.Item().Text("Resumo do Período:").Bold().FontSize(12);
                            resumo.Item().Text($"• Total de receitas: {receitas.ToString("C", _cultureBr)}").FontColor(Colors.Green.Darken2);
                            resumo.Item().Text($"• Total de despesas: {despesas.ToString("C", _cultureBr)}").FontColor(Colors.Red.Darken2);
                            resumo.Item().PaddingTop(5).Height(1).Background(Colors.Grey.Medium);
                            resumo.Item().PaddingTop(5).Text($"• Resultado: {(receitas - despesas).ToString("C", _cultureBr)}").Bold();
                        });

                    col.Item().PaddingTop(10).AlignRight().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            });
        });

        return documento.GeneratePdf();
    }

    public byte[] GerarRelatorioDespesasPorPeriodoPdf(IEnumerable<RelatorioDespesaCategoriaReadModel> dados, DateTime inicio, DateTime fim)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Verdana));

                // Cabeçalho
                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text(t => t.Span("RELATÓRIO DE DESPESAS POR CATEGORIA").FontSize(20).SemiBold());
                    col.Item().AlignCenter().Text(t => t.Span($"Período: {inicio:dd/MM/yyyy} a {fim:dd/MM/yyyy}").FontSize(12));
                    col.Item().PaddingTop(10).Height(1).Background(Colors.Black);
                });

                // Conteúdo
                page.Content().PaddingVertical(20).Column(mainCol =>
                {
                    mainCol.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(5); // Categoria
                            columns.RelativeColumn(3); // Valor Total
                            columns.RelativeColumn(2); // %
                            columns.RelativeColumn(3); // Nº Lançamentos
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Categoria");
                            header.Cell().Element(HeaderStyle).Text("Valor Total (R$)");
                            header.Cell().Element(HeaderStyle).AlignCenter().Text("% do Total");
                            header.Cell().Element(HeaderStyle).AlignCenter().Text("Nº Lançamentos");

                            static IContainer HeaderStyle(IContainer c) => c.Background(Colors.Grey.Lighten3).Padding(5);
                        });

                        foreach (var item in dados)
                        {
                            table.Cell().Element(RowStyle).Text(item.Categoria).Bold();
                            table.Cell().Element(RowStyle).Text(item.ValorTotal.ToString("C", _cultureBr));
                            table.Cell().Element(RowStyle).AlignCenter().Text($"{item.Percentual:N1}%");
                            table.Cell().Element(RowStyle).AlignCenter().Text(item.QuantidadeLancamentos.ToString());

                            static IContainer RowStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5);
                        }
                    });

                    // Resumo (UX Checkmarks)
                    mainCol.Item().PaddingTop(30).Column(resumo =>
                    {
                        resumo.Item().Text(t => t.Span("Resumo:").FontSize(14).SemiBold());

                        var total = dados.Sum(x => x.ValorTotal);
                        var maior = dados.OrderByDescending(x => x.ValorTotal).FirstOrDefault();

                        resumo.Item().PaddingTop(5).Text(t => {
                            t.Span("✓ ").FontColor(Colors.Blue.Medium).Bold();
                            t.Span("Total de despesas no período: ").SemiBold();
                            t.Span(total.ToString("C", _cultureBr));
                        });

                        resumo.Item().Text(t => {
                            t.Span("✓ ").FontColor(Colors.Blue.Medium).Bold();
                            t.Span("Categorias utilizadas: ").SemiBold();
                            t.Span(dados.Count().ToString());
                        });

                        if (maior != null)
                        {
                            resumo.Item().Text(t => {
                                t.Span("✓ ").FontColor(Colors.Blue.Medium).Bold();
                                t.Span("Maior despesa: ").SemiBold();
                                t.Span($"{maior.Categoria} ({maior.Percentual:N1}%) do total");
                            });
                        }
                    });
                });

                page.Footer().AlignRight().Text(t => {
                    t.Span("Página ");
                    t.CurrentPageNumber();
                });
            });
        });

        return documento.GeneratePdf();
    }

    public byte[] GerarRelatorioDespesasAnualPdf(IEnumerable<RelatorioDespesaAnualReadModel> dados, int ano)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily(Fonts.Verdana));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("RELATÓRIO ANUAL DE DESPESAS").FontSize(16).SemiBold();
                    col.Item().AlignCenter().Text($"Ano: {ano}").FontSize(10);
                    col.Item().PaddingTop(5).Height(1).Background(Colors.Black);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3); // Categoria
                        for (int i = 0; i < 12; i++) columns.RelativeColumn(1); // Meses
                        columns.RelativeColumn(1.5f); // Total
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderStyle).Text("Categoria");
                        string[] meses = { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" };
                        foreach (var mes in meses) header.Cell().Element(HeaderStyle).AlignCenter().Text(mes);
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Total Anual");

                        static IContainer HeaderStyle(IContainer c) => c.Background(Colors.Grey.Lighten3).Padding(2);
                    });

                    foreach (var item in dados)
                    {
                        table.Cell().Element(RowStyle).Text(item.CategoriaPai);
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Jan.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Fev.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Mar.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Abr.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Mai.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Jun.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Jul.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Ago.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Set.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Out.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Nov.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignCenter().Text(item.Dez.ToString("N0"));
                        table.Cell().Element(RowStyle).AlignRight().Text(item.TotalAnual.ToString("N0")).Bold();

                        static IContainer RowStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(2);
                    }
                });

                page.Footer().AlignRight().Text(t => t.CurrentPageNumber());
            });
        }).GeneratePdf();
    }

    public byte[] GerarRelatorioEvolucaoFinanceiraPdf(IEnumerable<RelatorioEvolucaoFinanceiraReadModel> dados,  int ano,  decimal saldoInicial) 
    {
        QuestPDF.Settings.License = LicenseType.Community;

        // Inicia o acumulado com o saldo histórico (Cadastro + Anos Anteriores)
        decimal acumulado = saldoInicial;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Verdana));

                // ================= CABEÇALHO =================
                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text(t => {
                        t.Span("RELATÓRIO ANUAL DE EVOLUÇÃO FINANCEIRA").FontSize(20).SemiBold();
                    });

                    col.Item().AlignCenter().Text(t => {
                        t.Span($"Ano: {ano}").FontSize(12);
                    });

                    col.Item().PaddingTop(10).Height(1).Background(Colors.Black);

                    // Opcional: Mostrar o saldo que veio do ano anterior logo no topo
                    col.Item().PaddingTop(5).AlignRight().Text(t => {
                        t.Span("Saldo Inicial em 01/01: ").FontSize(9).Italic();
                        t.Span(saldoInicial.ToString("C", _cultureBr)).FontSize(9).Bold();
                    });
                });

                // ================= CONTEÚDO (TABELA) =================
                page.Content().PaddingVertical(20).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3); // Mês
                        columns.RelativeColumn(3); // Receitas
                        columns.RelativeColumn(3); // Despesas
                        columns.RelativeColumn(3); // Saldo Mês
                        columns.RelativeColumn(3); // Saldo Acumulado
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderStyle).Text("Mês");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Receitas");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Despesas");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Saldo do Mês");
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Saldo Acumulado");

                        static IContainer HeaderStyle(IContainer c) =>
                            c.Background(Colors.Grey.Lighten3).Padding(5).DefaultTextStyle(x => x.SemiBold());
                    });

                    foreach (var item in dados)
                    {
                        // Atualiza o acumulado somando o resultado do mês corrente
                        acumulado += item.SaldoMes;

                        table.Cell().Element(RowStyle).Text(item.NomeMes);

                        table.Cell().Element(RowStyle).AlignRight().Text(item.Receitas.ToString("C", _cultureBr));

                        table.Cell().Element(RowStyle).AlignRight().Text(item.Despesas.ToString("C", _cultureBr));

                        // Saldo do Mês (Verde para positivo, Vermelho para negativo)
                        table.Cell().Element(RowStyle).AlignRight().Text(text => {
                            var cor = item.SaldoMes >= 0 ? Colors.Green.Medium : Colors.Red.Medium;
                            text.Span(item.SaldoMes >= 0 ? "+" : "").FontColor(cor);
                            text.Span(item.SaldoMes.ToString("C", _cultureBr)).FontColor(cor);
                        });

                        // Saldo Acumulado (Saúde financeira total no momento)
                        table.Cell().Element(RowStyle).AlignRight().Text(text => {
                            var corAcumulado = acumulado >= 0 ? Colors.Black : Colors.Red.Medium;
                            text.Span(acumulado.ToString("C", _cultureBr)).FontColor(corAcumulado).SemiBold();
                        });

                        static IContainer RowStyle(IContainer c) =>
                            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5);
                    }

                    // ---------- LINHA DE TOTAIS ----------
                    var totalReceitas = dados.Sum(x => x.Receitas);
                    var totalDespesas = dados.Sum(x => x.Despesas);
                    var resultadoAno = totalReceitas - totalDespesas;

                    table.Cell().Element(TotalStyle).Text("Total do Ano").Bold();
                    table.Cell().Element(TotalStyle).AlignRight().Text(totalReceitas.ToString("C", _cultureBr)).Bold();
                    table.Cell().Element(TotalStyle).AlignRight().Text(totalDespesas.ToString("C", _cultureBr)).Bold();
                    table.Cell().Element(TotalStyle).AlignRight().Text(resultadoAno.ToString("C", _cultureBr)).Bold();

                    // O acumulado final deve ser o valor da última linha
                    table.Cell().Element(TotalStyle).AlignRight().Text(acumulado.ToString("C", _cultureBr)).Bold();

                    static IContainer TotalStyle(IContainer c) =>
                        c.Background(Colors.Grey.Lighten2).Padding(5);
                });

                // ================= RODAPÉ =================
                page.Footer().AlignRight().Text(t => {
                    t.Span("Página ");
                    t.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }

    public byte[] GerarRelatorioOrcamentoAnualPdf(IEnumerable<RelatorioOrcamentoAnualReadModel> dados, int ano)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily(Fonts.Verdana));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text("RELATÓRIO ANUAL DE ORÇAMENTO").FontSize(16).SemiBold();
                    col.Item().AlignCenter().Text("Planejado (Estimado) x Realizado").FontSize(10);
                    col.Item().AlignCenter().Text($"Ano: {ano}").FontSize(9);
                    col.Item().PaddingTop(5).Height(1).Background(Colors.Black);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2); // Categoria
                        columns.RelativeColumn(1.5f); // Tipo
                        for (int i = 0; i < 12; i++) columns.RelativeColumn(1);
                        columns.RelativeColumn(1.5f); // Total
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderStyle).Text("Categoria");
                        header.Cell().Element(HeaderStyle).Text("Tipo");
                        foreach (var mes in new[] { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez" })
                            header.Cell().Element(HeaderStyle).AlignCenter().Text(mes);
                        header.Cell().Element(HeaderStyle).AlignRight().Text("Total");
                    });

                    foreach (var grupo in dados.GroupBy(x => x.Categoria))
                    {
                        var estimado = grupo.FirstOrDefault(x => x.Tipo == "Estimado") ?? new RelatorioOrcamentoAnualReadModel { Tipo = "Estimado" };
                        var realizado = grupo.FirstOrDefault(x => x.Tipo == "Realizado") ?? new RelatorioOrcamentoAnualReadModel { Tipo = "Realizado" };

                        // Linha Estimado
                        table.Cell().RowSpan(2).Element(RowStyle).Text(grupo.Key).SemiBold();
                        table.Cell().Element(RowStyle).Text("Estimado");
                        RenderValores(table, estimado);

                        // Linha Realizado
                        table.Cell().Element(RowStyle).Text("Realizado").FontColor(Colors.Blue.Medium);
                        RenderValores(table, realizado);
                    }

                    // Rodapé com Totais Gerais (Soma vertical de todas as categorias)
                    RenderTotaisGerais(table, dados);
                });
            });
        }).GeneratePdf();                
    }

    private void RenderValores(TableDescriptor table, RelatorioOrcamentoAnualReadModel row)
    {
        decimal[] meses = { row.Jan, row.Fev, row.Mar, row.Abr, row.Mai, row.Jun, row.Jul, row.Ago, row.Set, row.Out, row.Nov, row.Dez };
        foreach (var v in meses)
            table.Cell().Element(RowStyle).AlignCenter().Text(v.ToString("N0"));

        table.Cell().Element(RowStyle).AlignRight().Text(row.Total.ToString("N0")).Bold();
    }

    private void RenderTotaisGerais(TableDescriptor table, IEnumerable<RelatorioOrcamentoAnualReadModel> dados)
    {
        var tipos = new[] { "Estimado", "Realizado" };

        foreach (var tipo in tipos)
        {
            var somaTipo = new RelatorioOrcamentoAnualReadModel
            {
                Tipo = tipo,
                Jan = dados.Where(x => x.Tipo == tipo).Sum(x => x.Jan),
                Fev = dados.Where(x => x.Tipo == tipo).Sum(x => x.Fev),
                Mar = dados.Where(x => x.Tipo == tipo).Sum(x => x.Mar),
                Abr = dados.Where(x => x.Tipo == tipo).Sum(x => x.Abr),
                Mai = dados.Where(x => x.Tipo == tipo).Sum(x => x.Mai),
                Jun = dados.Where(x => x.Tipo == tipo).Sum(x => x.Jun),
                Jul = dados.Where(x => x.Tipo == tipo).Sum(x => x.Jul),
                Ago = dados.Where(x => x.Tipo == tipo).Sum(x => x.Ago),
                Set = dados.Where(x => x.Tipo == tipo).Sum(x => x.Set),
                Out = dados.Where(x => x.Tipo == tipo).Sum(x => x.Out),
                Nov = dados.Where(x => x.Tipo == tipo).Sum(x => x.Nov),
                Dez = dados.Where(x => x.Tipo == tipo).Sum(x => x.Dez)
            };

            table.Cell().Element(FooterStyle).Text(tipo == "Estimado" ? "TOTAL" : "").Bold();
            table.Cell().Element(FooterStyle).Text(tipo).Bold();

            decimal[] meses = { somaTipo.Jan, somaTipo.Fev, somaTipo.Mar, somaTipo.Abr, somaTipo.Mai, somaTipo.Jun, somaTipo.Jul, somaTipo.Ago, somaTipo.Set, somaTipo.Out, somaTipo.Nov, somaTipo.Dez };
            foreach (var v in meses)
                table.Cell().Element(FooterStyle).AlignCenter().Text(v.ToString("N0")).Bold();

            table.Cell().Element(FooterStyle).AlignRight().Text(somaTipo.Total.ToString("N0")).Bold();
        }
    }

    static IContainer HeaderStyle(IContainer c) => c.Background(Colors.Grey.Darken3).Padding(2).DefaultTextStyle(x => x.FontColor(Colors.White).SemiBold());
    static IContainer RowStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(2);
    static IContainer FooterStyle(IContainer c) => c.Background(Colors.Grey.Lighten4).BorderTop(1).BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(2);
}