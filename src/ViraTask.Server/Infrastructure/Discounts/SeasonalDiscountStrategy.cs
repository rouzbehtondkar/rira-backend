namespace ViraTask.Server.Infrastructure.Discounts;

// روش دوم: تخفیف مناسبتی با نرخ ۱۵ درصد.
// این کلاس مستقل است و برای اضافه شدنش نیازی به تغییر OrderService نیست.
public sealed class SeasonalDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        return orderAmount * 0.15m;
    }
}
