using FluentValidation;

namespace Base.Application.Categorias.Commands.CriarCategoria
{
    public class CriarCategoriaCommandValidator
            : AbstractValidator<CriarCategoriaCommand>
    {
        public CriarCategoriaCommandValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Tipo)
                .Must(t => t == "E" || t == "S")
                .WithMessage("Tipo deve ser 'E' (Entrada) ou 'S' (Saida).");

            RuleFor(x => x.UsuarioUuid)
                .NotEmpty();
        }
    }
}

