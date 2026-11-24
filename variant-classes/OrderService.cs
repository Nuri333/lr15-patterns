namespace VariantClasses;

public record Order(int WeightKg);

public class OrderService
{
    private readonly IDeliveryCost _cost;

    public OrderService(IDeliveryCost cost)
    {
        _cost = cost;
    }

    public int CalculateDelivery(Order order) => _cost.Calculate(order);
}
