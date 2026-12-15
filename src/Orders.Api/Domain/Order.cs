namespace Orders.Api.Domain;

public sealed class Order
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Customer { get; }
    public int TotalCents { get; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    public Order(string customer, int totalCents)
    {
        if (string.IsNullOrWhiteSpace(customer))
            throw new ArgumentException("Customer is required.", nameof(customer));
        if (totalCents < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCents), "Total cannot be negative.");
        Customer = customer;
        TotalCents = totalCents;
    }
}
