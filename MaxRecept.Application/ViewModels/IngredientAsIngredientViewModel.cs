using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.ViewModels;

public class IngredientAsIngredientViewModel : RecipeIngredientViewModel
{
    public IngredientViewModel? Ingredient { get; set; }

	public IEnumerable<AutocompleteOption> IngredientAutocomplete
	{
		get => new List<AutocompleteOption> { new AutocompleteOption(Ingredient.Id.ToString(), Ingredient.Name) };
		set
		{
			var selectedOption = value?.FirstOrDefault();
			if (selectedOption != null)
			{
				Ingredient.Id = int.Parse(selectedOption.Id);
				Ingredient.Name = selectedOption.Label;
			}
		}
	}
}
