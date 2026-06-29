using Bookstore.Application.Common.DTOs;
using MediatR;

namespace Bookstore.Application.Books.Queries.GetAllBooks;

public record GetAllBooksQuery : IRequest<IEnumerable<BookDto>>;