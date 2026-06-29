using Bookstore.Application.Common.DTOs;
using Bookstore.Application.Common.Interfaces;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Queries.GetBookById;

public class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, Result<BookDto>>
{
    private readonly IBookRepository _repo;

    public GetBookByIdHandler(IBookRepository repo) => _repo = repo;

    public async Task<Result<BookDto>> Handle(GetBookByIdQuery request,
        CancellationToken cancellationToken)
    {
        var book = await _repo.GetByIdAsync(request.Id);
        if (book is null)
            return Result<BookDto>.Failure($"Book {request.Id} not found.");

        return Result<BookDto>.Success(new BookDto(
            book.Id, book.Title, book.Author, book.ISBN,
            book.Price, book.Stock, book.Genre, book.Description,
            book.CreatedAt));
    }
}