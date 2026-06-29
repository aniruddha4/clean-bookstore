using Bookstore.Application.Common.DTOs;
using Bookstore.Application.Common.Interfaces;
using Bookstore.Domain.Common;
using Bookstore.Domain.Entities;
using MediatR;

namespace Bookstore.Application.Books.Commands.CreateBook;

public class CreateBookHandler : IRequestHandler<CreateBookCommand, Result<BookDto>>
{
    private readonly IBookRepository _repo;

    public CreateBookHandler(IBookRepository repo) => _repo = repo;

    public async Task<Result<BookDto>> Handle(CreateBookCommand request,
        CancellationToken cancellationToken)
    {
        var result = Book.Create(
            request.Title, request.Author, request.ISBN,
            request.Price, request.Stock, request.Genre, request.Description);

        if (!result.IsSuccess)
            return Result<BookDto>.Failure(result.Error!);

        var book = await _repo.AddAsync(result.Value!);

        return Result<BookDto>.Success(new BookDto(
            book.Id, book.Title, book.Author, book.ISBN,
            book.Price, book.Stock, book.Genre, book.Description,
            book.CreatedAt));
    }
}