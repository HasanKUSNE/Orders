using Orders.Application.Ports;
using Orders.Domain.Orders;

namespace Orders.Application.UseCases.GetOrder
{
    public sealed class GetOrderByIdHandler
    {
        private readonly IOrderRepository _repo;

        public GetOrderByIdHandler(IOrderRepository repo)
            => _repo = repo;

        public Task<Order?> HandleAsync(Guid id, CancellationToken ct)
            => _repo.GetByIdAsync(id, ct);

    }
}
