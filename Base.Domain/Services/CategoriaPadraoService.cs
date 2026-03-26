using Base.Domain.Aggregates;
using Base.Domain.Interfaces.Services;

namespace Base.Domain.Services
{
    public class CategoriaPadraoService : ICategoriaPadraoService
    {
        public IEnumerable<Categoria> GerarCategoriasPadrao(int usuarioId)
        {
            var lista = new List<Categoria>();

            // ====================================================================
            // 1. RECEITAS (Tipo 'E') - Sem subcategorias
            // ====================================================================
            var receitas = new[]
            {
                ("SALÁRIO", "wallet"),
                ("ALUGUEL", "home"),
                ("FREELANCE", "briefcase"),
                ("COMISSÃO", "percent"),
                ("BONUS", "award"),
                ("INVESTIMENTOS", "trending-up"),
                ("DIVIDENDOS", "bar-chart-3"),
                ("JUROS", "line-chart"),
                ("REEMBOLSO", "rotate-ccw"),
                ("PRESENTES", "gift"),
                ("PREMIAÇÃO", "trophy"),
                ("VENDA DE BENS", "shopping-bag"),
                ("OUTROS", "more-horizontal")
            };

            foreach (var (nome, icone) in receitas)
            {
                // PaiId é null, Tipo é 'E'
                lista.Add(new Categoria(nome, "E", icone, usuarioId, null));
            }

            // ====================================================================
            // 2. DESPESAS (Tipo 'S') - Com Hierarquia (Agregados)
            // ====================================================================

            // Função auxiliar para criar Pai e adicionar Filhos automaticamente
            void CriarDespesa(string nomePai, string iconePai, params (string nome, string icone)[] filhos)
            {
                var pai = new Categoria(nomePai, "S", iconePai, usuarioId, null);

                foreach (var filho in filhos)
                {
                    // O método AdicionarSubcategoria da entidade cuida de criar o objeto filho
                    pai.AdicionarSubcategoria(filho.nome, filho.icone);
                }

                lista.Add(pai);
            }

            // --- ALIMENTAÇÃO ---
            CriarDespesa("ALIMENTAÇÃO", "utensils",
                ("MERCADO", "shopping-cart"),
                ("RESTAURANTE", "utensils"),
                ("LANCHONETE", "sandwich"),
                ("IFOOD", "bike"),
                ("PADARIA", "croissant"),
                ("PIZZARIA", "pizza"),
                ("DOCERIA", "cake"),
                ("SORVETERIA", "ice-cream"),
                ("SACOLÃO", "shopping-basket"),
                ("FRUTARIA", "apple"),
                ("OUTROS", "more-horizontal"));

            // --- ANIMAIS ---
            CriarDespesa("ANIMAIS", "paw-print",
                ("BANHO E TOSA", "scissors"),
                ("REMÉDIO", "pill"),
                ("RAÇÃO", "bone"),
                ("VACINA", "syringe"),
                ("VETERINARIO", "stethoscope"),
                ("PETISCO", "cookie"),
                ("OUTROS", "more-horizontal"));

            // --- AUTOMÓVEL ---
            CriarDespesa("AUTOMÓVEL", "car",
                ("ACESSÓRIOS", "settings"),
                ("COMBUSTIVEL", "fuel"),
                ("FINANCIAMENTO", "credit-card"),
                ("IPVA", "file-text"),
                ("LICENCIAMENTO", "clipboard-check"),
                ("MANUTENÇÃO", "wrench"),
                ("MULTA", "alert-triangle"),
                ("PEDAGIO", "road"),
                ("SEGURO", "shield-check"),
                ("UBER", "car"),
                ("OUTROS", "more-horizontal"));

            // --- BANCO ---
            CriarDespesa("BANCO", "landmark",
                ("TARIFAS", "receipt"),
                ("PACOTE", "layers"),
                ("JUROS", "percent"),
                ("OUTROS", "more-horizontal"));

            // --- BEM-ESTAR ---
            CriarDespesa("BEM-ESTAR", "heart",
                ("ACADEMIA", "dumbbell"),
                ("MASSAGEM", "hand-heart"),
                ("OUTROS", "more-horizontal"));

            // --- CUIDADOS PESSOAIS ---
            CriarDespesa("CUIDADOS PESSOAIS", "scissors",
                ("CABELO", "scissors"),
                ("ROUPA", "shirt"),
                ("OUTROS", "more-horizontal"));

            // --- DIVERSÃO ---
            CriarDespesa("DIVERSÃO", "gamepad-2",
                ("CINEMA", "film"),
                ("COMPUTADOR", "monitor"),
                ("MUSICA", "music"),
                ("LIVRO", "book-open"),
                ("VIAGEM", "plane"),
                ("CELULAR", "smartphone"),
                ("FESTA", "party-popper"),
                ("OUTROS", "more-horizontal"));

            // --- DÍVIDAS ---
            CriarDespesa("DIVIDAS", "alert-triangle",
                ("CARTAO DE CREDITO", "credit-card"),
                ("EMPRESTIMO", "hand-coins"),
                ("OUTROS", "more-horizontal"));

            // --- EDUCAÇÃO ---
            CriarDespesa("EDUCAÇÃO", "graduation-cap",
                ("CURSO", "book-open"),
                ("FACULDADE", "graduation-cap"),
                ("IDIOMA", "languages"),
                ("OUTROS", "more-horizontal"));

            // --- FILANTROPIA ---
            CriarDespesa("FILANTROPIA", "hand-heart",
                ("CARIDADE", "hand-heart"),
                ("PRESENTES", "gift"),
                ("OUTROS", "more-horizontal"));

            // --- MORADIA ---
            CriarDespesa("MORADIA", "home",
                ("AGUA", "droplets"),
                ("LUZ", "zap"),
                ("GAS", "flame"),
                ("INTERNET", "wifi"),
                ("IPTU", "file-text"),
                ("OUTROS", "more-horizontal"));

            // --- SAÚDE ---
            CriarDespesa("SAÚDE", "heart-pulse",
                ("CONVENIO", "shield-plus"),
                ("MÉDICO", "stethoscope"),
                ("REMEDIO", "pill"),
                ("DENTISTA", "tooth"),
                ("PSICOLOGO", "brain"),
                ("OUTROS", "more-horizontal"));

            return lista;
        }
    }
}