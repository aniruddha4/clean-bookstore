using Bookstore.Application.Common.DTOs;
using Bookstore.Application.Common.Interfaces;
using MediatR;

namespace Bookstore.Application.Books.Queries.GetAllBooks;

public class GetAllBooksHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<BookDto>>
{
    private readonly IBookRepository _repo;

    public GetAllBooksHandler(IBookRepository repo) => _repo = repo;

    public async Task<IEnumerable<BookDto>> Handle(GetAllBooksQuery request,
        CancellationToken cancellationToken)
    {
        var books = await _repo.GetAllAsync();
        return books.Select(b => new BookDto(
            b.Id, b.Title, b.Author, b.ISBN,
            b.Price, b.Stock, b.Genre, b.Description,
            b.CreatedAt));
    }
}