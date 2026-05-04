using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using MovieService.Data;
using MovieService.Models;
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
builder.Services.AddSingleton<IMovieRepository, MovieRepository>();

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

var movies = app.MapGroup("/movies");

movies.MapGet("", async Task<Results<Ok<PagedMoviesDto>, BadRequest>> (
    IMovieRepository repo,
    int page = 1,
    int pageSize = 10,
    string? q = null,
    CancellationToken ct = default) =>
{
    if (page < 1 || pageSize < 1)
        return TypedResults.BadRequest();
    var result = await repo.SearchAsync(q, page, pageSize, ct);
    return TypedResults.Ok(result);
})
.WithName("ListMovies");

movies.MapGet("{id}", async Task<Results<Ok<Movie>, NotFound>> (
    string id,
    IMovieRepository repo,
    CancellationToken ct) =>
{
    var m = await repo.GetByIdAsync(id, ct);
    return m is null ? TypedResults.NotFound() : TypedResults.Ok(m);
})
.WithName("GetMovie");

movies.MapPost("", async Task<Results<Created<Movie>, BadRequest>> (
    MovieCreateDto dto,
    IMovieRepository repo,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return TypedResults.BadRequest();

    var movie = new Movie
    {
        Title = dto.Title.Trim(),
        Year = dto.Year,
        Genre = dto.Genre.Trim(),
        Director = dto.Director.Trim(),
        Description = dto.Description.Trim(),
        PosterUrl = string.IsNullOrWhiteSpace(dto.PosterUrl) ? null : dto.PosterUrl.Trim()
    };
    var id = await repo.CreateAsync(movie, ct);
    movie.Id = id;
    return TypedResults.Created($"/movies/{id}", movie);
})
.WithName("CreateMovie");

movies.MapPut("{id}", async Task<Results<NoContent, NotFound, BadRequest>> (
    string id,
    MovieUpdateDto dto,
    IMovieRepository repo,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return TypedResults.BadRequest();

    var existing = await repo.GetByIdAsync(id, ct);
    if (existing is null)
        return TypedResults.NotFound();

    existing.Title = dto.Title.Trim();
    existing.Year = dto.Year;
    existing.Genre = dto.Genre.Trim();
    existing.Director = dto.Director.Trim();
    existing.Description = dto.Description.Trim();
    existing.PosterUrl = string.IsNullOrWhiteSpace(dto.PosterUrl) ? null : dto.PosterUrl.Trim();

    var ok = await repo.UpdateAsync(id, existing, ct);
    return ok ? TypedResults.NoContent() : TypedResults.NotFound();
})
.WithName("UpdateMovie");

movies.MapDelete("{id}", async Task<Results<NoContent, NotFound>> (
    string id,
    IMovieRepository repo,
    CancellationToken ct) =>
{
    var ok = await repo.DeleteAsync(id, ct);
    return ok ? TypedResults.NoContent() : TypedResults.NotFound();
})
.WithName("DeleteMovie");

if (app.Configuration.GetValue("SeedMovies:Enabled", true))
{
    var repo = app.Services.GetRequiredService<IMovieRepository>();
    if (await repo.CountAllAsync() == 0)
    {
        foreach (var movie in MovieSeed.DemoMovies)
            await repo.CreateAsync(movie);
    }
}

await app.RunAsync();
