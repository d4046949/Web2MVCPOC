using Mvc2.Api.Core;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IMediator, SimpleMediator>();

var assemblies = AppDomain.CurrentDomain.GetAssemblies();

foreach (var type in assemblies.SelectMany(a => a.GetTypes()))
{
    var interfaces = type.GetInterfaces()
        .Where(i => i.IsGenericType &&
                    i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

    foreach (var iface in interfaces)
    {
        builder.Services.AddScoped(iface, type);
    }
}

var app = builder.Build();


// ✅ FIRST: map your dynamic endpoints
app.MapMediatorEndpoints();

// ✅ THEN expose OpenAPI
app.MapOpenApi();
app.MapScalarApiReference();


app.UseHttpsRedirection();

app.Run();
