using ReviewService.Models;
using MongoDB.Driver;

namespace ReviewService.Data;

public interface IReviewRepository
{
    Task<IReadOnlyList<Review>> ListByMovieAsync(string movieId, CancellationToken ct = default);
    Task<Review?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<string> CreateAsync(Review review, CancellationToken ct = default);
    Task<bool> UpdateAsync(string id, Review review, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _collection;

    public ReviewRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Review>("reviews");
    }

    public async Task<IReadOnlyList<Review>> ListByMovieAsync(string movieId, CancellationToken ct = default)
    {
        var filter = Builders<Review>.Filter.Eq(r => r.MovieId, movieId);
        return await _collection.Find(filter).SortByDescending(r => r.CreatedAt).ToListAsync(ct);
    }

    public async Task<Review?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
            return null;

        return await _collection.Find(r => r.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<string> CreateAsync(Review review, CancellationToken ct = default)
    {
        review.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        review.CreatedAt = DateTime.UtcNow;
        await _collection.InsertOneAsync(review, cancellationToken: ct);
        return review.Id;
    }

    public async Task<bool> UpdateAsync(string id, Review review, CancellationToken ct = default)
    {
        review.Id = id;
        var result = await _collection.ReplaceOneAsync(r => r.Id == id, review, cancellationToken: ct);
        return result.IsAcknowledged && result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var result = await _collection.DeleteOneAsync(r => r.Id == id, ct);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }
}
