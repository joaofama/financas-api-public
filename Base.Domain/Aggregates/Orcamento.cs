using Base.Domain.Core;
using Base.Domain.Exceptions;

namespace Base.Domain.Aggregates
{
    public class Orcamento : AggregateRoot
    {
        public int UsuarioId { get; private set; }
        public int CategoriaId { get; private set; }
        public int Ano { get; private set; }
        public int Mes { get; private set; }
        public string Tipo { get; private set; }
        public decimal Valor { get; private set; }

        protected Orcamento() { }

        public Orcamento(int usuarioId, int categoriaId, int ano, int mes, string tipo, decimal valor)
        {
            UsuarioId = usuarioId;
            CategoriaId = categoriaId;
            Ano = ano;
            Mes = mes;
            Tipo = tipo;
            AtualizarValor(valor);
        }

        public void AtualizarValor(decimal valor)
        {
            if (valor <= 0)
                throw new DomainException("Valor do orçamento deve ser maior que zero.");

            Valor = valor;
        }

        public void Atualizar(int categoriaId, int ano, int mes, string tipo, decimal valor)
        {
            CategoriaId = categoriaId;
            Ano = ano;
            Mes = mes;
            Tipo = tipo;

            AtualizarValor(valor);
        }

    }

}
