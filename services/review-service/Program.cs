using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using ReviewService.Data;
using ReviewService.Models;
using MongoDB.Driver;

const string CorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApi();

var mongoSection = builder.Configuration.GetSection(MongoDbSettings.SectionName);
builder.Services.Configure<MongoDbSettings>(mongoSection);
var mongo = mongoSection.Get<MongoDbSettings>()
    ?? throw new InvalidOperationException("MongoDb configuration missing.");

builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongo.ConnectionString));
builder.Services.AddSingleton(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(mongo.DatabaseName);
});
builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, p =>
        p.WithOrigins(
                "http://localhost:4200",
                "http://127.0.0.1:4200",
                "http://localhost:80",
                "http://frontend:80")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors(CorsPolicy);

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

var reviews = app.MapGroup("/reviews");

reviews.MapGet("", async Task<Results<Ok<IReadOnlyList<Review>>, BadRequest>> (
    string movieId,
    IReviewRepository repo,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(movieId))
        return TypedResults.BadRequest();
    var list = await repo.ListByMovieAsync(movieId.Trim(), ct);
    return TypedResults.Ok(list);
})
.WithName("ListReviewsByMovie");

reviews.MapGet("{id}", async Task<Results<Ok<Review>, NotFound>> (
    string id,
    IReviewRepository repo,
    CancellationToken ct) =>
{
    var r = await repo.GetByIdAsync(id, ct);
    return r is null ? TypedResults.NotFound() : TypedResults.Ok(r);
})
.WithName("GetReview");

reviews.MapPost("", async Task<Results<Created<Review>, BadRequest>> (
    ReviewCreateDto dto,
    IReviewRepository repo,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(dto.MovieId) || dto.Rating is < 1 or > 5
        || string.IsNullOrWhiteSpace(dto.Author))
        return TypedResults.BadRequest();

    var review = new Review
    {
        MovieId = dto.MovieId.Trim(),
        Rating = dto.Rating,
        Author = dto.Author.Trim(),
        Comment = dto.Comment.Trim()
    };
    var id = await repo.CreateAsync(review, ct);
    review.Id = id;
    return TypedResults.Created($"/reviews/{id}", review);
})
.WithName("CreateReview");

reviews.MapPut("{id}", async Task<Results<NoContent, NotFound, BadRequest>> (
    string id,
    ReviewUpdateDto dto,
    IReviewRepository repo,
    CancellationToken ct) =>
{
    if (dto.Rating is < 1 or > 5 || string.IsNullOrWhiteSpace(dto.Author))
        return TypedResults.BadRequest();

    var existing = await repo.GetByIdAsync(id, ct);
    if (existing is null)
        return TypedResults.NotFound();

    existing.Rating = dto.Rating;
    existing.Author = dto.Author.Trim();
    existing.Comment = dto.Comment.Trim();

    var ok = await repo.UpdateAsync(id, existing, ct);
    return ok ? TypedResults.NoContent() : TypedResults.NotFound();
})
.WithName("UpdateReview");

reviews.MapDelete("{id}", async Task<Results<NoContent, NotFound>> (
    string id,
    IReviewRepository repo,
    CancellationToken ct) =>
{
    var ok = await repo.DeleteAsync(id, ct);
    return ok ? TypedResults.NoContent() : TypedResults.NotFound();
})
.WithName("DeleteReview");

app.Run();
