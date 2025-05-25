using FluentValidation;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Validation;

public class RecipeDtoValidator : AbstractValidator<RecipeDto>
{
    public RecipeDtoValidator(IValidator<RecipeIngredientDto> ingValidator/*, IValidator<InstructionDto> instrValidator*/)
    {
        RuleFor(x => x.Name)
          .NotEmpty().WithMessage("Receptnamn får inte vara tomt.")
          .MaximumLength(100).WithMessage("Receptnamn får inte vara längre än 100 tecken.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Beskrivningen får inte vara längre än 500 tecken.");

        RuleFor(x => x.Servings)
            .InclusiveBetween(1, 9999)
            .WithMessage("Antal portioner måste vara mellan 1 och 9999.");
        
        RuleFor(x => x.ActiveMinutes)
            .InclusiveBetween(1, 999999)
            .WithMessage("Aktiv tid måste vara mellan 1 och 999 999 minuter.");
        
        RuleFor(x => x.TotalMinutes)
            .InclusiveBetween(1, 999999)
            .WithMessage("Total tid måste vara mellan 1 och 999 999 minuter.");

        RuleFor(x => x.RecipeIngredientSets)
            .NotEmpty().WithMessage("Receptet måste ha minst en ingredienslista.");

        RuleFor(x => x.Instructions)
            .NotEmpty().WithMessage("Receptet måste ha instruktioner.");

        RuleFor(x => x.Images)
            .Must(imgs => imgs == null || imgs.Count <= 10)
            .WithMessage("Max 10 bilder är tillåtna.");

        RuleFor(x => x.RecipeTags)
            .Must(tags => tags == null || tags.Count <= 30)
            .WithMessage("Max 30 taggar är tillåtna.");

        // Run nested validators
        RuleForEach(x => x.RecipeIngredientSets)
            .ChildRules(set =>
            {
                // TODO ska man ha separata validators som med .SetValidator nedanför, eller skriva det direkt här inne som med title?

                // Each set must have a title (optional)
                set.RuleFor(rs => rs.Title)
                   .NotNull().WithMessage("Ingrediensgruppen måste ha en rubrik.");

                // And within that set, validate each RecipeIngredientDto
                set.RuleForEach(rs => rs.RecipeIngredients)
                   .SetValidator(ingValidator);
            });
    }
}