using FluentValidation;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Validation;

public class RecipeIngredientDtoValidator : AbstractValidator<RecipeIngredientDto>
{
    public RecipeIngredientDtoValidator()
    {
        RuleFor(x => x.Quantity)
          .GreaterThan(0).WithMessage("Mängd måste vara större än 0.")
          .LessThan(10000).WithMessage("Mängd får max vara {ComparisonValue}.");

        RuleFor(x => x.Unit)
          .NotNull().WithMessage("Enhet måste väljas.");

        // TODO måste finnas ingrediens. Måste valideras från Ingredientasingredient eller recipeasingredient
    }
}