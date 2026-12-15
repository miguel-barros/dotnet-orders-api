using Orders.Api.Domain;
using Orders.Api.Infrastructure;

namespace Orders.Api.Application;

public sealed record CreateOrderRequest(string Customer, int TotalCents);

public sealed class OrderService(IOrderRepository repository)
{
    public Order Create(CreateOrderRequest request)
    {
        var order = new Order(request.Customer, request.TotalCents);
        repository.Add(order);
        return order;
    }

    public IReadOnlyList<Order> List() => repository.List();
}
