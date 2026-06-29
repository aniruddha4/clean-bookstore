namespace Bookstore.Application.Common.DTOs;

public record BookDto(
    int Id,
    string Title,
    string Author,
    string ISBN,
    decimal Price,
    int Stock,
    string Genre,
    string? Description,
    DateTime CreatedAt
);