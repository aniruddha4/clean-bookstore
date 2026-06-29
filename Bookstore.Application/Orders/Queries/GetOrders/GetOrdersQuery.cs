using Bookstore.Application.Common.DTOs;
using MediatR;

namespace Bookstore.Application.Orders.Queries.GetOrders;

public record GetOrdersQuery(string UserId) : IRequest<IEnumerable<OrderDto>>;