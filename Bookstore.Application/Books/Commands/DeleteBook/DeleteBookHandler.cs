using Bookstore.Application.Common.Interfaces;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Commands.DeleteBook;

public class DeleteBookHandler : IRequestHandler<DeleteBookCommand, Result>
{
    private readonly IBookRepository _repo;

    public DeleteBookHandler(IBookRepository repo) => _repo = repo;

    public async Task<Result> Handle(DeleteBookCommand request,
        CancellationToken cancellationToken)
    {
        var book = await _repo.GetByIdAsync(request.Id);
        if (book is null)
            return Result.Failure($"Book {request.Id} not found.");

        await _repo.DeleteAsync(book);
        return Result.Success();
    }
}