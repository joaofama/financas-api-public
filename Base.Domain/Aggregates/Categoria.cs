using Base.Domain.Core;

namespace Base.Domain.Aggregates
{
    public class Categoria : AggregateRoot
    {
        // Propriedades Primitivas
        public int Id { get; private set; }
        public Guid Uuid { get; private set; }
        public string Nome { get; private set; }
        public string Tipo { get; private set; } // E = Entrada (Receita) | S = Saída (Despesa)
        public string Icone { get; private set; }
        public int UsuarioId { get; private set; }

        // Chave Estrangeira do Pai (Pode ser nulo se for categoria raiz)
        public int? CategoriaPaiId { get; private set; }

        // =================================================================
        // PROPRIEDADES DE NAVEGAÇÃO (ESSENCIAIS PARA O EF CORE)
        // =================================================================

        // Navegação para cima (Pai)
        public virtual Categoria? CategoriaPai { get; private set; }

        // Navegação para baixo (Filhos)
        // Inicializamos a lista interna para poder adicionar itens nela
        private readonly List<Categoria> _subcategorias = new();

        // Expomos como IReadOnlyCollection para proteger a lista de limpezas externas
        public virtual IReadOnlyCollection<Categoria> Subcategorias => _subcategorias.AsReadOnly();

        // =================================================================
        // CONSTRUTORES
        // =================================================================

        // Construtor vazio para o EF Core materializar o objeto
        protected Categoria() { }

        // Construtor principal para criar novas categorias
        public Categoria(
            string nome,
            string tipo,
            string icone,
            int usuarioId,
            int? categoriaPaiId = null)
        {
            Uuid = Guid.NewGuid();
            Nome = nome;
            Tipo = tipo;
            Icone = icone;
            UsuarioId = usuarioId;
            CategoriaPaiId = categoriaPaiId;
        }

        // =================================================================
        // MÉTODOS DE DOMÍNIO (COMPORTAMENTOS)
        // =================================================================

        public void AtualizarNome(string nome, string icone)
        {
            Nome = nome;
            Icone = icone;
        }

        /// <summary>
        /// Cria uma nova categoria filha vinculada a esta categoria pai.
        /// O EF Core detecta que o objeto foi adicionado na lista _subcategorias 
        /// e faz o vínculo automático na hora de salvar.
        /// </summary>
        public void AdicionarSubcategoria(string nome, string icone)
        {
            // Regra de Negócio: 
            // A subcategoria herda o TIPO (Despesa/Receita) e o USUÁRIO da categoria Pai.
            // Passamos 'null' no paiId porque o vínculo será feito via objeto na lista.
            var subcategoria = new Categoria(
                nome: nome,
                tipo: this.Tipo,
                icone: icone,
                usuarioId: this.UsuarioId,
                categoriaPaiId: null
            );

            _subcategorias.Add(subcategoria);
        }
    }
}