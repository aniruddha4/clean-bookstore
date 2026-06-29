using Bookstore.Application.Common.DTOs;
using Bookstore.Application.Common.Interfaces;
using Bookstore.Domain.Common;
using Bookstore.Domain.Entities;
using MediatR;

namespace Bookstore.Application.Orders.Commands.PlaceOrder;

public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, Result<OrderDto>>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IBookRepository _bookRepo;

    public PlaceOrderHandler(IOrderRepository orderRepo, IBookRepository bookRepo)
    {
        _orderRepo = orderRepo;
        _bookRepo  = bookRepo;
    }

    public async Task<Result<OrderDto>> Handle(PlaceOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = Order.Create(request.UserId, request.CustomerEmail);

        foreach (var item in request.Items)
        {
            var book = await _bookRepo.GetByIdAsync(item.BookId);
            if (book is null)
                return Result<OrderDto>.Failure($"Book {item.BookId} not found.");

            var result = order.AddItem(book, item.Quantity);
            if (!result.IsSuccess)
                return Result<OrderDto>.Failure(result.Error!);

            await _bookRepo.UpdateAsync(book);
        }

        order.Confirm();
        var saved = await _orderRepo.AddAsync(order);

        return Result<OrderDto>.Success(new OrderDto(
            saved.Id,
            saved.CustomerEmail,
            saved.TotalAmount,
            saved.Status,
            saved.CreatedAt,
            saved.Items.Select(i => new OrderItemDto(
                i.BookId, i.BookTitle, i.UnitPrice,
                i.Quantity, i.TotalPrice)).ToList()));
    }
}