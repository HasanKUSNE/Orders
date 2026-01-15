
namespace Orders.Adapters.Inbound.WebApi.Contracts;
public sealed record CreateOrderRequest(Guid OrderId, List<CreateOrderLineRequest> Lines);
public sealed record CreateOrderLineRequest(string Sku, int Quantity, decimal UnitPrice);
