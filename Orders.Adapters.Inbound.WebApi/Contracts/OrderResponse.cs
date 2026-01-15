namespace Orders.Adapters.Inbound.WebApi.Contracts;

public sealed record OrderResponse(Guid Id, string Status, List<OrderLineResponse> Lines);
public sealed record OrderLineResponse(string Sku, int Quantity, decimal UnitPrice);
