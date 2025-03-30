namespace MaxRecept.Domain.DTOs;

public class RecipeRating
{
    public double Rating { get; set; }
    public int UserRating { get; set; } // 0 by default, means the user has not rated it
    public int NumberOfRatings { get; set; }
}