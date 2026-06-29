using Bookstore.Domain.Common;
using Bookstore.Domain.Entities;

namespace Bookstore.Domain.Events;

public class OrderPlacedEvent : BaseEvent
{
    public Order Order { get; }
    public OrderPlacedEvent(Order order) => Order = order;
}
