using Bookstore.Application.Common.DTOs;
using Bookstore.Domain.Common;
using MediatR;

namespace Bookstore.Application.Orders.Commands.PlaceOrder;

public record PlaceOrderItem(int BookId, int Quantity);

public record PlaceOrderCommand(
    string UserId,
    string CustomerEmail,
    List<PlaceOrderItem> Items
) : IRequest<Result<OrderDto>>;