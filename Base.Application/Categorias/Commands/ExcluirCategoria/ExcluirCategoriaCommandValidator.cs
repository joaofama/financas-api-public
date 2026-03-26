using FluentValidation;

namespace Base.Application.Categorias.Commands.ExcluirCategoria
{
    public class ExcluirCategoriaCommandValidator
        : AbstractValidator<ExcluirCategoriaCommand>
    {
        public ExcluirCategoriaCommandValidator()
        {
            RuleFor(x => x.CategoriaUuid)
                .NotEmpty()
                .WithMessage("Categoria inválida.");
        }
    }
}
