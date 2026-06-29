using System.Security.Claims;
using Bookstore.Application.Orders.Commands.PlaceOrder;
using Bookstore.Application.Orders.Queries.GetOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator) => _mediator = mediator;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserEmail => User.FindFirstValue(ClaimTypes.Email)!;

    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
        => Ok(await _mediator.Send(new GetOrdersQuery(UserId)));

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var result = await _mediator.Send(new PlaceOrderCommand(
            UserId,
            UserEmail,
            request.Items.Select(i => new PlaceOrderItem(i.BookId, i.Quantity)).ToList()));

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}

public record PlaceOrderRequest(List<OrderItemRequest> Items);
public record OrderItemRequest(int BookId, int Quantity);