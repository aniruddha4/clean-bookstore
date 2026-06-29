using Bookstore.Application.Common.DTOs;
using Bookstore.Application.Common.Interfaces;
using MediatR;

namespace Bookstore.Application.Orders.Queries.GetOrders;

public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly IOrderRepository _repo;

    public GetOrdersHandler(IOrderRepository repo) => _repo = repo;

    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _repo.GetByUserIdAsync(request.UserId);
        return orders.Select(o => new OrderDto(
            o.Id,
            o.CustomerEmail,
            o.TotalAmount,
            o.Status,
            o.CreatedAt,
            o.Items.Select(i => new OrderItemDto(
                i.BookId, i.BookTitle, i.UnitPrice,
                i.Quantity, i.TotalPrice)).ToList()));
    }
}