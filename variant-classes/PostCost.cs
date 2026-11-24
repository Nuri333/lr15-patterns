namespace VariantClasses;

public class PostCost : IDeliveryCost
{
    public int Calculate(Order order) => 300 + 50 * order.WeightKg;
}
