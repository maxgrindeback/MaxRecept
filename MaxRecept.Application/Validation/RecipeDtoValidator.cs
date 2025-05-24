using FluentValidation;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Validation;

public class RecipeDtoValidator : AbstractValidator<RecipeDto>
{
    public RecipeDtoValidator(IValidator<RecipeIngredientDto> ingValidator/*, IValidator<InstructionDto> instrValidator*/)
    {
        RuleFor(x => x.Name)
          .NotEmpty().WithMessage("Receptnamn får inte vara tomt.");

        RuleFor(x => x.Servings)
          .GreaterThan(0).WithMessage("Antal portioner måste vara minst 1.");

        RuleFor(x => x.RecipeIngredientSets)
          .NotEmpty().WithMessage("Receptet måste ha minst en ingredienslista.");


        // TODO kolla att det finns en ingrediens

        // TODO kolla att det finns steps och steglista

        // Run nested validators
        RuleForEach(x => x.RecipeIngredientSets)
            .ChildRules(set =>
            {
                // Each set must have a title (optional)
                set.RuleFor(rs => rs.Title)
                   .NotNull().WithMessage("Ingrediensgruppen måste ha en rubrik.");

                // And within that set, validate each RecipeIngredientDto
                set.RuleForEach(rs => rs.RecipeIngredients)
                   .SetValidator(ingValidator);
            });
    }
}