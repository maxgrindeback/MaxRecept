using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.ViewModels;

public class RecipeAsIngredientViewModel : RecipeIngredientViewModel
{
    public RecipeViewModel? UsedRecipe { get; set; }

	public IEnumerable<AutocompleteOption> UsedRecipeAutocomplete
	{
		get => new List<AutocompleteOption> { new AutocompleteOption(UsedRecipe.Id.ToString(), UsedRecipe.Name) };
		set
		{
			var selectedOption = value?.FirstOrDefault();
			if (selectedOption != null)
			{
				UsedRecipe.Id = int.Parse(selectedOption.Id);
				UsedRecipe.Name = selectedOption.Label;
			}
		}
	}
}