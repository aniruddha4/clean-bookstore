using Bookstore.Domain.Common;
using Bookstore.Domain.Events;

namespace Bookstore.Domain.Entities;

public class Order : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = "Pending";
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

    private Order() { }

    public static Order Create(string userId, string customerEmail)
    {
        var order = new Order
        {
            UserId        = userId,
            CustomerEmail = customerEmail,
            Status        = "Pending"
        };
        return order;
    }

    public Result AddItem(Book book, int quantity)
    {
        var stockResult = book.UpdateStock(-quantity);
        if (!stockResult.IsSuccess)
            return stockResult;

        var existingItem = Items.FirstOrDefault(i => i.BookId == book.Id);
        if (existingItem is not null)
            existingItem.IncreaseQuantity(quantity);
        else
            Items.Add(OrderItem.Create(book.Id, book.Title, book.Price, quantity));

        TotalAmount += book.Price * quantity;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public void Confirm()
    {
        Status    = "Confirmed";
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new OrderPlacedEvent(this));
    }
}
