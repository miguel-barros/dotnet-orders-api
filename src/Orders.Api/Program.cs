using Orders.Api.Application;
using Orders.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/orders", (OrderService service) => Results.Ok(service.List()))
    .WithName("ListOrders")
    .WithOpenApi();

app.MapPost("/orders", (CreateOrderRequest request, OrderService service) =>
    {
        var order = service.Create(request);
        return Results.Created($"/orders/{order.Id}", order);
    })
    .WithName("CreateOrder")
    .WithOpenApi();

app.Run();
