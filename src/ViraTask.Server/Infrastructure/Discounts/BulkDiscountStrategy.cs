namespace ViraTask.Server.Infrastructure.Discounts;

// روش سوم: تخفیف خرید عمده با نرخ ۱۰ درصد.
public sealed class BulkDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        return orderAmount * 0.10m;
    }
}
