using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Commands.UpdateBook;

public record UpdateBookCommand(
    int Id,
    string Title,
    string Author,
    decimal Price,
    string Genre,
    string? Description
) : IRequest<Result>;