using ViraTask.Server.Infrastructure.Discounts;

namespace ViraTask.Tests;

// این تست‌ها نشان می‌دهند هر روش تخفیف مستقل است
// و OrderService بدون شناختن کلاس‌های مشخص، با همه آن‌ها کار می‌کند.
public sealed class DiscountStrategyTests
{
    [Theory]
    [InlineData(1_000_000, 200_000)]
    [InlineData(500_000, 100_000)]
    public void VipStrategy_CalculatesTwentyPercent(decimal amount, decimal expected)
    {
        // ساخت مستقیم یک روش تخفیف برای آزمایش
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
        // اینجا روش VIP را به سرویس تحویل می‌دهیم.
        var service = new OrderService(new VipDiscountStrategy());

        // یک میلیون - دویست هزار = هشتصد هزار
        Assert.Equal(800_000m, service.CalculateFinalPrice(1_000_000m));
    }

    [Fact]
    public void OrderService_CanChangeStrategyWithoutChangingService()
    {
        // فقط روش تحویلی را عوض می‌کنیم؛ کد OrderService تغییر نمی‌کند.
        var service = new OrderService(new SeasonalDiscountStrategy());

        // یک میلیون - صد و پنجاه هزار = هشتصد و پنجاه هزار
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
        // یک روش تازه با تخفیف ۵ درصدی؛ OrderService از وجود آن خبر خاصی ندارد.
        var service = new OrderService(new EmployeeDiscountStrategy());

        Assert.Equal(950_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این کلاس فقط برای اثبات قابلیت توسعه‌پذیری در تست ساخته شده است.
    // برای اضافه کردن این روش، هیچ تغییری در OrderService لازم نیست.
    private sealed class EmployeeDiscountStrategy : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.05m;
        }
    }
}
