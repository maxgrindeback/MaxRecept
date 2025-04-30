using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Components.ViewModels;

public class ViewRecipeViewModel : ViewRecipeDto
{
    public string SelectedServings
    {
        get => Servings.ToString();
        set
        {
            if (int.TryParse(value, out var result))
            {
                Servings = result;
            }
        }
    }
}
