using OrdersApi.Application;
using OrdersApi.Infrastructure;
using Xunit;

namespace OrdersApi.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public void Create_AddsOrderToRepository()
    {
        var service = new OrderService(new InMemoryOrderRepository());
        var order = service.Create(new CreateOrderRequest("Mock Customer", 19990));
        Assert.Equal("Mock Customer", order.Customer);
        Assert.Single(service.List());
    }

    [Fact]
    public void Create_RejectsNegativeTotal()
    {
        var service = new OrderService(new InMemoryOrderRepository());
        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Create(new CreateOrderRequest("Mock Customer", -1)));
    }
}
