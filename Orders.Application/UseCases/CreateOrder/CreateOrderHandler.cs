
using Orders.Application.Ports;
using Orders.Domain.Orders;

namespace Orders.Application.UseCases.CreateOrder
{
    public sealed record CreateOrderLine(string Sku, int Quantity, decimal UnitPrice);
    public sealed record CreateOrderCommand(Guid OrderId, List<CreateOrderLine> Lines);

    public sealed class CreateOrderHandler
    {
        private readonly IOrderRepository _repo;

        public CreateOrderHandler(IOrderRepository repo)
            => _repo = repo;

        public async Task HandleAsync(CreateOrderCommand cmd, CancellationToken ct)
        {
            var order = Order.Create(cmd.OrderId);

            foreach (var line in cmd.Lines)
                order.AddLine(line.Sku, line.Quantity, line.UnitPrice);

            order.Submit();

            await _repo.AddAsync(order, ct);
        }
    }
}
