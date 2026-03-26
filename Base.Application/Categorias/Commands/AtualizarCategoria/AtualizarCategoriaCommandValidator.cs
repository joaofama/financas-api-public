using FluentValidation;

namespace Base.Application.Categorias.Commands.AtualizarCategoria
{
    public class AtualizarCategoriaCommandValidator
            : AbstractValidator<AtualizarCategoriaCommand>
    {
        public AtualizarCategoriaCommandValidator()
        {
            RuleFor(x => x.CategoriaUuid)
                .NotEmpty();

            RuleFor(x => x.Nome)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
