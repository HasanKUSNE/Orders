using Microsoft.AspNetCore.Mvc;
using Orders.Adapters.Inbound.WebApi.Contracts;
using Orders.Application.UseCases.CreateOrder;
using Orders.Application.UseCases.GetOrder;
using Orders.Domain.Orders;


namespace Orders.Adapters.Inbound.WebApi.Controllers;


[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly CreateOrderHandler _create;
    private readonly GetOrderByIdHandler _get;

    public OrdersController(CreateOrderHandler create, GetOrderByIdHandler get)
    {
        _create = create;
        _get = get;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req, CancellationToken ct)
    {
        var cmd = new CreateOrderCommand(
            req.OrderId,
            req.Lines.Select(l => new CreateOrderLine(l.Sku, l.Quantity, l.UnitPrice)).ToList()
        );

        await _create.HandleAsync(cmd, ct);

        return CreatedAtAction(nameof(GetById), new { id = req.OrderId }, new { id = req.OrderId });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id, CancellationToken ct)
    {
        var order = await _get.HandleAsync(id, ct);

        if (order is null)
            return NotFound();

        return Ok(Map(order));
    }

    private static OrderResponse Map(Order order)
        => new(
            order.Id,
            order.Status.ToString(),
            order.Lines.Select(l => new OrderLineResponse(l.Sku, l.Quantity, l.UnitPrice)).ToList()
        );
}
