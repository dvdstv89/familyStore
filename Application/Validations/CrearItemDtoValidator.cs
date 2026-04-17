using FluentValidation;
using Shared.DTOs.Item;

namespace Negocio.Validations
{
    public class CrearItemDtoValidator : AbstractValidator<CrearItemDto>
    {
        public CrearItemDtoValidator()
        {
            RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

            RuleFor(x => x.Tipo)
                .IsInEnum().WithMessage("Tipo inválido");
           
            RuleFor(x => x.CategoriaId)
                .NotNull().WithMessage("La categoría es obligatoria");
        }
    }
}