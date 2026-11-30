using ViraTask.Server.Infrastructure.Discounts;

namespace ViraTask.Tests;

public sealed class DiscountStrategyTests
{
    [Theory]
    [InlineData(1_000_000, 200_000)]
    [InlineData(500_000, 100_000)]
    public void VipStrategy_CalculatesTwentyPercent(decimal amount, decimal expected)
    {
        var strategy = new VipDiscountStrategy();

        Assert.Equal(expected, strategy.CalculateDiscount(amount));
    }

    [Fact]
    public void SeasonalStrategy_CalculatesFifteenPercent()
    {
        var strategy = new SeasonalDiscountStrategy();

        Assert.Equal(150_000m, strategy.CalculateDiscount(1_000_000m));
    }

    [Fact]
    public void BulkStrategy_CalculatesTenPercent()
    {
        var strategy = new BulkDiscountStrategy();

        Assert.Equal(100_000m, strategy.CalculateDiscount(1_000_000m));
    }

    [Fact]
    public void OrderService_ReturnsFinalPriceUsingInjectedStrategy()
    {
        var service = new OrderService(new VipDiscountStrategy());

        Assert.Equal(800_000m, service.CalculateFinalPrice(1_000_000m));
    }

    [Fact]
    public void OrderService_CanChangeStrategyWithoutChangingService()
    {
        var service = new OrderService(new SeasonalDiscountStrategy());

        Assert.Equal(850_000m, service.CalculateFinalPrice(1_000_000m));
    }

    [Fact]
    public void OrderService_RejectsNegativeOrderAmount()
    {
        var service = new OrderService(new VipDiscountStrategy());

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.CalculateFinalPrice(-1m));
    }

    [Fact]
    public void OrderService_CanUseNewStrategyWithoutModification()
    {
        var service = new OrderService(new EmployeeDiscountStrategy());

        Assert.Equal(950_000m, service.CalculateFinalPrice(1_000_000m));
    }

    private sealed class EmployeeDiscountStrategy : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.05m;
        }
    }
}
