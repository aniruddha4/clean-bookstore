using Bookstore.Domain.Common;
using Bookstore.Domain.Entities;

namespace Bookstore.Domain.Events;

public class BookCreatedEvent : BaseEvent
{
    public Book Book { get; }
    public BookCreatedEvent(Book book) => Book = book;
}
