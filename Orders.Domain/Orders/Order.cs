using Orders.Domain;

namespace Orders.Domain.Orders
{
    public sealed class Order
    {
        public Guid Id { get; }
        public OrderStatus Status { get; private set; }

        private readonly List<OrderLine> _lines = new();
        public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

        private Order(Guid id)
        {
            Id = id;
            Status = OrderStatus.Draft;
        }

        public static Order Create(Guid id)
        {
            if (id == Guid.Empty)
                throw new DomainException("Order id is required.");

            return new Order(id);
        }

        public void AddLine(string sku, int quantity, decimal unitPrice)
        {
            if (Status != OrderStatus.Draft)
                throw new DomainException("Cannot modify a submitted order.");

            _lines.Add(new OrderLine(sku, quantity, unitPrice));
        }

        public void Submit()
        {
            if (Status != OrderStatus.Draft)
                throw new DomainException("Order already submitted.");

            if (_lines.Count == 0)
                throw new DomainException("Order must have at least one line.");

            Status = OrderStatus.Submitted;
        }
    }
}
