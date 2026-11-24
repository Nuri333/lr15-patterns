namespace VariantClasses;

public class CourierCost : IDeliveryCost
{
    public int Calculate(Order order) => 500;
}
