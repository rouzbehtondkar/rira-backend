namespace ViraTask.Server.Infrastructure.Discounts;

// این روش مخصوص مشتریان ویژه است و ۲۰ درصد تخفیف می‌دهد.
public sealed class VipDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        return orderAmount * 0.20m;
    }
}
