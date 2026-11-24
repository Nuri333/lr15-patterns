namespace VariantLanguage;

public record Order(int WeightKg);

public static class DeliveryFunctions
{
    public static readonly Func<Order, int> Pickup = _ => 0;
    public static readonly Func<Order, int> Courier = _ => 500;
    public static readonly Func<Order, int> Post = order => 300 + 50 * order.WeightKg;
}

public class OrderService
{
    private readonly Func<Order, int> _cost;

    public OrderService(Func<Order, int> cost)
    {
        _cost = cost;
    }

    public int CalculateDelivery(Order order) => _cost(order);
}
