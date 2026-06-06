using Microsoft.AspNetCore.Http.Metadata;
using Mvc2.Api.Core;

public static class EndpointMapper
{
    public static void MapMediatorEndpoints(this WebApplication app)
    {
        var requestTypes = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t =>
                !t.IsAbstract &&
                !t.IsInterface &&
                t.GetInterfaces()
                 .Any(i => i.IsGenericType &&
                           i.GetGenericTypeDefinition() == typeof(IRequest<>)));

        foreach (var requestType in requestTypes)
        {
            var requestInterface = requestType.GetInterfaces()
                .First(i => i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IRequest<>));

            var responseType = requestInterface.GetGenericArguments()[0];

            var route = "/" + requestType.Name.ToLower();

            var endpoint = app.MapPost(route, async (IMediator mediator, HttpContext ctx) =>
            {
                var request = await ctx.Request.ReadFromJsonAsync(requestType);

                if (request == null)
                    return Results.BadRequest();

                var result = await mediator.Send(request);

                return Results.Ok(result);
            });

            endpoint.WithName(requestType.Name);

            endpoint.Accepts(requestType, "application/json");
            endpoint.Produces(StatusCodes.Status200OK, responseType);
        }
    }
}
