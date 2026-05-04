using System.ComponentModel;
using McpServer.Services;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;

namespace McpServer;

[McpServerToolType]
internal static class CatalogMcpTools
{
    [McpServerTool(Name = "search_movies", Title = "Search movies", Destructive = false, Idempotent = true, ReadOnly = true)]
    [Description("Lists movies with optional case-insensitive title search and server-side pagination.")]
    internal static async Task<string> SearchMovies(
        [Description("Optional substring to match against movie titles")] string? query,
        [Description("1-based page index")] int page,
        [Description("Items per page (1–100)")] int pageSize,
        [FromServices] ICatalogApiClient api,
        CancellationToken cancellationToken)
        => await api.SearchMoviesAsync(query, page <= 0 ? 1 : page, pageSize <= 0 ? 10 : pageSize, cancellationToken);

    [McpServerTool(Name = "get_movie_details", Title = "Get movie details", Destructive = false, Idempotent = true, ReadOnly = true)]
    [Description("Returns a single movie document by MongoDB ObjectId string.")]
    internal static async Task<string> GetMovieDetails(
        [Description("Movie id (MongoDB ObjectId hex string)")] string movieId,
        [FromServices] ICatalogApiClient api,
        CancellationToken cancellationToken)
        => await api.GetMovieDetailsAsync(movieId, cancellationToken);

    [McpServerTool(Name = "list_reviews", Title = "List reviews for a movie", Destructive = false, Idempotent = true, ReadOnly = true)]
    [Description("Returns all reviews for the given movie id, newest first.")]
    internal static async Task<string> ListReviews(
        [Description("Movie id (MongoDB ObjectId hex string)")] string movieId,
        [FromServices] ICatalogApiClient api,
        CancellationToken cancellationToken)
        => await api.ListReviewsAsync(movieId, cancellationToken);

    [McpServerTool(Name = "add_review", Title = "Add a review", Destructive = false, Idempotent = false, ReadOnly = false)]
    [Description("Creates a review for a movie. Rating must be between 1 and 5.")]
    internal static async Task<string> AddReview(
        [Description("Movie id")] string movieId,
        [Description("Star rating 1–5")] int rating,
        [Description("Reviewer name")] string author,
        [Description("Review text")] string comment,
        [FromServices] ICatalogApiClient api,
        CancellationToken cancellationToken)
        => await api.AddReviewAsync(movieId, rating, author, comment, cancellationToken);
}
