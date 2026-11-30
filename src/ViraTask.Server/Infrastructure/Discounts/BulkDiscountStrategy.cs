namespace ViraTask.Server.Infrastructure.Discounts;

// این روش برای خرید عمده است و ۱۰ درصد تخفیف می‌دهد.
public sealed class BulkDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        return orderAmount * 0.10m;
    }
}
