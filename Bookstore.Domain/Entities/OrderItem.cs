using Bookstore.Domain.Common;

namespace Bookstore.Domain.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; private set; }
    public int BookId { get; private set; }
    public string BookTitle { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    private OrderItem() { }

    public static OrderItem Create(int bookId, string bookTitle,
        decimal unitPrice, int quantity) => new()
    {
        BookId    = bookId,
        BookTitle = bookTitle,
        UnitPrice = unitPrice,
        Quantity  = quantity
    };

    public void IncreaseQuantity(int quantity) => Quantity += quantity;
}
