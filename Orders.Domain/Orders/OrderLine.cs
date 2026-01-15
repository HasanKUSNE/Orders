using System;
using System.Collections.Generic;
using System.Text;

namespace Orders.Domain.Orders
{
    public sealed class OrderLine
    {
        public string Sku { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }

        public OrderLine(string sku, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new DomainException("Sku is required.");

            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            if (unitPrice < 0)
                throw new DomainException("Unit price cannot be negative.");

            Sku = sku;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
