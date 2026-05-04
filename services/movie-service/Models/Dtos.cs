namespace MovieService.Models;

public record MovieCreateDto(
    string Title,
    int Year,
    string Genre,
    string Director,
    string Description,
    string? PosterUrl);

public record MovieUpdateDto(
    string Title,
    int Year,
    string Genre,
    string Director,
    string Description,
    string? PosterUrl);

public record PagedMoviesDto(
    IReadOnlyList<Movie> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);
