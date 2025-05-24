namespace MaxRecept.WebUI.Utilities;

public static class UrlBuilder
{
    private const string DefaultSortBy = "rating";
    private const string DefaultSortOrder = "desc";

    /// <summary>
    /// Builds a search URL with optional query parameters.
    /// </summary>
    /// <param name="baseUri">The base URI (e.g. "/Search")</param>
    /// <param name="query">The search query string.</param>
    /// <param name="onlyLiked">Indicates if only liked recipes should be shown.</param>
    /// <param name="sortBy">What to sort result by. Should be one of the strings in the enum SortByValues</param>
    /// <param name="sortOrder">Ascending or descending. Should be one of the strings in the enum SortOrderValues (asc or desc)</param>
    /// <param name="recipeTagIds">Ids of tags</param>
    /// <param name="ingredientIds">Ids of ingredients</param>
    /// <param name="matchAllIngredients">True if all ingredients should be required in all results, false if each result only needs to have one of the ingredients</param>
    /// <returns>A URL string with the specified parameters.</returns>
    public static string BuildSearchUrl(string baseUri, string? query = null, bool onlyLiked = false, string? sortBy = null, string? sortOrder = null, IEnumerable<string>? recipeTagIds = null, IEnumerable<string>? ingredientIds = null, bool matchAllIngredients = false)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(query))
        {
            queryParams.Add($"q={query}");
        }

        if (onlyLiked)
        {
            queryParams.Add("onlyLiked=true");
        }

        if (!string.IsNullOrWhiteSpace(sortBy) && sortBy.ToLower() != DefaultSortBy)
        {
            queryParams.Add($"sortBy={sortBy}");
        }

        if (!string.IsNullOrWhiteSpace(sortOrder) && sortOrder.ToLower() != DefaultSortOrder)
        {
            queryParams.Add($"sortOrder={sortOrder}");
        }

        if (recipeTagIds != null && recipeTagIds.Any())
        {
            queryParams.Add($"tags={string.Join(",", recipeTagIds)}");
        }

        if (ingredientIds != null && ingredientIds.Any())
        {
            queryParams.Add($"ingredients={string.Join(",", ingredientIds)}");
        }

        if (matchAllIngredients)
        {
            queryParams.Add("matchAllIngredients=true");
        }

        if (queryParams.Any())
        {
            return $"{baseUri}?{string.Join("&", queryParams)}";
        }

        return baseUri;
    }
}