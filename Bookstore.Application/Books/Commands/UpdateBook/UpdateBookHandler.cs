using Bookstore.Application.Common.Interfaces;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Books.Commands.UpdateBook;

public class UpdateBookHandler : IRequestHandler<UpdateBookCommand, Result>
{
    private readonly IBookRepository _repo;

    public UpdateBookHandler(IBookRepository repo) => _repo = repo;

    public async Task<Result> Handle(UpdateBookCommand request,
        CancellationToken cancellationToken)
    {
        var book = await _repo.GetByIdAsync(request.Id);
        if (book is null)
            return Result.Failure($"Book {request.Id} not found.");

        var result = book.Update(request.Title, request.Author,
            request.Price, request.Genre, request.Description);

        if (!result.IsSuccess) return result;

        await _repo.UpdateAsync(book);
        return Result.Success();
    }
}