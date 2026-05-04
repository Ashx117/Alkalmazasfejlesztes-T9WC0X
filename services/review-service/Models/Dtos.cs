namespace ReviewService.Models;

public record ReviewCreateDto(string MovieId, int Rating, string Author, string Comment);

public record ReviewUpdateDto(int Rating, string Author, string Comment);
