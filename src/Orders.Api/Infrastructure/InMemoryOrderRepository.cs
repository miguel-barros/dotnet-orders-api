using Orders.Api.Domain;

namespace Orders.Api.Infrastructure;

public interface IOrderRepository
{
    void Add(Order order);
    IReadOnlyList<Order> List();
}

// In memory for demo purposes only; swapping in SQL Server shouldn't touch the other layers.
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = [];
    public void Add(Order order) => _orders.Add(order);
    public IReadOnlyList<Order> List() => _orders.AsReadOnly();
}
