using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Components.ViewModels;

public class ViewRecipeViewModel : RecipeDto
{
    // TODO allt detta kan finnas i ViewRecipe.razor.cs

    // Formatting the time to make the recipe
    public string ActiveMinutesFormatted => FormatTime(ActiveMinutes);
    public string TotalMinutesFormatted => FormatTime(TotalMinutes);

    private static string FormatTime(int minutes)
    {
        if (minutes < 60)
            return $"{minutes} minuter";

        int hours = minutes / 60;
        int remainingMinutes = minutes % 60;

        string hourPart = hours == 1 ? "1 timme" : $"{hours} timmar";

        return remainingMinutes == 0
            ? hourPart
            : $"{hourPart} {remainingMinutes} minuter";
    }
}
