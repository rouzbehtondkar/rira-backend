namespace ViraTask.Server.Infrastructure.Discounts;

// این روش برای تخفیف‌های مناسبتی است و ۱۵ درصد تخفیف می‌دهد.
public sealed class SeasonalDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        return orderAmount * 0.15m;
    }
}
