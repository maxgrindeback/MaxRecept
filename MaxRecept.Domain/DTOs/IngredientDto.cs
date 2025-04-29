namespace MaxRecept.Domain.DTOs;

public class IngredientDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IngredientCategoryId { get; set; }

    // For admin page:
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