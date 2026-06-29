using Bookstore.Application.Common.DTOs;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Commands.CreateBook;

public record CreateBookCommand(
    string Title,
    string Author,
    string ISBN,
    decimal Price,
    int Stock,
    string Genre,
    string? Description
) : IRequest<Result<BookDto>>;