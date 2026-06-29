using Bookstore.Application.Common.DTOs;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Queries.GetBookById;

public record GetBookByIdQuery(int Id) : IRequest<Result<BookDto>>;