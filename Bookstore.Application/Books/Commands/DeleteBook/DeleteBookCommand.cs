using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Commands.DeleteBook;

public record DeleteBookCommand(int Id) : IRequest<Result>;