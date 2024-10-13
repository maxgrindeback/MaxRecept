namespace MaxRecept.WebUI.Utilities;

public static class UrlBuilder
{
    /// <summary>
    /// Builds a search URL with optional query parameters.
    /// </summary>
    /// <param name="baseUri">The base URI (e.g. "/Search")</param>
    /// <param name="query">The search query string.</param>
    /// <param name="onlyLiked">Indicates if only liked recipes should be shown.</param>
    /// <returns>A URL string with the specified parameters.</returns>
    public static string BuildSearchUrl(string baseUri, string? query = null, bool onlyLiked = false)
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

        if (queryParams.Any())
        {
            return $"{baseUri}?{string.Join("&", queryParams)}";
        }

        return baseUri; // No query params
    }
}