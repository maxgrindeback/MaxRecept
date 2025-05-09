using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Components.ViewModels;

public class ViewRecipeViewModel : RecipeDto
{
    public string SelectedServings
    {
        get => _selectedServings.ToString();
        set
        {
            if (int.TryParse(value, out var result))
            {
                _selectedServings = result;
            }
        }
    }
    private int _selectedServings;
}
