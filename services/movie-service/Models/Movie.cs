using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieService.Models;

public class Movie
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Title { get; set; } = "";

    public int Year { get; set; }

    public string Genre { get; set; } = "";

    public string Director { get; set; } = "";

    public string Description { get; set; } = "";

    public string? PosterUrl { get; set; }
}
