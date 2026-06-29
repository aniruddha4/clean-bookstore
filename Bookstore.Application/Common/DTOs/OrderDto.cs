namespace Bookstore.Application.Common.DTOs;

public record OrderDto(
    int Id,
    string CustomerEmail,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt,
    List<OrderItemDto> Items
);

public record OrderItemDto(
    int BookId,
    string BookTitle,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice
);