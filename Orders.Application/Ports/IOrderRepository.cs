using Orders.Domain.Orders;

namespace Orders.Application.Ports
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order, CancellationToken ct);
        Task<Order?> GetByIdAsync(Guid id, CancellationToken ct);
    }
}
