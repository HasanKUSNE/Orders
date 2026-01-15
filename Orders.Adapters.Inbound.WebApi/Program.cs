using Orders.Adapters.Inbound.WebApi.Middleware;
using Orders.Adapters.Outbound.Persistence;
using Orders.Application.Ports;
using Orders.Application.UseCases.CreateOrder;
using Orders.Application.UseCases.GetOrder;

var builder = WebApplication.CreateBuilder(args);

// Controllers (adapter inbound)
builder.Services.AddControllers();

// OpenAPI (template .NET 10)
builder.Services.AddOpenApi();

// Application (use cases)
builder.Services.AddScoped<CreateOrderHandler>();
builder.Services.AddScoped<GetOrderByIdHandler>();

// Outbound adapter (in-memory pour démarrer)
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

var app = builder.Build();

// OpenAPI endpoint (dev)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware métier -> HTTP 400
app.UseMiddleware<DomainExceptionMiddleware>();

app.UseHttpsRedirection();

// IMPORTANT : on enlève UseAuthorization pour l’instant (pas d’auth)
// app.UseAuthorization();

app.MapControllers();

app.Run();




