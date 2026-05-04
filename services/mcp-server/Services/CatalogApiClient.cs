using System.Net.Http.Json;
using System.Text.Json;

namespace McpServer.Services;

public interface ICatalogApiClient
{
    Task<string> SearchMoviesAsync(string? query, int page, int pageSize, CancellationToken ct = default);
    Task<string> GetMovieDetailsAsync(string movieId, CancellationToken ct = default);
    Task<string> ListReviewsAsync(string movieId, CancellationToken ct = default);
    Task<string> AddReviewAsync(string movieId, int rating, string author, string comment, CancellationToken ct = default);
}

public sealed class CatalogApiClient(IHttpClientFactory httpClientFactory) : ICatalogApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public async Task<string> SearchMoviesAsync(string? query, int page, int pageSize, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("movies");
        var url = $"movies?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(query))
            url += $"&q={Uri.EscapeDataString(query)}";

        using var response = await client.GetAsync(url, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return Error("search_movies", (int)response.StatusCode, body);

        return body;
    }

    public async Task<string> GetMovieDetailsAsync(string movieId, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("movies");
        using var response = await client.GetAsync($"movies/{Uri.EscapeDataString(movieId)}", ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return Error("get_movie_details", (int)response.StatusCode, body);

        return body;
    }

    public async Task<string> ListReviewsAsync(string movieId, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("reviews");
        using var response = await client.GetAsync($"reviews?movieId={Uri.EscapeDataString(movieId)}", ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return Error("list_reviews", (int)response.StatusCode, body);

        return body;
    }

    public async Task<string> AddReviewAsync(string movieId, int rating, string author, string comment, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("reviews");
        using var response = await client.PostAsJsonAsync(
            "reviews",
            new { movieId, rating, author, comment },
            JsonOptions,
            ct);

        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return Error("add_review", (int)response.StatusCode, body);

        return body;
    }

    private static string Error(string tool, int status, string detail) =>
        JsonSerializer.Serialize(new { error = true, tool, status, detail }, JsonOptions);
}
