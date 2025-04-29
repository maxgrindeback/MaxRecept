using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Components.ViewModels;

public class AdminIngredientViewModel : IngredientDto
{
    public string IngredientCategoryIdString
    {
        get => IngredientCategoryId.ToString();
        set
        {
            if (int.TryParse(value, out var id))
            {
                IngredientCategoryId = id;
            }
        }
    }
    public bool HasUnsavedChanges { get; set; } = false;
}
