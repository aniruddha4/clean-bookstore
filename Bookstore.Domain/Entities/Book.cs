using Bookstore.Domain.Common;
using Bookstore.Domain.Events;

namespace Bookstore.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string ISBN { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string Genre { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private Book() { }

    public static Result<Book> Create(string title, string author, string isbn,
        decimal price, int stock, string genre, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Result<Book>.Failure("Title is required.");
        if (price < 0)
            return Result<Book>.Failure("Price cannot be negative.");
        if (stock < 0)
            return Result<Book>.Failure("Stock cannot be negative.");

        var book = new Book
        {
            Title       = title,
            Author      = author,
            ISBN        = isbn,
            Price       = price,
            Stock       = stock,
            Genre       = genre,
            Description = description
        };

        book.AddDomainEvent(new BookCreatedEvent(book));
        return Result<Book>.Success(book);
    }

    public Result UpdateStock(int quantity)
    {
        if (Stock + quantity < 0)
            return Result.Failure($"Insufficient stock. Available: {Stock}");
        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Update(string title, string author, decimal price,
        string genre, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure("Title is required.");
        if (price < 0)
            return Result.Failure("Price cannot be negative.");

        Title       = title;
        Author      = author;
        Price       = price;
        Genre       = genre;
        Description = description;
        UpdatedAt   = DateTime.UtcNow;
        return Result.Success();
    }
}
