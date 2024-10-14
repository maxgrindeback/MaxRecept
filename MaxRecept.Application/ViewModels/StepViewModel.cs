namespace MaxRecept.Application.ViewModels;

public class StepViewModel
{
    public int Id { get; set; }
    public int StepNumber { get; set; }
    public string Text { get; set; } = string.Empty;
    public IEnumerable<int> StepRecipeIngredientIds { get; set; } = new List<int>();
    public string ImageUrl { get; set; } = string.Empty;
}