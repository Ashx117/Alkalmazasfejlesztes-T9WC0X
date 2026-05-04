using MovieService.Models;
using MongoDB.Driver;

namespace MovieService.Data;

public interface IMovieRepository
{
    Task<long> CountAllAsync(CancellationToken ct = default);
    Task<PagedMoviesDto> SearchAsync(string? query, int page, int pageSize, CancellationToken ct = default);
    Task<Movie?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<string> CreateAsync(Movie movie, CancellationToken ct = default);
    Task<bool> UpdateAsync(string id, Movie movie, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}

public class MovieRepository : IMovieRepository
{
    private readonly IMongoCollection<Movie> _collection;

    public MovieRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Movie>("movies");
    }

    public Task<long> CountAllAsync(CancellationToken ct = default) =>
        _collection.CountDocumentsAsync(FilterDefinition<Movie>.Empty, cancellationToken: ct);

    public async Task<PagedMoviesDto> SearchAsync(string? query, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        FilterDefinition<Movie> filter = string.IsNullOrWhiteSpace(query)
            ? Builders<Movie>.Filter.Empty
            : Builders<Movie>.Filter.Regex(m => m.Title, new MongoDB.Bson.BsonRegularExpression(query.Trim(), "i"));

        var total = await _collection.CountDocumentsAsync(filter, cancellationToken: ct);
        var items = await _collection
            .Find(filter)
            .SortBy(m => m.Title)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return new PagedMoviesDto(items, page, pageSize, total, totalPages);
    }

    public async Task<Movie?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return null;

        return await _collection.Find(m => m.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<string> CreateAsync(Movie movie, CancellationToken ct = default)
    {
        movie.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        await _collection.InsertOneAsync(movie, cancellationToken: ct);
        return movie.Id;
    }

    public async Task<bool> UpdateAsync(string id, Movie movie, CancellationToken ct = default)
    {
        movie.Id = id;
        var result = await _collection.ReplaceOneAsync(m => m.Id == id, movie, cancellationToken: ct);
        return result.IsAcknowledged && result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var result = await _collection.DeleteOneAsync(m => m.Id == id, ct);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }
}
