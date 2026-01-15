using System;
using System.Collections.Generic;
using System.Text;
using Orders.Application.Ports;
using Orders.Domain.Orders;

namespace Orders.Adapters.Outbound.Persistence
{
    public sealed class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<Guid, Order> _db = new();

        public Task AddAsync(Order order, CancellationToken ct)
        {
            _db[order.Id] = order;
            return Task.CompletedTask;
        }

        public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            _db.TryGetValue(id, out var order);
            return Task.FromResult(order);
        }
    }
}
