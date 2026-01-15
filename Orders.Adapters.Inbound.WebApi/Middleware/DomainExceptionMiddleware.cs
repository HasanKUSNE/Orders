using System.Net;
using Microsoft.AspNetCore.Mvc;
using Orders.Domain;



namespace Orders.Adapters.Inbound.WebApi.Middleware;

public class DomainExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public DomainExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            var problem = new ProblemDetails
            {
                Title = "Domain rule violated",
                Detail = ex.Message,
                Status = (int)HttpStatusCode.BadRequest
            };

            context.Response.StatusCode = problem.Status.Value;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}

