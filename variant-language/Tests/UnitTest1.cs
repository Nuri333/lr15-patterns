using VariantLanguage;
using Xunit;

namespace VariantLanguage.Tests;

public class DeliveryTests
{
    [Fact]
    public void Pickup_Cost_Is_Zero()
    {
        var service = new OrderService(DeliveryFunctions.Pickup);
        var order = new Order(3);

        Assert.Equal(0, service.CalculateDelivery(order));
    }

    [Fact]
    public void Courier_Cost_Is_500()
    {
        var service = new OrderService(DeliveryFunctions.Courier);
        var order = new Order(3);

        Assert.Equal(500, service.CalculateDelivery(order));
    }

    [Fact]
    public void Post_Cost_For_3Kg_Is_450()
    {
        var service = new OrderService(DeliveryFunctions.Post);
        var order = new Order(3);

        Assert.Equal(450, service.CalculateDelivery(order));
    }
}
